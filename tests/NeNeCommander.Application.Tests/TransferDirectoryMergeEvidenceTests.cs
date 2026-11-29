using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves existing-directory coverage retains the exact original tree and cannot omit or substitute a nested target.</summary>
[TestClass]
public sealed class TransferDirectoryMergeEvidenceTests
{
    /// <summary>Matching directories are bound while target-only contents and a file-versus-directory collision remain explicit.</summary>
    [TestMethod]
    public void CreateWhenRelevantCoverageIsCompleteRetainsOriginalAndPreservedMembers()
    {
        DirectoryMergeEvidenceTestContext fixture = new();

        TransferDirectoryMergeEvidence evidence = TransferDirectoryMergeEvidence.Create(fixture.Source, [fixture.Root, fixture.Child]);

        Assert.AreSame(fixture.Source, evidence.Source);
        Assert.AreSame(fixture.Root, evidence.Root);
        Assert.AreSame(fixture.Child, evidence.Find(GatewayTestContext.ParsePath(@"c:\SOURCE\CHILD")));
        Assert.IsNull(evidence.Find(fixture.SourceNew.Entry.Path));
        Assert.AreSame(fixture.TargetRoot.Children[1], evidence.Root.Target.Children[1]);
        Assert.AreSame(fixture.TargetChild.Children[1], evidence.Directories[1].Target.Children[1]);
        Assert.HasCount(2, evidence.Directories);
    }

    /// <summary>Incomplete, duplicate, foreign or substituted mappings cannot be admitted.</summary>
    [TestMethod]
    [DataRow("missing-child")]
    [DataRow("foreign-source")]
    [DataRow("wrong-root-order")]
    [DataRow("duplicate-source")]
    [DataRow("duplicate-target")]
    [DataRow("duplicate-target-object")]
    [DataRow("wrong-target-path")]
    [DataRow("wrong-target-full")]
    [DataRow("unexpected-kind-pair")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    [TestProperty("ThreatId", "ADV-016")]
    public void CreateWhenRelevantCoverageIsInvalidRejectsIt(string defect)
    {
        DirectoryMergeEvidenceTestContext fixture = new();

        IReadOnlyList<TransferMergeDirectory> mappings = DefectiveMappings(defect, fixture);

        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryMergeEvidence.Create(fixture.Source, mappings));
        string reason = defect == "wrong-root-order" ? "first binding"
            : defect is "foreign-source" or "duplicate-source" or "duplicate-target" or "duplicate-target-object"
                ? "unique exact source directories" : "Nested merge coverage";
        StringAssert.Contains(rejected.Message, reason);
    }

