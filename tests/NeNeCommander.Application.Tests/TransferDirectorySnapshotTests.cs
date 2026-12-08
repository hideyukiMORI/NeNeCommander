using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves original directory membership cannot be widened or erased after capture.</summary>
[TestClass]
public sealed class TransferDirectorySnapshotTests
{
    /// <summary>Direct members retain their exact identity, kind and caller-independent ordering.</summary>
    [TestMethod]
    public void CreateWhenCallerChangesMembersRetainsOriginalObservation()
    {
        VerifiedEntrySnapshot root = DirectoryMergeTestContext.Entry(@"C:\source");
        TransferDirectoryEntry file = DirectoryMergeTestContext.File(@"C:\source\first.txt");
        TransferDirectoryEntry directory = DirectoryMergeTestContext.Directory(@"C:\source\child");
        List<TransferDirectoryEntry> supplied = [file, directory];

        TransferDirectorySnapshot snapshot = TransferDirectorySnapshot.Create(root, supplied);
        supplied.Clear();

        Assert.AreSame(root, snapshot.Entry);
        Assert.HasCount(2, snapshot.Children);
        Assert.AreSame(file, snapshot.Children[0]);
        Assert.AreSame(DirectoryEntryKind.File, snapshot.Children[0].Kind);
        Assert.AreSame(directory, snapshot.Children[1]);
        Assert.AreSame(DirectoryEntryKind.Directory, snapshot.Children[1].Kind);
    }

    /// <summary>Foreign parents, deeper descendants and duplicate Windows names cannot become direct members.</summary>
    [TestMethod]
    [DataRow(@"C:\other\second.txt")]
    [DataRow(@"C:\source\deep\second.txt")]
    [DataRow(@"C:\source")]
    [DataRow(@"C:\")]
    [DataRow(@"C:\SOURCE\FIRST.TXT")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenChildIsForeignOrDuplicateRejectsMembership(string secondPath)
    {
        VerifiedEntrySnapshot root = DirectoryMergeTestContext.Entry(@"C:\source");
        TransferDirectoryEntry first = DirectoryMergeTestContext.File(@"C:\source\first.txt");
        TransferDirectoryEntry second = DirectoryMergeTestContext.File(secondPath);

        ArgumentException failure = Assert.ThrowsExactly<ArgumentException>(
            () => TransferDirectorySnapshot.Create(root, [first, second]));

        Assert.AreEqual("children", failure.ParamName);
    }

    /// <summary>Parent identity uses the existing provider comparer rather than record text equality.</summary>
    [TestMethod]
    public void CreateWhenWindowsParentCasingDiffersAdmitsTheSameParent()
    {
        TransferDirectoryEntry child = DirectoryMergeTestContext.File(@"c:\SOURCE\first.txt");

        TransferDirectorySnapshot snapshot = TransferDirectorySnapshot.Create(
            DirectoryMergeTestContext.Entry(@"C:\source"), [child]);

        Assert.AreSame(child, snapshot.Children[0]);
    }

    /// <summary>The validated membership is the stored single enumeration and immutable synchronization storage.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void CreateWhenCollectionChangesOrExposesStorageRetainsTheValidatedMember()
    {
        TransferDirectoryEntry child = DirectoryMergeTestContext.File(@"C:\source\first.txt");
        ChangingReceiptCollection<TransferDirectoryEntry> supplied = new(child, null!);

        TransferDirectorySnapshot snapshot = TransferDirectorySnapshot.Create(
            DirectoryMergeTestContext.Entry(@"C:\source"), supplied);
        IList storage = Assert.IsInstanceOfType<IList>(
            Assert.IsInstanceOfType<ICollection>(snapshot.Children).SyncRoot);

        _ = Assert.ThrowsExactly<NotSupportedException>(storage.Clear);
        _ = Assert.ThrowsExactly<NotSupportedException>(() => storage[0] = null);
        Assert.HasCount(1, snapshot.Children);
        Assert.AreSame(child, snapshot.Children[0]);
    }

    /// <summary>Missing identities, kinds and memberships are rejected at their owning constructor.</summary>
    [TestMethod]
    public void CreateWhenAnObservationIsMissingRejectsIt()
    {
        VerifiedEntrySnapshot root = DirectoryMergeTestContext.Entry(@"C:\source");

        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryEntry.Create(null!, DirectoryEntryKind.File), "entry");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryEntry.Create(root, null!), "kind");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectorySnapshot.Create(null!, []), "entry");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectorySnapshot.Create(root, null!), "children");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectorySnapshot.Create(root, [null!]), "child");
    }
}
