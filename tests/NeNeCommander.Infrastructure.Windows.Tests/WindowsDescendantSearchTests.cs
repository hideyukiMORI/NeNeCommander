using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Directories;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Verifies descendant capture against owned NTFS locations and no-follow handles.</summary>
[TestClass]
public sealed class WindowsDescendantSearchTests
{
    /// <summary>Only visible descendants are retained and replacement cannot inherit an old reveal.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task CaptureAsyncWhenNamesRepeatKeepsPathsAndRejectsReplacementAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("folder");
        _ = root.CreateFile(@"folder\same.txt");
        _ = root.CreateFile("same.txt");
        _ = root.CreateHiddenDirectory("secret");
        _ = root.CreateFile(@"secret\other.txt");
        _ = root.CreateJunction("link", "folder");
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary());

        DescendantListing result = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, CancellationToken.None);

        Assert.AreEqual(SelectionResultStatus.Complete, result.Status);
        DescendantEntry[] entries = [.. result.Candidates.Cast<DescendantSelectionCandidate>().Select(row => row.Entry)];
        string[] expected = ["folder", @"folder\same.txt", "same.txt"];
        CollectionAssert.AreEqual(expected, entries.Select(entry => entry.RelativePath).ToArray());
        Assert.IsTrue(await port.IsCurrentAsync(entries[1], CancellationToken.None));
        File.Move(root.Resolve(@"folder\same.txt"), root.Resolve("old.txt"));
        _ = root.CreateFile(@"folder\same.txt");
        Assert.IsFalse(await port.IsCurrentAsync(entries[1], CancellationToken.None));
        DescendantListing shown = await port.CaptureAsync(root.Path, HiddenItemVisibility.Shown, CancellationToken.None);
        Assert.AreEqual(SelectionResultStatus.Complete, shown.Status);
        Assert.HasCount(6, shown.Candidates);
    }

    /// <summary>A replaced root or a junction in the root chain cannot authorize reveal or traversal.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task IsCurrentAsyncWhenRootIsReplacedRejectsEvenSameTargetIdentityAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string folder = root.CreateDirectory("folder");
        _ = root.CreateFile(@"folder\same.txt");
        WindowsLocalPath path = Assert.IsInstanceOfType<WindowsLocalPath>(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(folder)).Path);
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary());
        DescendantListing before = await port.CaptureAsync(path, HiddenItemVisibility.Hidden, CancellationToken.None);
        DescendantEntry held = Assert.IsInstanceOfType<DescendantSelectionCandidate>(before.Candidates[0]).Entry;

        Directory.Move(folder, root.Resolve("previous"));
        _ = root.CreateDirectory("folder");
        File.Move(root.Resolve(@"previous\same.txt"), root.Resolve(@"folder\same.txt"));
        Assert.IsFalse(await port.IsCurrentAsync(held, CancellationToken.None));
        string alias = root.CreateJunction("alias", "folder");
        WindowsLocalPath link = Assert.IsInstanceOfType<WindowsLocalPath>(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(alias)).Path);
        DescendantListing refused = await port.CaptureAsync(link, HiddenItemVisibility.Hidden, CancellationToken.None);
        Assert.AreEqual(SelectionResultStatus.TraversalFailed, refused.Status);
        Assert.HasCount(0, refused.Candidates);
    }

    /// <summary>Denied descent must discard all siblings rather than report partial success.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task CaptureAsyncWhenSubtreeIsDeniedRefusesWholeSourceAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateFile("a.txt");
        _ = root.DenyDirectoryListing("closed");
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary());

        DescendantListing result = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, CancellationToken.None);

        Assert.AreEqual(SelectionResultStatus.TraversalDenied, result.Status);
        Assert.HasCount(0, result.Candidates);
    }

    /// <summary>Drive roots, network drives and cancellation cannot start a walk.</summary>
    [TestMethod]
    public async Task CaptureAsyncWhenProviderNotAdmittedStopsBeforeOpenAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        int probes = 0;
        WindowsDriveBoundary drive = new(_ => { probes++; return DriveType.Network; });
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary(), drive);
        WindowsLocalPath volume = Assert.IsInstanceOfType<WindowsLocalPath>(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"C:\")).Path);

        DescendantListing rejected = await port.CaptureAsync(volume, HiddenItemVisibility.Hidden, CancellationToken.None);
        Assert.AreEqual(SelectionResultStatus.TraversalUnsupported, rejected.Status);
        Assert.AreEqual(0, probes);
        DescendantListing mapped = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, CancellationToken.None);
        Assert.AreEqual(SelectionResultStatus.TraversalUnsupported, mapped.Status);
        Assert.AreEqual(1, probes);
        _ = await Assert.ThrowsAsync<OperationCanceledException>(() => port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, new CancellationToken(true)));
        Assert.AreEqual(1, probes);
    }

    /// <summary>The exact depth limit admits a leaf and one further component refuses every row.</summary>
    [TestMethod]
    public async Task CaptureAsyncWhenDepthExceededReturnsNoRowsAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = string.Join("\\", Enumerable.Repeat("a", DescendantListing.MaximumDepth));
        _ = root.CreateDirectory(path);
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary());
        DescendantListing exact = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, CancellationToken.None);
        Assert.AreEqual(SelectionResultStatus.Complete, exact.Status);
        Assert.HasCount(DescendantListing.MaximumDepth, exact.Candidates);

        _ = root.CreateFile(path + @"\extra");
        DescendantListing refused = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, CancellationToken.None);
        Assert.AreEqual(SelectionResultStatus.TraversalLimit, refused.Status);
        Assert.HasCount(0, refused.Candidates);
    }
}