    /// <summary>A destination-only directory cannot alias an original source child even though it is not traversed.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CreateWhenRetainedDestinationDirectoryAliasesSourceRejectsIt()
    {
        DirectoryMergeEvidenceTestContext fixture = new();
        VerifiedEntrySnapshot extra = DirectoryMergeTestContext.Entry(@"D:\destination\source\alias");
        TransferDirectoryEntry alias = TransferDirectoryEntry.Create(
            VerifiedEntrySnapshot.Create(extra.Path, extra.Identity, fixture.SourceChild.Entry.ObjectIdentity),
            fixture.SourceRoot.Children[0].Kind);
        TransferDirectorySnapshot target = TransferDirectorySnapshot.Create(fixture.TargetRoot.Entry,
            [.. fixture.TargetRoot.Children, alias]);
        TransferMergeDirectory root = TransferMergeDirectory.Create(fixture.SourceRoot, target);

        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryMergeEvidence.Create(fixture.Source, [root, fixture.Child]));
        StringAssert.Contains(rejected.Message, "retained target directory");
    }

    /// <summary>A source directory alias cannot occur twice under different child paths.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CreateWhenSourceRepeatsDirectoryObjectRejectsIt()
    {
        TransferDirectoryEntry first = DirectoryMergeTestContext.Directory(@"C:\source\first");
        VerifiedEntrySnapshot second = DirectoryMergeTestContext.Entry(@"C:\source\second");
        TransferDirectoryEntry alias = TransferDirectoryEntry.Create(
            VerifiedEntrySnapshot.Create(second.Path, second.Identity, first.Entry.ObjectIdentity), first.Kind);
        TransferDirectorySnapshot root = DirectoryMergeTestContext.Contents(@"C:\source", first, alias);
        TransferSourceTree tree = TransferSourceTree.Create([root,
            TransferDirectorySnapshot.Create(first.Entry, []), TransferDirectorySnapshot.Create(alias.Entry, [])]);
        TransferMergeDirectory pair = TransferMergeDirectory.Create(root, DirectoryMergeTestContext.Contents(@"D:\target"));

        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryMergeEvidence.Create(tree, [pair]));
        StringAssert.Contains(rejected.Message, "repeat a directory object");
    }

    /// <summary>The stored mapping is the one validated enumeration and remains immutable through public reads.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void CreateWhenMappingCollectionChangesRetainsTheOwnedRoot()
    {
        TransferDirectorySnapshot root = DirectoryMergeTestContext.Contents(@"C:\source");
        TransferSourceTree tree = TransferSourceTree.Create([root]);
        TransferMergeDirectory pair = TransferMergeDirectory.Create(root, DirectoryMergeTestContext.Contents(@"D:\target"));
        ChangingReceiptCollection<TransferMergeDirectory> supplied = new(pair, null!);

        TransferDirectoryMergeEvidence evidence = TransferDirectoryMergeEvidence.Create(tree, supplied);
        IList storage = Assert.IsInstanceOfType<IList>(
            Assert.IsInstanceOfType<ICollection>(evidence.Directories).SyncRoot);

        _ = Assert.ThrowsExactly<NotSupportedException>(storage.Clear);
        Assert.AreSame(pair, evidence.Root);
        Assert.AreSame(pair, evidence.Find(root.Entry.Path));
    }

    /// <summary>Missing or empty evidence cannot be interpreted as merge capability.</summary>
    [TestMethod]
    public void CreateWhenEvidenceFactsAreMissingRejectsThem()
    {
        DirectoryMergeEvidenceTestContext fixture = new();
        TransferDirectoryMergeEvidence evidence = TransferDirectoryMergeEvidence.Create(fixture.Source, [fixture.Root, fixture.Child]);

        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryMergeEvidence.Create(null!, []), "source");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryMergeEvidence.Create(fixture.Source, null!), "directories");
        TransferConflictTestContext.AssertNullParameter(() => TransferDirectoryMergeEvidence.Create(fixture.Source, [null!]), "directory");
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryMergeEvidence.Create(fixture.Source, []));
        StringAssert.Contains(rejected.Message, "original root binding");
        TransferConflictTestContext.AssertNullParameter(() => evidence.Find(null!), "source");
    }

    private static IReadOnlyList<TransferMergeDirectory> DefectiveMappings(
        string defect, DirectoryMergeEvidenceTestContext fixture)
    {
        return defect switch
        {
            "missing-child" => [fixture.Root],
            "foreign-source" => [TransferMergeDirectory.Create(
                TransferDirectorySnapshot.Create(fixture.SourceRoot.Entry, fixture.SourceRoot.Children), fixture.TargetRoot), fixture.Child],
            "wrong-root-order" => [fixture.Child, fixture.Root],
            "duplicate-source" => [fixture.Root, fixture.Child, TransferMergeDirectory.Create(fixture.SourceChild,
                DirectoryMergeTestContext.Contents(@"D:\different"))],
            "duplicate-target" => [fixture.Root, TransferMergeDirectory.Create(fixture.SourceChild, fixture.TargetRoot)],
            "duplicate-target-object" => [fixture.Root, ChangedTarget(fixture, "object")],
            "wrong-target-path" => [fixture.Root, TransferMergeDirectory.Create(
                fixture.SourceChild, DirectoryMergeTestContext.Contents(@"D:\unrelated"))],
            "wrong-target-full" => [fixture.Root, ChangedTarget(fixture, "full")],
            "unexpected-kind-pair" => [fixture.Root, fixture.Child, TransferMergeDirectory.Create(fixture.SourceNew,
                TransferDirectorySnapshot.Create(fixture.TargetRoot.Children[2].Entry, []))],
            _ => throw new ArgumentOutOfRangeException(nameof(defect)),
        };
    }

    private static TransferMergeDirectory ChangedTarget(DirectoryMergeEvidenceTestContext fixture, string component)
    {
        VerifiedEntrySnapshot original = fixture.TargetChild.Entry;
        VerifiedEntrySnapshot other = fixture.TargetRoot.Entry;
        VerifiedEntrySnapshot changed = VerifiedEntrySnapshot.Create(original.Path,
            component == "full" ? other.Identity : original.Identity,
            component == "object" ? other.ObjectIdentity : original.ObjectIdentity);
        return TransferMergeDirectory.Create(fixture.SourceChild,
            TransferDirectorySnapshot.Create(changed, fixture.TargetChild.Children));
    }
}
