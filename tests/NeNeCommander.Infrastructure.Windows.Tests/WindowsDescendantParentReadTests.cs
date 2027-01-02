using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Infrastructure.Windows.Directories;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Verifies the direct parent listing between selection and final verification on owned NTFS fixtures.</summary>
[TestClass]
public sealed class WindowsDescendantParentReadTests
{
    /// <summary>A junction to the original parent must never grant a listing, even with the original file.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task ReadAsyncWhenParentIsNowJunctionRefusesBeforeListing()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string parent = root.CreateDirectory("parent");
        _ = root.CreateFile(@"parent\item.txt");
        DescendantEntry entry = await CaptureAsync(root);
        DirectoryReadRequest request = Request(entry, 12);
        Directory.Move(parent, root.Resolve("original"));
        _ = root.CreateJunction("parent", "original");

        DirectoryReadOutcome outcome = await new WindowsLocalDirectoryReader().ReadAsync(request, CancellationToken.None);

        _ = Assert.IsInstanceOfType<DirectoryReadFailed>(outcome);
    }

    /// <summary>A valid listing retains the same direct rows, metadata and drive facts as ordinary navigation.</summary>
    [TestMethod]
    public async Task ReadAsyncWhenParentIsCurrentPreservesDirectListingFacts()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("parent");
        string path = root.CreateFile(@"parent\item.txt");
        File.WriteAllBytes(path, [1, 2, 3]);
        _ = root.CreateHiddenDirectory(@"parent\secret");
        _ = root.CreateFile(@"parent\secret\other.txt");
        _ = root.CreateJunction(@"parent\alias", @"parent\secret");
        DescendantEntry entry = await CaptureAsync(root);
        DirectoryReadRequest request = Request(entry, 12);
        WindowsLocalDirectoryReader reader = new();
        DirectoryReadRequest ordinary = Assert.IsInstanceOfType<DirectoryReadRequestAccepted>(
            DirectoryReadRequest.Create(request.Location, 12)).Request;

        DirectoryReadSucceeded expected = Assert.IsInstanceOfType<DirectoryReadSucceeded>(
            await reader.ReadAsync(ordinary, CancellationToken.None));
        DirectoryReadSucceeded actual = Assert.IsInstanceOfType<DirectoryReadSucceeded>(
            await reader.ReadAsync(request, CancellationToken.None));

        Assert.AreSame(expected.DriveKind, actual.DriveKind);
        Assert.AreEqual(expected.Listing.Location, actual.Listing.Location);
        Assert.HasCount(3, actual.Listing.Entries);
        CollectionAssert.AreEqual(expected.Listing.Entries.ToArray(), actual.Listing.Entries.ToArray());
        File.Move(path, root.Resolve("released.txt"));
    }

    /// <summary>Bounds and pre-cancellation apply without retaining handles or leaking a partial result.</summary>
    [TestMethod]
    public async Task ReadAsyncWhenLimitedOrCancelledPreservesDirectReadContract()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string parent = root.CreateDirectory("parent");
        _ = root.CreateFile(@"parent\item.txt");
        _ = root.CreateFile(@"parent\other.txt");
        DirectoryReadRequest request = Request(await CaptureAsync(root), 1);
        WindowsLocalDirectoryReader reader = new();

        _ = Assert.IsInstanceOfType<DirectoryReadCancelled>(await reader.ReadAsync(request, new CancellationToken(true)));
        DirectoryReadSucceeded bounded = Assert.IsInstanceOfType<DirectoryReadSucceeded>(
            await reader.ReadAsync(request, CancellationToken.None));

        Assert.AreSame(DirectoryListingCompleteness.Bounded, bounded.Listing.Completeness);
        Assert.HasCount(1, bounded.Listing.Entries);
        Directory.Move(parent, root.Resolve("released"));
    }

    /// <summary>A changed identity must not fall back to reading the same path by name.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task ReadAsyncWhenTargetIsReplacedCannotListTheParent()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("parent");
        string original = root.CreateFile(@"parent\item.txt");
        DirectoryReadRequest request = Request(await CaptureAsync(root), 10);
        File.Move(original, root.Resolve("old.txt"));
        _ = root.CreateFile(@"parent\item.txt");
        WindowsLocalDirectoryReader reader = new(new(), new RejectPathEnumeration());

        _ = Assert.IsInstanceOfType<DirectoryReadFailed>(await reader.ReadAsync(request, CancellationToken.None));
    }

    /// <summary>The held read, including final admission, cannot use a path fallback or survive drive loss.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow("stable")]
    [DataRow("denied")]
    [DataRow("removable")]
    [DataRow("cancelled")]
    public async Task ReadAsyncWhenDriveIsRecheckedHonorsFinalObservation(string mode)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("parent");
        _ = root.CreateFile(@"parent\item.txt");
        DirectoryReadRequest request = Request(await CaptureAsync(root), 10);
        using CancellationTokenSource stop = new();
        int observations = 0;
        WindowsDriveBoundary drive = new(path => mode switch
        {
            "denied" => throw new UnauthorizedAccessException(),
            _ when path == request.Location && ++observations == 3 => LastObservation(mode, stop),
            _ => DriveType.Fixed,
        });
        WindowsLocalDirectoryReader reader = new(new(), new RejectPathEnumeration(), drive);

        DirectoryReadOutcome outcome = await reader.ReadAsync(request, stop.Token);

        AssertOutcome(mode, outcome);
        Assert.AreEqual(mode == "denied" ? 0 : 3, observations);
        Directory.Move(root.Resolve("parent"), root.Resolve("released"));
    }

    private static DriveType LastObservation(string mode, CancellationTokenSource stop)
    {
        if (mode == "cancelled")
        {
            stop.Cancel();
        }
        return mode == "removable" ? DriveType.Removable : DriveType.Fixed;
    }

    private static void AssertOutcome(string mode, DirectoryReadOutcome outcome)
    {
        switch (mode)
        {
            case "stable":
                _ = Assert.IsInstanceOfType<DirectoryReadSucceeded>(outcome);
                break;
            case "cancelled":
                _ = Assert.IsInstanceOfType<DirectoryReadCancelled>(outcome);
                break;
            case "denied":
                Assert.AreSame(FileOperationFailureKind.AccessDenied, Assert.IsInstanceOfType<DirectoryReadFailed>(outcome).Failure);
                break;
            default:
                _ = Assert.IsInstanceOfType<DirectoryReadFailed>(outcome);
                break;
        }
    }

    private sealed class RejectPathEnumeration : IWindowsDirectoryEnumerator
    {
        public IEnumerable<WindowsDirectoryEntrySnapshot> Enumerate(string locationText)
        {
            throw new InvalidOperationException("A search parent must not be reopened by name.");
        }
    }

    /// <summary>Cancellation between acquisitions must prevent the next path or target lookup.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow("root", 0)]
    [DataRow("parent", 2)]
    public async Task ReadAsyncWhenCancelledDuringAdmissionStopsBeforeNextOpen(string stage, int expectedParentProbes)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("parent");
        string path = root.CreateFile(@"parent\item.txt");
        DirectoryReadRequest request = Request(await CaptureAsync(root), 10);
        File.Move(path, root.Resolve("absent.txt"));
        using CancellationTokenSource stop = new();
        int rootProbes = 0;
        int parentProbes = 0;
        WindowsDriveBoundary drive = new(location =>
        {
            int probes = location == request.Location ? ++parentProbes : ++rootProbes;
            if ((stage == "root" && location == root.Path && probes == 3) ||
                (stage == "parent" && location == request.Location && probes == 2))
            {
                stop.Cancel();
            }
            return DriveType.Fixed;
        });
        WindowsLocalDirectoryReader reader = new(new(), new RejectPathEnumeration(), drive);

        DirectoryReadOutcome outcome = await reader.ReadAsync(request, stop.Token);

        _ = Assert.IsInstanceOfType<DirectoryReadCancelled>(outcome);
        Assert.AreEqual(expectedParentProbes, parentProbes);
        Directory.Move(root.Resolve("parent"), root.Resolve("released"));
    }

    /// <summary>A directory requiring more than one native page returns every row once at the exact boundary.</summary>
    [TestMethod]
    public async Task ReadAsyncWhenDirectorySpansPagesPreservesAllDirectNames()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("parent");
        _ = root.CreateFile(@"parent\item.txt");
        string[] names = [.. Enumerable.Range(0, 640).Select(index => $"row-{index:D4}.txt")];
        foreach (string name in names)
        {
            _ = root.CreateFile(Path.Join("parent", name));
        }
        DirectoryReadRequest request = Request(await CaptureAsync(root), names.Length + 1);
        WindowsLocalDirectoryReader reader = new(new(), new RejectPathEnumeration());

        DirectoryReadSucceeded result = Assert.IsInstanceOfType<DirectoryReadSucceeded>(
            await reader.ReadAsync(request, CancellationToken.None));

        Assert.AreSame(DirectoryListingCompleteness.Complete, result.Listing.Completeness);
        CollectionAssert.AreEquivalent(names.Append("item.txt").ToArray(),
            result.Listing.Entries.Select(entry => entry.Name).ToArray());
        Directory.Move(root.Resolve("parent"), root.Resolve("released"));
    }

    private static DirectoryReadRequest Request(DescendantEntry entry, int limit)
    {
        return Assert.IsInstanceOfType<DirectoryReadRequestAccepted>(DirectoryReadRequest.Create(entry, limit)).Request;
    }

    private static async Task<DescendantEntry> CaptureAsync(TestOwnedTemporaryRoot root)
    {
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary());
        List<SelectionCandidate> rows = [];
        DescendantListing capture = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden,
            batch => rows.AddRange(batch.Candidates), CancellationToken.None);
        DescendantEntry entry = rows.Concat(capture.Candidates).Cast<DescendantSelectionCandidate>()
            .Single(candidate => candidate.Entry.RelativePath == @"parent\item.txt").Entry;
        Assert.IsTrue(await port.IsCurrentAsync(entry, CancellationToken.None));
        return entry;
    }
}
