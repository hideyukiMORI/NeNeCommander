using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves root aliases and unrepresentable descendant targets fail before execution.</summary>
[TestClass]
public sealed class TransferDirectoryEvidenceBoundaryTests
{
    /// <summary>A target root cannot alias a different original source directory.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CreateWhenTargetRootAliasesSourceDescendantRejectsIt()
    {
        DirectoryMergeEvidenceTestContext fixture = new();
        VerifiedEntrySnapshot target = VerifiedEntrySnapshot.Create(fixture.TargetRoot.Entry.Path,
            fixture.TargetRoot.Entry.Identity, fixture.SourceChild.Entry.ObjectIdentity);
        TransferMergeDirectory root = TransferMergeDirectory.Create(fixture.SourceRoot,
            TransferDirectorySnapshot.Create(target, fixture.TargetRoot.Children));
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryMergeEvidence.Create(fixture.Source, [root, fixture.Child]));
        StringAssert.Contains(rejected.Message, "alias an original source directory");
    }

    /// <summary>A valid maximum-length parent must not silently shorten or omit a child that cannot fit.</summary>
    [TestMethod]
    [DataRow("merge")]
    [DataRow("copy")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-015")]
    public void CreateWhenChildTargetExceedsPathBoundaryRejectsIt(string action)
    {
        TransferDirectoryEntry child = DirectoryMergeTestContext.Directory("C:/source/child");
        TransferDirectorySnapshot original = DirectoryMergeTestContext.Contents("C:/source", child);
        TransferSourceTree tree = TransferSourceTree.Create([original, TransferDirectorySnapshot.Create(child.Entry, [])]);
        VerifiedEntrySnapshot shortTarget = DirectoryMergeTestContext.Entry("D:/target");
        VerifiedEntrySnapshot longTarget = VerifiedEntrySnapshot.Create(GatewayTestContext.ParsePath("D:/" + new string('x', 32763)),
            shortTarget.Identity, shortTarget.ObjectIdentity);
        if (action == "merge")
        {
            TransferMergeDirectory binding = TransferMergeDirectory.Create(original, TransferDirectorySnapshot.Create(longTarget, []));
            ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryMergeEvidence.Create(tree, [binding]));
            StringAssert.Contains(rejected.Message, "not representable");
        }
        else
        {
            TransferDirectoryPlanEntry root = TransferDirectoryPlanEntry.Copy(tree.Find(original.Entry.Path)!, longTarget.Path, null);
            TransferDirectoryPlanEntry mapped = TransferDirectoryPlanEntry.Copy(child, GatewayTestContext.ParsePath("D:/other"), null);
            ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(tree, TransferResolution.None, [root, mapped]));
            StringAssert.Contains(rejected.Message, "cannot be represented");
        }
    }

    /// <summary>A grandchild binding cannot bypass the omitted original parent binding.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenGrandchildBindingOmitsParentRejectsIt()
    {
        TransferDirectoryEntry child = DirectoryMergeTestContext.Directory("C:/source/child");
        TransferDirectoryEntry grandchild = DirectoryMergeTestContext.Directory("C:/source/child/grandchild");
        TransferDirectorySnapshot root = DirectoryMergeTestContext.Contents("C:/source", child);
        TransferDirectorySnapshot nested = TransferDirectorySnapshot.Create(child.Entry, [grandchild]);
        TransferDirectorySnapshot leaf = TransferDirectorySnapshot.Create(grandchild.Entry, []);
        TransferSourceTree tree = TransferSourceTree.Create([root, nested, leaf]);
        TransferMergeDirectory rootBinding = TransferMergeDirectory.Create(root, DirectoryMergeTestContext.Contents("D:/target"));
        TransferMergeDirectory leafBinding = TransferMergeDirectory.Create(leaf, DirectoryMergeTestContext.Contents("D:/target/child/grandchild"));
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryMergeEvidence.Create(tree, [rootBinding, leafBinding]));
        StringAssert.Contains(rejected.Message, "original parent binding");
    }

}
