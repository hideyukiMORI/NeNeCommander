using System;
using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves real native directory observation and distinct original versus merge-container identity rules.</summary>
[TestClass]
public sealed class WindowsTransferDirectoryObservationTests
{
    /// <summary>Complete direct membership includes hidden entries in deterministic provider-aware order.</summary>
    [TestMethod]
    public void CaptureWhenDirectoryContainsMixedChildrenRetainsNativeFactsInOrder()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.WriteFile("z.txt", "last");
        _ = root.CreateDirectory("Middle");
        _ = root.CreateHiddenFile("a.txt");
        TransferDirectorySnapshot captured = WindowsTransferDirectoryObservation.Capture(root.Path, new WindowsDriveBoundary(), CancellationToken.None);
        Assert.HasCount(3, captured.Children);
        Assert.AreEqual(root.Resolve("a.txt"), captured.Children[0].Entry.Path.CanonicalText);
        Assert.AreSame(DirectoryEntryKind.File, captured.Children[0].Kind);
        Assert.AreEqual(root.Resolve("Middle"), captured.Children[1].Entry.Path.CanonicalText);
        Assert.AreSame(DirectoryEntryKind.Directory, captured.Children[1].Kind);
        Assert.AreEqual(root.Resolve("z.txt"), captured.Children[2].Entry.Path.CanonicalText);
        foreach (TransferDirectoryEntry child in captured.Children)
        {
            Assert.AreEqual(WindowsLocalOperationTestContext.LocalSnapshot(child.Entry.Path.CanonicalText).Identity, child.Entry.Identity);
            Assert.AreEqual(WindowsFileIdentifier.Describe(child.Entry.Path.CanonicalText), child.Entry.ObjectIdentity.Value);
        }
    }

    /// <summary>A changed directory timestamp may retain the merge-container object but never its original preflight identity.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void RevalidateWhenDirectoryMetadataChangesKeepsOriginalBaseline()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath path = PathOf(root.CreateDirectory("directory"));
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(path, WindowsTransferLeaseAccess.Directory, new WindowsDriveBoundary());
        VerifiedEntrySnapshot original = lease.Baseline;
        root.SetLastWriteTimeUtc("directory", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
        lease.RevalidateObject();
        _ = Assert.Throws<IOException>(lease.Revalidate);
        Assert.AreSame(original, lease.Baseline);
        _ = Assert.Throws<IOException>(lease.Revalidate);
    }

    /// <summary>Existing-file admission remains separate from the directory terminal contract.</summary>
    [TestMethod]
    public void OpenWhenDirectoryAccessNamesFileRefusesAndReleasesIt()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath path = PathOf(root.WriteFile("file", "original"));
        _ = Assert.Throws<IOException>(() =>
        {
            using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(path, WindowsTransferLeaseAccess.Directory, new WindowsDriveBoundary());
        });
        File.Move(path.CanonicalText, root.Resolve("renamed"));
        Assert.AreEqual("original", File.ReadAllText(root.Resolve("renamed")));
    }

    /// <summary>A direct junction is never presented as an ordinary child or traversed.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public void CaptureWhenDirectChildIsJunctionRefusesWholeObservation()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath path = PathOf(root.CreateDirectory("source"));
        _ = root.CreateDirectory("foreign");
        string foreign = root.WriteFile("foreign/keep", "untouched");
        _ = root.CreateJunction("source/link", "foreign");
        _ = Assert.Throws<IOException>(() => WindowsTransferDirectoryObservation.Capture(path, new WindowsDriveBoundary(), CancellationToken.None));
        Assert.AreEqual("untouched", File.ReadAllText(foreign));
    }

    /// <summary>Cancellation requested by the existing drive boundary stops before a successful snapshot and releases its handles.</summary>
    [TestMethod]
    [DataRow(1)]
    [DataRow(3)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-011")]
    public void CaptureWhenCancellationArrivesDuringObservationDoesNotPublish(int cancelAt)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath path = PathOf(root.CreateDirectory("source"));
        _ = root.WriteFile("source/first", "one");
        _ = root.WriteFile("source/second", "two");
        using CancellationTokenSource cancellation = new();
        int queries = 0;
        WindowsDriveBoundary boundary = new(_ =>
        {
            if (++queries == cancelAt)
            {
                cancellation.Cancel();
            }
            return DriveType.Fixed;
        });
        _ = Assert.Throws<OperationCanceledException>(() => WindowsTransferDirectoryObservation.Capture(path, boundary, cancellation.Token));
        Directory.Move(path.CanonicalText, root.Resolve("renamed"));
        Assert.AreEqual("one", File.ReadAllText(root.Resolve("renamed/first")));
    }

    /// <summary>A later directory rewrite observed during the final boundary check cannot publish the earlier membership.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CaptureWhenDirectoryChangesBeforeFinalCaptureRefusesIt()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        WindowsLocalPath path = PathOf(root.CreateDirectory("source"));
        int queries = 0;
        WindowsDriveBoundary boundary = new(_ =>
        {
            if (++queries == 3)
            {
                root.SetLastWriteTimeUtc("source", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
            }
            return DriveType.Fixed;
        });
        _ = Assert.Throws<IOException>(() => WindowsTransferDirectoryObservation.Capture(path, boundary, CancellationToken.None));
        Assert.AreEqual(3, queries);
    }

    /// <summary>Pre-cancelled work never asks the provider to open or classify a path.</summary>
    [TestMethod]
    public void CaptureWhenAlreadyCancelledDoesNotQueryDrive()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        int queries = 0;
        WindowsDriveBoundary boundary = new(_ => { queries++; return DriveType.Fixed; });
        _ = Assert.Throws<OperationCanceledException>(() => WindowsTransferDirectoryObservation.Capture(root.Path, boundary, new CancellationToken(true)));
        Assert.AreEqual(0, queries);
    }

    /// <summary>Cancellation from the final native revalidation cannot become a successful empty observation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-011")]
    public void CaptureWhenFinalNativeObservationCancelsDoesNotPublishEmptyDirectory()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        using CancellationTokenSource cancellation = new();
        int queries = 0;
        WindowsDriveBoundary boundary = new(_ =>
        {
            if (++queries == 3)
            {
                cancellation.Cancel();
            }
            return DriveType.Fixed;
        });
        _ = Assert.Throws<OperationCanceledException>(() => WindowsTransferDirectoryObservation.Capture(root.Path, boundary, cancellation.Token));
        Assert.AreEqual(3, queries);
    }

    private static WindowsLocalPath PathOf(string text)
    {
        return Assert.IsInstanceOfType<WindowsLocalPath>(WindowsLocalOperationTestContext.ParsePath(text));
    }
}
