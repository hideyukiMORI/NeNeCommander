using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Directories;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.FileOperations;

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

        DescendantListing result = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);

        Assert.AreEqual(SelectionResultStatus.Complete, result.Status);
        DescendantEntry[] entries = [.. result.Candidates.Cast<DescendantSelectionCandidate>().Select(row => row.Entry)];
        string[] expected = ["folder", @"folder\same.txt", "same.txt"];
        CollectionAssert.AreEqual(expected, entries.Select(entry => entry.RelativePath).ToArray());
        Assert.IsTrue(await port.IsCurrentAsync(entries[1], CancellationToken.None));
        File.Move(root.Resolve(@"folder\same.txt"), root.Resolve("old.txt"));
        _ = root.CreateFile(@"folder\same.txt");
        Assert.IsFalse(await port.IsCurrentAsync(entries[1], CancellationToken.None));
        DescendantListing shown = await port.CaptureAsync(root.Path, HiddenItemVisibility.Shown, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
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
        DescendantListing before = await port.CaptureAsync(path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
        DescendantEntry held = Assert.IsInstanceOfType<DescendantSelectionCandidate>(before.Candidates[0]).Entry;

        Directory.Move(folder, root.Resolve("previous"));
        _ = root.CreateDirectory("folder");
        File.Move(root.Resolve(@"previous\same.txt"), root.Resolve(@"folder\same.txt"));
        Assert.IsFalse(await port.IsCurrentAsync(held, CancellationToken.None));
        string alias = root.CreateJunction("alias", "folder");
        WindowsLocalPath link = Assert.IsInstanceOfType<WindowsLocalPath>(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(alias)).Path);
        DescendantListing refused = await port.CaptureAsync(link, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
        Assert.AreEqual(SelectionResultStatus.TraversalFailed, refused.Status);
        Assert.HasCount(0, refused.Candidates);
    }

    /// <summary>A junction to the original parent cannot revive a captured path, even for the same file.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task IsCurrentAsyncWhenParentBecomesJunctionRejectsSameFileAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string parent = root.CreateDirectory("parent");
        _ = root.CreateFile(@"parent\item.txt");
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary());
        DescendantListing before = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
        DescendantEntry entry = before.Candidates.Cast<DescendantSelectionCandidate>()
            .Single(candidate => candidate.Entry.RelativePath == @"parent\item.txt").Entry;
        Assert.IsTrue(await port.IsCurrentAsync(entry, CancellationToken.None));

        Directory.Move(parent, root.Resolve("original"));
        Assert.IsFalse(await port.IsCurrentAsync(entry, CancellationToken.None));
        _ = root.CreateJunction("parent", "original");

        Assert.IsFalse(await port.IsCurrentAsync(entry, CancellationToken.None));
        DescendantListing after = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
        Assert.AreEqual(SelectionResultStatus.Complete, after.Status);
        DescendantEntry actual = after.Candidates.Cast<DescendantSelectionCandidate>()
            .Single(candidate => candidate.Entry.RelativePath == @"original\item.txt").Entry;
        Assert.AreEqual(entry.Identity, actual.Identity);
        Assert.AreEqual(entry.RootIdentity, actual.RootIdentity);
        Assert.HasCount(2, after.Candidates);
        Assert.IsTrue(await port.IsCurrentAsync(actual, CancellationToken.None));
    }

    /// <summary>Changing drive classification invalidates reveal, and pre-cancellation skips even the probe.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task IsCurrentAsyncWhenDriveChangesRejectsBeforeOpeningAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateFile("item.txt");
        int probes = 0;
        DriveType type = DriveType.Fixed;
        WindowsDriveBoundary drive = new(_ => { probes++; return type; });
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary(), drive);
        DescendantListing before = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
        DescendantEntry entry = Assert.IsInstanceOfType<DescendantSelectionCandidate>(before.Candidates[0]).Entry;
        int initial = probes;

        Assert.IsFalse(await port.IsCurrentAsync(entry, new CancellationToken(true)));
        Assert.AreEqual(initial, probes);
        type = DriveType.Removable;
        Assert.IsFalse(await port.IsCurrentAsync(entry, CancellationToken.None));
        Assert.AreEqual(initial + 1, probes);
    }

    /// <summary>Fixed-only admission cannot broaden to removable volumes when acquiring the lease.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task CaptureAsyncWhenDriveChangesDuringAdmissionRejectsBeforeWalkAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateFile("item.txt");
        int reads = 0;
        WindowsDriveBoundary drive = new(_ => ++reads == 1 ? DriveType.Fixed : DriveType.Removable);
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary(), drive);

        DescendantListing result = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);

        Assert.AreEqual(SelectionResultStatus.TraversalFailed, result.Status);
        Assert.HasCount(0, result.Candidates);
        Assert.AreEqual(2, reads);
    }

    /// <summary>Both the parent and root must remain admitted at their last lease check.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow("parent", 3)]
    [DataRow("root", 4)]
    public async Task IsCurrentAsyncWhenDriveChangesDuringRevalidationRejectsRevealAsync(string scope, int lastProbe)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("folder");
        _ = root.CreateFile(@"folder\item.txt");
        WindowsLocalIoExecutionBoundary execution = new();
        WindowsDescendantSearchPort capture = new(execution);
        DescendantListing before = await capture.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
        DescendantEntry entry = before.Candidates.Cast<DescendantSelectionCandidate>()
            .Single(candidate => candidate.Entry.RelativePath == @"folder\item.txt").Entry;
        FileSystemPath watched = scope == "parent" ? Assert.IsInstanceOfType<WindowsLocalPath>(entry.Path.Parent) : root.Path;
        int probes = 0;
        WindowsDriveBoundary drive = new(path => path == watched && ++probes == lastProbe ? DriveType.Removable : DriveType.Fixed);
        WindowsDescendantSearchPort port = new(execution, drive);

        Assert.IsFalse(await port.IsCurrentAsync(entry, CancellationToken.None));
        Assert.AreEqual(lastProbe, probes);
    }

    /// <summary>Access denied at the drive probe cannot publish names or authorize a reveal.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task CaptureAsyncWhenDriveProbeDeniedRefusesBothOperationsAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateFile("item.txt");
        WindowsLocalIoExecutionBoundary execution = new();
        WindowsDescendantSearchPort capture = new(execution);
        DescendantListing before = await capture.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
        DescendantEntry entry = Assert.IsInstanceOfType<DescendantSelectionCandidate>(before.Candidates[0]).Entry;
        WindowsDescendantSearchPort denied = new(execution, new WindowsDriveBoundary(_ => throw new UnauthorizedAccessException()));

        DescendantListing result = await denied.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);

        Assert.AreEqual(SelectionResultStatus.TraversalDenied, result.Status);
        Assert.HasCount(0, result.Candidates);
        Assert.IsFalse(await denied.IsCurrentAsync(entry, CancellationToken.None));
    }

    /// <summary>Translate the HRESULT and wrapped native forms without accepting a changed directory.</summary>
    [TestMethod]
    [DataRow("path")]
    [DataRow("length-hresult")]
    [DataRow("length-native")]
    [DataRow("denied-hresult")]
    [DataRow("denied-native")]
    [DataRow("unsupported")]
    [DataRow("special")]
    [DataRow("other")]
    public async Task CaptureAsyncWhenNativeFailureHasKnownCausePublishesOnlyThatRefusalAsync(string scenario)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        IOException error = scenario switch
        {
            "path" => new PathTooLongException(),
            "length-hresult" => new IOException("Query", unchecked((int)0x800700CE)),
            "length-native" => new IOException("Open", new Win32Exception(206)),
            "denied-hresult" => new IOException("Query", unchecked((int)0x80070005)),
            "denied-native" => new IOException("Open", new Win32Exception(5)),
            "unsupported" => new WindowsOverwriteRefusalException(TransferOverwriteUnavailableReason.UnsupportedLocation, null),
            "special" => new WindowsOverwriteRefusalException(TransferOverwriteUnavailableReason.SpecialAttributes, null),
            _ => new IOException("Open", new Win32Exception(3))
        };
        WindowsDriveBoundary drive = new(_ => throw error);
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary(), drive);

        DescendantListing result = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);

        SelectionResultStatus expected = scenario switch
        {
            "path" or "length-hresult" or "length-native" => SelectionResultStatus.TraversalLimit,
            "denied-hresult" or "denied-native" => SelectionResultStatus.TraversalDenied,
            "unsupported" => SelectionResultStatus.TraversalUnsupported,
            _ => SelectionResultStatus.TraversalFailed
        };
        Assert.AreEqual(expected, result.Status);
        Assert.HasCount(0, result.Candidates);
    }

    /// <summary>Missing dependencies and query inputs must fail synchronously before I/O scheduling.</summary>
    [TestMethod]
    public void SearchWhenRequiredInputsAreMissingRejectsBeforeScheduling()
    {
        WindowsLocalIoExecutionBoundary[] executions = new WindowsLocalIoExecutionBoundary[1];
        WindowsDriveBoundary[] drives = new WindowsDriveBoundary[1];
        WindowsLocalPath[] roots = new WindowsLocalPath[1];
        HiddenItemVisibility[] visibility = new HiddenItemVisibility[1];
        DescendantEntry[] entries = new DescendantEntry[1];
        WindowsLocalIoExecutionBoundary execution = new();
        WindowsDescendantSearchPort port = new(execution);
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();

        Assert.AreEqual("execution", Assert.ThrowsExactly<ArgumentNullException>(
            () => new WindowsDescendantSearchPort(executions[0])).ParamName);
        Assert.AreEqual("drive", Assert.ThrowsExactly<ArgumentNullException>(
            () => new WindowsDescendantSearchPort(execution, drives[0])).ParamName);
        Assert.AreEqual("root", Assert.ThrowsExactly<ArgumentNullException>(
            () => port.CaptureAsync(roots[0], HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None)).ParamName);
        Assert.AreEqual("visibility", Assert.ThrowsExactly<ArgumentNullException>(
            () => port.CaptureAsync(root.Path, visibility[0], static _ => Assert.Fail("Unexpected batch."), CancellationToken.None)).ParamName);
        Assert.AreEqual("entry", Assert.ThrowsExactly<ArgumentNullException>(
            () => port.IsCurrentAsync(entries[0], CancellationToken.None)).ParamName);
    }

    /// <summary>A denied child does not hide readable siblings and must not report a complete search.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task CaptureAsyncWhenSubtreeIsDeniedPreservesReadableSiblingsAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateFile("a.txt");
        _ = root.DenyDirectoryListing("closed");
        _ = root.CreateFile("z.txt");
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary());
        System.Collections.Generic.List<string> names = [];

        DescendantListing result = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden,
            batch => names.AddRange(batch.Candidates.Cast<DescendantSelectionCandidate>().Select(item => item.Entry.Name)),
            CancellationToken.None);

        Assert.AreEqual(SelectionResultStatus.TraversalDenied, result.Status);
        Assert.HasCount(0, result.Candidates);
        CollectionAssert.Contains(names, "a.txt");
        CollectionAssert.Contains(names, "z.txt");
    }

    /// <summary>Network drive roots, network folders and cancellation cannot start a walk.</summary>
    [TestMethod]
    public async Task CaptureAsyncWhenProviderNotAdmittedStopsBeforeOpenAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        int probes = 0;
        WindowsDriveBoundary drive = new(_ => { probes++; return DriveType.Network; });
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary(), drive);
        WindowsLocalPath volume = Assert.IsInstanceOfType<WindowsLocalPath>(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"C:\")).Path);

        DescendantListing rejected = await port.CaptureAsync(volume, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
        Assert.AreEqual(SelectionResultStatus.TraversalUnsupported, rejected.Status);
        Assert.AreEqual(1, probes);
        DescendantListing mapped = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
        Assert.AreEqual(SelectionResultStatus.TraversalUnsupported, mapped.Status);
        Assert.AreEqual(2, probes);
        _ = await Assert.ThrowsAsync<OperationCanceledException>(() => port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), new CancellationToken(true)));
        Assert.AreEqual(2, probes);
    }

    /// <summary>A level beyond the former depth cutoff remains searchable.</summary>
    [TestMethod]
    public async Task CaptureAsyncWhenDepthExceedsFormerLimitRetainsChildAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = string.Join("\\", Enumerable.Repeat("a", 32));
        _ = root.CreateDirectory(path);
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary());
        DescendantListing exact = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
        Assert.AreEqual(SelectionResultStatus.Complete, exact.Status);
        Assert.HasCount(32, exact.Candidates);

        _ = root.CreateFile(path + @"\extra");
        DescendantListing deeper = await port.CaptureAsync(root.Path, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
        Assert.AreEqual(SelectionResultStatus.Complete, deeper.Status);
        Assert.HasCount(33, deeper.Candidates);
    }
}
