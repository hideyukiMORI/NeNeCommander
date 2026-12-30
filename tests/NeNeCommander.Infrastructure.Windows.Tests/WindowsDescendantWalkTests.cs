using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Infrastructure.Windows.Directories;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Runs the held directory walk with controlled page boundaries on an owned NTFS root.</summary>
[TestClass]
public sealed class WindowsDescendantWalkTests
{
    /// <summary>Only finished siblings may share a page. Every live ancestor retains its unread rows.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void CaptureWhenSwitchingBranchesReusesOnlyRetiredPages()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        foreach (string name in new[] { "alpha", "beta" })
        {
            _ = root.CreateDirectory(name + @"\nested");
            _ = root.CreateFile(name + @"\nested\item");
            _ = root.CreateFile(name + @"\sibling");
        }
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(root.Path, WindowsTransferLeaseAccess.Directory, new WindowsDriveBoundary());
        List<SafeFileHandle> handles = [];
        List<byte[]> pages = [];
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (handle, page, token) =>
        {
            if (!handles.Contains(handle))
            {
                handles.Add(handle);
                pages.Add(page);
            }
            return WindowsFileIdentifier.ReadDirectoryPage(handle, page, token);
        }, CancellationToken.None);

        DescendantListing result = walk.Capture();

        Assert.AreEqual(SelectionResultStatus.Complete, result.Status);
        Assert.HasCount(8, result.Candidates);
        Assert.HasCount(5, pages);
        Assert.AreNotSame(pages[0], pages[1]);
        Assert.AreNotSame(pages[1], pages[2]);
        Assert.AreNotSame(pages[0], pages[2]);
        Assert.AreSame(pages[1], pages[3]);
        Assert.AreSame(pages[2], pages[4]);
        Assert.IsTrue(handles.TrueForAll(handle => handle.IsClosed));
    }

    /// <summary>Every excluded child consumes the observation budget before filtering.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow(10000)]
    [DataRow(10001)]
    public void CaptureWhenExcludedChildrenReachLimitCountsAcrossPages(int count)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(root.Path, WindowsTransferLeaseAccess.Directory, new WindowsDriveBoundary());
        int observed = 0;
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden,
            (_, page, _) => FillPage(page, count, ref observed), CancellationToken.None);

        DescendantListing result = walk.Capture();

        Assert.AreEqual(count, observed);
        Assert.AreEqual(count == DescendantListing.MaximumCount ? SelectionResultStatus.Complete : SelectionResultStatus.TraversalLimit, result.Status);
        Assert.HasCount(count == DescendantListing.MaximumCount ? 1 : 0, result.Candidates);
    }

    /// <summary>Cancel after real child enumeration returns but before its first row can publish.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public void CaptureWhenCancelledInChildDisposesBothEnumerationHandles()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string folder = root.CreateDirectory("child");
        _ = root.CreateFile(@"child\entry");
        using CancellationTokenSource stop = new();
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(root.Path, WindowsTransferLeaseAccess.Directory, new WindowsDriveBoundary());
        List<SafeFileHandle> handles = [];
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (handle, page, token) =>
        {
            bool available = WindowsFileIdentifier.ReadDirectoryPage(handle, page, token);
            if (!handles.Contains(handle))
            {
                handles.Add(handle);
            }
            if (handles.Count == 2)
            {
                stop.Cancel();
            }
            return available;
        }, stop.Token);

        OperationCanceledException cancelled = Assert.ThrowsExactly<OperationCanceledException>(walk.Capture);

        Assert.AreEqual(stop.Token, cancelled.CancellationToken);
        Assert.HasCount(2, handles);
        Assert.IsTrue(handles[0].IsClosed);
        Assert.IsTrue(handles[1].IsClosed);
        Directory.Move(folder, root.Resolve("released"));
    }

    /// <summary>A malformed second record discards a valid first entry without advancing again.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow(0, 0, 2)]
    [DataRow(0, 1, 1)]
    [DataRow(0, 1, 65536)]
    [DataRow(88, 1, 2)]
    [DataRow(91, 1, 2)]
    [DataRow(65440, 1, 2)]
    [DataRow(65432, 1, 2)]
    [DataRow(-8, 1, 2)]
    public void CaptureWhenRecordIsInvalidDiscardsEarlierEntries(int offset, int identity, int nameBytes)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(root.Path, WindowsTransferLeaseAccess.Directory, new WindowsDriveBoundary());
        int calls = 0;
        WindowsDescendantWalk walk = new(lease, HiddenItemVisibility.Hidden, (_, page, _) =>
        {
            if (++calls > 1)
            {
                return false;
            }
            int observed = 0;
            _ = FillPage(page, 2, ref observed);
            Span<byte> second = page.AsSpan(96);
            BinaryPrimitives.WriteInt32LittleEndian(second, offset);
            BinaryPrimitives.WriteInt32LittleEndian(second[56..], (int)FileAttributes.Normal);
            BinaryPrimitives.WriteInt32LittleEndian(second[60..], nameBytes);
            BinaryPrimitives.WriteInt32LittleEndian(second[72..], identity);
            return true;
        }, CancellationToken.None);

        DescendantListing result = walk.Capture();

        Assert.AreEqual(1, calls);
        Assert.AreEqual(SelectionResultStatus.TraversalFailed, result.Status);
        Assert.HasCount(0, result.Candidates);
    }

    private static bool FillPage(byte[] page, int count, ref int observed)
    {
        const int stride = 96;
        int rows = Math.Min(count - observed, page.Length / stride);
        Array.Clear(page);
        for (int index = 0; index < rows; index++)
        {
            Span<byte> row = page.AsSpan(index * stride, stride);
            BinaryPrimitives.WriteInt32LittleEndian(row, index == rows - 1 ? 0 : stride);
            BinaryPrimitives.WriteInt32LittleEndian(row[56..], (int)Attributes(observed));
            BinaryPrimitives.WriteInt32LittleEndian(row[60..], 2);
            BinaryPrimitives.WriteInt32LittleEndian(row[72..], observed + 1);
            BinaryPrimitives.WriteUInt16LittleEndian(row[88..], (ushort)('a' + observed));
            observed++;
        }
        return rows > 0;
    }

    private static FileAttributes Attributes(int index)
    {
        return index switch
        {
            0 => FileAttributes.Normal,
            _ when index % 3 == 0 => FileAttributes.Hidden,
            _ when index % 3 == 1 => FileAttributes.System,
            _ => FileAttributes.ReparsePoint,
        };
    }
}
