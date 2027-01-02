using System;
using System.Buffers.Binary;
using System.Globalization;
using System.Linq;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Infrastructure.Windows.Directories;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Checks record and traversal limits before application-level validation can hide extra reads.</summary>
[TestClass]
public sealed class WindowsDescendantPageTests
{
    /// <summary>Held traversal continues beyond the former fixed depth.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void CaptureWhenExtraDirectoryExistsVisitsItsContents()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory(string.Join("\\", Enumerable.Repeat("a", 33)));
        using WindowsTransferPathLease lease = Open(root);
        int reads = 0;
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (handle, page, token) =>
        {
            reads++;
            return WindowsFileIdentifier.ReadDirectoryPage(handle, page, token);
        }, CancellationToken.None);

        DescendantListing result = walk.Capture();

        Assert.AreEqual(SelectionResultStatus.Complete, result.Status);
        Assert.HasCount(33, result.Candidates);
        Assert.IsGreaterThan(33, reads);
    }

    /// <summary>Cancellation immediately after a page is returned must prevent all row processing.</summary>
    [TestMethod]
    public void CaptureWhenCancelledBeforeMalformedRowThrowsInsteadOfPublishingFailure()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using WindowsTransferPathLease lease = Open(root);
        using CancellationTokenSource cancellation = new();
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (_, _, _) =>
        {
            cancellation.Cancel();
            return true;
        }, cancellation.Token);

        OperationCanceledException error = Assert.ThrowsExactly<OperationCanceledException>(walk.Capture);
        Assert.AreEqual(cancellation.Token, error.CancellationToken);
    }

    /// <summary>The last page may end exactly at the final UTF-16 unit.</summary>
    [TestMethod]
    [DataRow(8)]
    [DataRow(10)]
    [DataRow(0)]
    [DataRow(-2)]
    public void CaptureWhenFinalNameTouchesPageEndValidatesByteLength(int length)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using WindowsTransferPathLease lease = Open(root);
        int calls = 0;
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (_, page, _) =>
        {
            if (++calls > 1)
            {
                return false;
            }
            int last = page.Length - 96;
            WriteRow(page, last, "first", 1);
            WriteRow(page.AsSpan(last), 0, "last", 2);
            BinaryPrimitives.WriteInt32LittleEndian(page.AsSpan(last + 60), length);
            return true;
        }, CancellationToken.None);

        DescendantListing result = walk.Capture();

        Assert.AreEqual(length == 8 ? SelectionResultStatus.Complete : SelectionResultStatus.TraversalFailed, result.Status);
        Assert.HasCount(length == 8 ? 2 : 0, result.Candidates);
    }

    /// <summary>Reject an offset into the current name or an unaligned but readable following record.</summary>
    [TestMethod]
    [DataRow(96)]
    [DataRow(103)]
    public void CaptureWhenNextOffsetIsInvalidRefusesEvenReadableEntries(int offset)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using WindowsTransferPathLease lease = Open(root);
        int calls = 0;
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (_, page, _) =>
        {
            if (++calls > 1)
            {
                return false;
            }
            WriteRow(page, offset, "first", 1);
            WriteRow(page.AsSpan(offset), 0, "second", 2);
            return true;
        }, CancellationToken.None);

        DescendantListing result = walk.Capture();

        Assert.AreEqual(SelectionResultStatus.TraversalFailed, result.Status);
        Assert.AreEqual(1, calls);
    }

    /// <summary>Charge the full path independently of the relative text budget, including its separator.</summary>
    [TestMethod]
    [DataRow("exact")]
    [DataRow("over")]
    [DataRow("invalid")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void CaptureWhenFullPathReachesLimitDistinguishesMalformedName(string scenario)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using WindowsTransferPathLease lease = Open(root);
        // A synthetic page exercises the path parser without creating a long native component.
        int room = 32767 - root.Path.CanonicalText.Length - 1;
        string name = scenario == "invalid" ? "bad:name" : new string('あ', scenario == "over" ? room + 1 : room);
        int reads = 0;
        int published = 0;
        string[] names = ["first", name, "after"];
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (_, page, _) =>
        {
            if (++reads > 3)
            {
                return false;
            }
            WriteRow(page, 0, names[reads - 1], reads);
            return true;
        }, CancellationToken.None)
        {
            Publish = batch => published += batch.Candidates.Count
        };

        DescendantListing result = walk.Capture();

        SelectionResultStatus expected = scenario switch
        {
            "exact" => SelectionResultStatus.Complete,
            "over" => SelectionResultStatus.TraversalSkipped,
            _ => SelectionResultStatus.TraversalFailed
        };
        Assert.AreEqual(expected, result.Status);
        Assert.AreEqual(scenario == "invalid" ? 2 : 4, reads);
        Assert.AreEqual(scenario == "over" ? 2 : 0, published);
        Assert.HasCount(scenario == "exact" ? 3 : 0, result.Candidates);
    }

    /// <summary>A native path length failure below the admitted root must not hide siblings.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void CaptureWhenChildPageIsTooLongSkipsOnlyThatDirectory()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("child");
        _ = root.CreateFile("other");
        using WindowsTransferPathLease lease = Open(root);
        Microsoft.Win32.SafeHandles.SafeFileHandle? first = null;
        int published = 0;
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (handle, page, token) =>
        {
            first ??= handle;
            return first == handle ? WindowsFileIdentifier.ReadDirectoryPage(handle, page, token)
                : throw new System.IO.PathTooLongException();
        }, CancellationToken.None)
        {
            Publish = batch => published += batch.Candidates.Count
        };
        Assert.AreEqual(SelectionResultStatus.TraversalSkipped, walk.Capture().Status);
        Assert.AreEqual(2, published);
    }

    /// <summary>Bound each batch while walking beyond the former total text budget.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    public void CaptureWhenRelativeUnitsReachBudgetEmitsBoundedBatches(int extra)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using WindowsTransferPathLease lease = Open(root);
        int count = 0;
        int received = 0;
        int calls = 0;
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (_, page, _) =>
        {
            calls++;
            return FillBudgetPage(page, extra, ref count);
        }, CancellationToken.None)
        {
            Publish = batch =>
            {
                Assert.IsLessThanOrEqualTo(512, batch.Candidates.Count);
                received += batch.Candidates.Count;
            }
        };

        DescendantListing result = walk.Capture();

        Assert.AreEqual(SelectionResultStatus.Complete, result.Status);
        Assert.AreEqual(257, calls);
        Assert.AreEqual(8192, received + result.Candidates.Count);
    }

    /// <summary>A pre-cancelled walk must never ask for a page.</summary>
    [TestMethod]
    public void CaptureWhenAlreadyCancelledNeverReads()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using WindowsTransferPathLease lease = Open(root);
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        int calls = 0;
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (_, _, _) =>
        {
            calls++;
            return false;
        }, cancellation.Token);

        OperationCanceledException error = Assert.ThrowsExactly<OperationCanceledException>(walk.Capture);
        Assert.AreEqual(cancellation.Token, error.CancellationToken);
        Assert.AreEqual(0, calls);
    }

    /// <summary>Cancellation during the final read must prevent publication even at end of input.</summary>
    [TestMethod]
    public void CaptureWhenCancelledAtEndOfInputThrows()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using WindowsTransferPathLease lease = Open(root);
        using CancellationTokenSource cancellation = new();
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (_, _, _) =>
        {
            cancellation.Cancel();
            return false;
        }, cancellation.Token);

        OperationCanceledException error = Assert.ThrowsExactly<OperationCanceledException>(walk.Capture);
        Assert.AreEqual(cancellation.Token, error.CancellationToken);
    }

    /// <summary>Cancelled walks must not request a first or subsequent page.</summary>
    [TestMethod]
    public void CaptureWhenCancelledOnValidPageStopsBeforeAnotherRead()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using WindowsTransferPathLease lease = Open(root);
        using CancellationTokenSource cancellation = new();
        int calls = 0;
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (_, page, _) =>
        {
            calls++;
            WriteRow(page, 0, "item", 1);
            cancellation.Cancel();
            return calls == 1;
        }, cancellation.Token);

        OperationCanceledException error = Assert.ThrowsExactly<OperationCanceledException>(walk.Capture);
        Assert.AreEqual(cancellation.Token, error.CancellationToken);
        Assert.AreEqual(1, calls);
    }

    /// <summary>Validate the record before visibility filtering can conceal an empty or overlapping name.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(10)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void CaptureWhenHiddenNameIsMalformedRejectsPage(int length)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using WindowsTransferPathLease lease = Open(root);
        int calls = 0;
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (_, page, _) =>
        {
            WriteRow(page, 96, "first", 1);
            BinaryPrimitives.WriteInt32LittleEndian(page.AsSpan(56), (int)System.IO.FileAttributes.Hidden);
            BinaryPrimitives.WriteInt32LittleEndian(page.AsSpan(60), length);
            WriteRow(page.AsSpan(96), 0, "second", 2);
            return ++calls == 1;
        }, CancellationToken.None);

        DescendantListing result = walk.Capture();

        Assert.AreEqual(SelectionResultStatus.TraversalFailed, result.Status);
        Assert.HasCount(0, result.Candidates);
        Assert.AreEqual(1, calls);
    }

    /// <summary>The original lease must still be valid after the final native read.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void CaptureWhenRootLeaseEndsDuringReadRejectsPublication()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using WindowsTransferPathLease lease = Open(root);
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (_, _, _) =>
        {
            lease.Dispose();
            return false;
        }, CancellationToken.None);

        _ = Assert.ThrowsExactly<ObjectDisposedException>(walk.Capture);
    }

    /// <summary>A change below the root must invalidate the held child before its results escape.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void CaptureWhenChildChangesAtEndOfReadRejectsPublication()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("child");
        root.SetLastWriteTimeUtc("child", new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        using WindowsTransferPathLease lease = Open(root);
        Microsoft.Win32.SafeHandles.SafeFileHandle? first = null;
        string? added = null;
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (handle, page, token) =>
        {
            first ??= handle;
            bool available = WindowsFileIdentifier.ReadDirectoryPage(handle, page, token);
            if (!available && first != handle)
            {
                added = root.CreateFile(@"child\changed");
            }
            return available;
        }, CancellationToken.None);

        _ = Assert.ThrowsExactly<System.IO.IOException>(walk.Capture);
        Assert.IsNotNull(added);
    }

    private static bool FillBudgetPage(byte[] page, int extra, ref int count)
    {
        if (count == 8192)
        {
            return false;
        }
        for (int index = 0; index < 32; index++)
        {
            count++;
            string name = count.ToString(CultureInfo.InvariantCulture).PadRight(count == 8192 ? 512 + extra : 512, 'x');
            WriteRow(page.AsSpan(index * 1120), index == 31 ? 0 : 1120, name, count);
        }
        return true;
    }

    private static WindowsTransferPathLease Open(TestOwnedTemporaryRoot root)
    {
        return WindowsTransferPathLease.Open(root.Path, WindowsTransferLeaseAccess.Directory, new WindowsDriveBoundary());
    }

    private static void WriteRow(Span<byte> row, int offset, string name, int identity)
    {
        BinaryPrimitives.WriteInt32LittleEndian(row, offset);
        BinaryPrimitives.WriteInt32LittleEndian(row[60..], name.Length * sizeof(char));
        BinaryPrimitives.WriteInt32LittleEndian(row[72..], identity);
        System.Runtime.InteropServices.MemoryMarshal.AsBytes(name.AsSpan()).CopyTo(row[88..]);
    }
}
