using System;
using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves complete frozen source membership and qualified relevant target containers using actual NTFS entries.</summary>
[TestClass]
public sealed class WindowsTransferTreeObservationTests
{
    /// <summary>Every source directory and child is frozen with the root first, including empty descendants.</summary>
    [TestMethod]
    public void CaptureSourceWhenTreeIsNestedOwnsEveryOriginalEntry()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.CreateDirectory("source/nested/empty");
        _ = root.WriteFile("source/nested/file", "contents");
        _ = root.WriteFile("source/root-file", "root");
        WindowsTransferTreeObservation observer = new(new WindowsDriveBoundary());
        TransferSourceTree tree = observer.CaptureSource(WindowsLocalOperationTestContext.LocalSnapshot(root.Resolve("source")), CancellationToken.None);
        Assert.HasCount(3, tree.Directories);
        Assert.AreEqual(5, tree.EntryCount);
        Assert.AreEqual(root.Resolve("source"), tree.Root.Entry.Path.CanonicalText);
        Assert.IsEmpty(tree.FindDirectory(PathOf(path))!.Children);
        observer.RevalidateSource(tree, CancellationToken.None);
    }

    /// <summary>A file rewrite is rejected even when its containing directory timestamp is restored.</summary>
    [TestMethod]
    [DataRow("rewrite")]
    [DataRow("replace")]
    [DataRow("add")]
    [DataRow("remove")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void RevalidateSourceWhenChildChangedRejectsWithoutRefreshingOriginal(string change)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.CreateDirectory("source");
        _ = root.WriteFile("source/file", "original");
        WindowsTransferTreeObservation observer = new(new WindowsDriveBoundary());
        TransferSourceTree tree = observer.CaptureSource(WindowsLocalOperationTestContext.LocalSnapshot(path), CancellationToken.None);
        DateTime stamp = Directory.GetLastWriteTimeUtc(path);
        ChangeChild(root, change);
        root.SetLastWriteTimeUtc("source", stamp);
        _ = Assert.Throws<IOException>(() => observer.RevalidateSource(tree, CancellationToken.None));
        _ = Assert.Throws<IOException>(() => observer.RevalidateSource(tree, CancellationToken.None));
        Assert.AreEqual(2, tree.EntryCount);
    }

    /// <summary>The originally inspected root identity must survive until complete source-tree capture.</summary>
    [TestMethod]
    public void CaptureSourceWhenInspectedRootChangedRefusesIt()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.CreateDirectory("source");
        FileEntrySnapshot original = WindowsLocalOperationTestContext.LocalSnapshot(path);
        root.SetLastWriteTimeUtc("source", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
        WindowsTransferTreeObservation observer = new(new WindowsDriveBoundary());
        _ = Assert.Throws<IOException>(() => observer.CaptureSource(original, CancellationToken.None));
    }

    /// <summary>Only matching target directories are enumerated; target-only descendants remain outside the copy claim.</summary>
    [TestMethod]
    public void CaptureMergeWhenTargetHasExtraTreeDoesNotTraverseItsContents()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source/nested");
        _ = root.WriteFile("source/nested/file", "desired");
        _ = root.CreateDirectory("target/nested");
        _ = root.WriteFile("target/nested/extra", "retained");
        _ = root.CreateDirectory("target/only");
        _ = root.CreateDirectory("foreign");
        _ = root.CreateJunction("target/only/link", "foreign");
        WindowsTransferTreeObservation observer = new(new WindowsDriveBoundary());
        TransferSourceTree source = observer.CaptureSource(WindowsLocalOperationTestContext.LocalSnapshot(root.Resolve("source")), CancellationToken.None);
        TransferDirectoryMergeEvidence evidence = observer.CaptureMerge(source, PathOf(root.Resolve("target")), CancellationToken.None);
        Assert.AreSame(source, evidence.Source);
        Assert.AreSame(source.Root, evidence.Root.Source);
        Assert.HasCount(2, evidence.Directories);
        Assert.HasCount(2, evidence.Root.Target.Children);
        Assert.AreEqual(root.Resolve("target/nested"), evidence.Directories[1].Target.Entry.Path.CanonicalText);
        Assert.AreEqual("retained", File.ReadAllText(root.Resolve("target/nested/extra")));
        observer.RevalidateTargets(evidence, CancellationToken.None);
    }

    /// <summary>A target-only entry remains identity-bound even though its bytes were never claimed copied.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void RevalidateTargetsWhenRetainedFileChangedRejectsOldBinding()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source");
        string target = root.CreateDirectory("target");
        _ = root.WriteFile("target/extra", "original");
        WindowsTransferTreeObservation observer = new(new WindowsDriveBoundary());
        TransferSourceTree source = observer.CaptureSource(WindowsLocalOperationTestContext.LocalSnapshot(root.Resolve("source")), CancellationToken.None);
        TransferDirectoryMergeEvidence evidence = observer.CaptureMerge(source, PathOf(target), CancellationToken.None);
        DateTime stamp = Directory.GetLastWriteTimeUtc(target);
        _ = root.WriteFile("target/extra", "changed length");
        root.SetLastWriteTimeUtc("target", stamp);
        _ = Assert.Throws<IOException>(() => observer.RevalidateTargets(evidence, CancellationToken.None));
        Assert.AreSame(source, evidence.Source);
    }

    /// <summary>Enumeration failure cannot become a partial tree or merge capability.</summary>
    [TestMethod]
    [DataRow("source")]
    [DataRow("target")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-018")]
    public void CaptureWhenRequiredDirectoryCannotBeListedRejectsWholeTree(string side)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source/nested");
        _ = root.CreateDirectory("target/nested");
        WindowsTransferTreeObservation observer = new(new WindowsDriveBoundary());
        if (side == "source")
        {
            _ = root.DenyDirectoryListing("source/nested");
            _ = Assert.Throws<UnauthorizedAccessException>(() => observer.CaptureSource(
                WindowsLocalOperationTestContext.LocalSnapshot(root.Resolve("source")), CancellationToken.None));
            return;
        }
        TransferSourceTree source = observer.CaptureSource(WindowsLocalOperationTestContext.LocalSnapshot(root.Resolve("source")), CancellationToken.None);
        _ = root.DenyDirectoryListing("target/nested");
        _ = Assert.Throws<UnauthorizedAccessException>(() => observer.CaptureMerge(source, PathOf(root.Resolve("target")), CancellationToken.None));
    }

    /// <summary>Traversal consumes an explicit work list rather than nesting one call per descendant.</summary>
    [TestMethod]
    public void CaptureSourceWhenTreeHasManyLevelsPreservesCompleteCoverage()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string relative = "source";
        for (int index = 0; index < 64; index++)
        {
            relative += "/d";
        }
        _ = root.CreateDirectory(relative);
        _ = root.WriteFile(relative + "/leaf", "deep");
        WindowsTransferTreeObservation observer = new(new WindowsDriveBoundary());
        TransferSourceTree tree = observer.CaptureSource(WindowsLocalOperationTestContext.LocalSnapshot(root.Resolve("source")), CancellationToken.None);
        Assert.HasCount(65, tree.Directories);
        Assert.AreEqual(66, tree.EntryCount);
        Assert.IsNotNull(tree.Find(PathOf(root.Resolve(relative + "/leaf"))));
    }

    private static void ChangeChild(TestOwnedTemporaryRoot root, string change)
    {
        switch (change)
        {
            case "rewrite":
                _ = root.WriteFile("source/file", "changed length");
                break;
            case "replace":
                root.ReplaceFilePreservingMetadata("source/file", "replaced");
                File.Delete(root.Resolve("source/file.original"));
                break;
            case "add":
                _ = root.WriteFile("source/extra", "new");
                break;
            case "remove":
                File.Delete(root.Resolve("source/file"));
                break;
            default:
                throw new AssertFailedException("Unknown mutation.");
        }
    }

    private static WindowsLocalPath PathOf(string text)
    {
        return Assert.IsInstanceOfType<WindowsLocalPath>(WindowsLocalOperationTestContext.ParsePath(text));
    }
}
