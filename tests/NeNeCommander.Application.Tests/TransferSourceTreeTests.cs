using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves a frozen source tree covers its exact original descendants without accepting unrelated observations.</summary>
[TestClass]
public sealed class TransferSourceTreeTests
{
    /// <summary>A complete nested tree retains roots, empty directories and files with provider-aware lookup.</summary>
    [TestMethod]
    public void CreateWhenTreeIsCompleteKeepsEveryOriginalMember()
    {
        TransferDirectoryEntry child = DirectoryMergeTestContext.Directory(@"C:\source\child");
        TransferDirectoryEntry empty = DirectoryMergeTestContext.Directory(@"C:\source\empty");
        TransferDirectoryEntry file = DirectoryMergeTestContext.File(@"C:\source\child\file.txt");
        TransferDirectorySnapshot root = DirectoryMergeTestContext.Contents(@"C:\source", child, empty);
        TransferDirectorySnapshot childContents = TransferDirectorySnapshot.Create(child.Entry, [file]);
        TransferDirectorySnapshot emptyContents = TransferDirectorySnapshot.Create(empty.Entry, []);

        TransferSourceTree tree = TransferSourceTree.Create([root, emptyContents, childContents]);

        Assert.AreSame(root, tree.Root);
        Assert.AreEqual(4, tree.EntryCount);
        Assert.AreSame(file, tree.Find(GatewayTestContext.ParsePath(@"c:\SOURCE\CHILD\FILE.TXT")));
        Assert.AreSame(childContents, tree.FindDirectory(child.Entry.Path));
        Assert.AreSame(DirectoryEntryKind.Directory, tree.Find(root.Entry.Path)?.Kind);
        Assert.IsNull(tree.Find(GatewayTestContext.ParsePath(@"C:\source\absent")));
        Assert.IsNull(tree.FindDirectory(file.Entry.Path));
    }

    /// <summary>Empty directory roots need no invented descendant observation.</summary>
    [TestMethod]
    public void CreateWhenRootIsEmptyRetainsOnlyItsOriginalIdentity()
    {
        TransferDirectorySnapshot root = DirectoryMergeTestContext.Contents(@"C:\source");

        TransferSourceTree tree = TransferSourceTree.Create([root]);

        Assert.AreEqual(1, tree.EntryCount);
        Assert.HasCount(1, tree.Directories);
        Assert.AreSame(root.Entry, tree.Find(root.Entry.Path)?.Entry);
    }

    /// <summary>Incomplete or foreign directory coverage cannot authorize work over a changed tree.</summary>
    [TestMethod]
    [DataRow("missing")]
    [DataRow("orphan")]
    [DataRow("duplicate")]
    [DataRow("wrong-full")]
    [DataRow("wrong-object")]
    [DataRow("file-as-directory")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    [TestProperty("ThreatId", "ADV-016")]
    public void CreateWhenDirectoryCoverageIsInvalidRejectsIt(string defect)
    {
        TransferDirectoryEntry child = DirectoryMergeTestContext.Directory(@"C:\source\child");
        TransferDirectorySnapshot root = DirectoryMergeTestContext.Contents(@"C:\source", child);
        TransferDirectorySnapshot contents = TransferDirectorySnapshot.Create(child.Entry, []);

        IReadOnlyList<TransferDirectorySnapshot> supplied = DefectiveCoverage(defect, root, contents);
        ArgumentException failure = Assert.ThrowsExactly<ArgumentException>(() => TransferSourceTree.Create(supplied));

        Assert.AreEqual("directories", failure.ParamName);
        string reason = defect == "duplicate" ? "exactly one original snapshot"
            : defect == "missing" ? "complete original membership" : "recorded parent membership";
        StringAssert.Contains(failure.Message, reason);
    }

    /// <summary>A provider-equivalent path spelling does not replace the full/object identity checks.</summary>
    [TestMethod]
    public void CreateWhenDirectorySpellingDiffersUsesTheProviderPathIdentity()
    {
        TransferDirectoryEntry child = DirectoryMergeTestContext.Directory(@"C:\source\child");
        TransferDirectorySnapshot root = DirectoryMergeTestContext.Contents(@"C:\source", child);
        VerifiedEntrySnapshot same = VerifiedEntrySnapshot.Create(
            GatewayTestContext.ParsePath(@"c:\SOURCE\CHILD"), child.Entry.Identity, child.Entry.ObjectIdentity);

        TransferSourceTree tree = TransferSourceTree.Create([root, TransferDirectorySnapshot.Create(same, [])]);

        Assert.AreSame(child, tree.Find(same.Path));
        Assert.AreSame(same, tree.FindDirectory(child.Entry.Path)?.Entry);
    }

    /// <summary>Caller mutations and synchronization storage cannot erase validated directory coverage.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void CreateWhenDirectoryCollectionChangesRetainsTheStoredCoverage()
    {
        TransferDirectorySnapshot root = DirectoryMergeTestContext.Contents(@"C:\source");
        ChangingReceiptCollection<TransferDirectorySnapshot> supplied = new(root, null!);

        TransferSourceTree tree = TransferSourceTree.Create(supplied);
        IList storage = Assert.IsInstanceOfType<IList>(
            Assert.IsInstanceOfType<ICollection>(tree.Directories).SyncRoot);

        _ = Assert.ThrowsExactly<NotSupportedException>(storage.Clear);
        Assert.AreSame(root, tree.Root);
        Assert.AreSame(root, tree.FindDirectory(root.Entry.Path));
        Assert.AreEqual(1, tree.EntryCount);
    }

    /// <summary>Absent or empty tree inputs and absent lookup paths are invalid rather than successful empty scope.</summary>
    [TestMethod]
    public void CreateWhenTreeInputIsAbsentRejectsIt()
    {
        TransferSourceTree tree = TransferSourceTree.Create([DirectoryMergeTestContext.Contents(@"C:\source")]);

        TransferConflictTestContext.AssertNullParameter(() => TransferSourceTree.Create(null!), "directories");
        TransferConflictTestContext.AssertNullParameter(() => TransferSourceTree.Create([null!]), "directory");
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferSourceTree.Create([]));
        StringAssert.Contains(rejected.Message, "root directory");
        TransferConflictTestContext.AssertNullParameter(() => tree.Find(null!), "path");
        TransferConflictTestContext.AssertNullParameter(() => tree.FindDirectory(null!), "path");
    }

    private static IReadOnlyList<TransferDirectorySnapshot> DefectiveCoverage(
        string defect, TransferDirectorySnapshot root, TransferDirectorySnapshot child)
    {
        VerifiedEntrySnapshot changed = DirectoryMergeTestContext.Entry(@"C:\changed");
        return defect switch
        {
            "missing" => [root],
            "orphan" => [root, child, DirectoryMergeTestContext.Contents(@"C:\unrelated")],
            "duplicate" => [root, child, child],
            "wrong-full" => [root, TransferDirectorySnapshot.Create(
                VerifiedEntrySnapshot.Create(child.Entry.Path, changed.Identity, child.Entry.ObjectIdentity), [])],
            "wrong-object" => [root, TransferDirectorySnapshot.Create(
                VerifiedEntrySnapshot.Create(child.Entry.Path, child.Entry.Identity, changed.ObjectIdentity), [])],
            "file-as-directory" => [TransferDirectorySnapshot.Create(root.Entry,
                [TransferDirectoryEntry.Create(child.Entry, DirectoryEntryKind.File)]), child],
            _ => throw new ArgumentOutOfRangeException(nameof(defect)),
        };
    }
}
