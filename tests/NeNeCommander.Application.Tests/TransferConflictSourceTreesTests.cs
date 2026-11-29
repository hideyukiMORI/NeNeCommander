using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves complete selected source trees survive a different root's conflict without acquiring replacement authority.</summary>
[TestClass]
public sealed class TransferConflictSourceTreesTests
{
    /// <summary>A nonconflicting directory is frozen before the first modal answer and retains the exact owned tree on resumption.</summary>
    [TestMethod]
    public async Task ResumeAsyncWhenUnconflictedRootWasObservedRetainsItsOriginalTree()
    {
        FileSystemPath destination = GatewayTestContext.ParsePath(@"D:\destination");
        TransferConflict conflict = TransferConflictTestContext.Conflict(GatewayTestContext.ParsePath(@"C:\first.txt"), destination, "first (2).txt");
        TransferSourceTree tree = Tree(@"C:\unconflicted");
        FileEntrySnapshot directory = Snapshot(tree);
        ScriptedFileOperationPort port = ScriptedFileOperationPort.Create(null, null);
        List<IReadOnlyList<FileEntrySnapshot>> attempts = [];
        port.EnqueueInspection(FileInspectionOutcome.Succeeded(conflict.Source));
        port.EnqueueInspection(FileInspectionOutcome.Succeeded(directory));
        port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([conflict], [tree]));
        port.EnqueuePreflight(TransferPreflightOutcome.Rejected(FileOperationFailureKind.Inspection));
        port.ObservePreflightSources(attempts.Add);
        using FileOperationGateway gateway = new(port);
        FileOperationOutcome paused = await gateway.ExecuteAsync(TransferConflictTestContext.CreateCopy([conflict.Source.Path, directory.Path], destination),
            RecordingFileOperationProgress.Create(), CancellationToken.None);
        FileOperationOutcome stopped = await gateway.ResumeAsync(Assert.IsInstanceOfType<TransferContinuation>(paused.Continuation),
            TransferConflictResponse.Create(TransferConflictDecision.Skip, TransferConflictScope.Current), RecordingFileOperationProgress.Create(), CancellationToken.None);
        Assert.HasCount(2, attempts);
        TransferDirectoryWork.ObservedDirectory original = Assert.IsInstanceOfType<TransferDirectoryWork.ObservedDirectory>(attempts[1][1].DirectoryWork);
        Assert.AreSame(tree, original.Source);
        Assert.IsEmpty(original.Resolution.Choices);
        Assert.IsNull(attempts[1][1].ConflictChoice);
        Assert.AreSame(FileOperationFailureKind.Inspection, stopped.Failure);
        Assert.IsEmpty(stopped.Effects);
        Assert.IsEmpty(stopped.ProviderSteps);
    }

    /// <summary>The source-tree list is copied once and exposes no mutable storage, including its synchronization root.</summary>
    [TestMethod]
    public void ConflictedWhenSourceTreeListChangesRetainsOwnedSnapshot()
    {
        TransferConflict conflict = DirectoryMergeConflictTestContext.Conflict("root");
        TransferSourceTree tree = conflict.Target.MergeEvidence!.Source;
        List<TransferSourceTree> supplied = [tree];
        ConflictSet result = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([conflict], supplied));
        supplied.Clear();
        Assert.HasCount(1, result.SourceTrees);
        Assert.AreSame(tree, result.SourceTrees[0]);
        IList storage = Assert.IsInstanceOfType<IList>(Assert.IsInstanceOfType<ICollection>(result.SourceTrees).SyncRoot);
        _ = Assert.ThrowsExactly<NotSupportedException>(storage.Clear);
    }

    /// <summary>Missing, duplicate, null or substituted source trees cannot contradict a qualified merge conflict.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void ConflictedWhenSourceTreeOwnershipIsContradictoryRejectsIt()
    {
        TransferConflict conflict = DirectoryMergeConflictTestContext.Conflict("root");
        TransferSourceTree tree = conflict.Target.MergeEvidence!.Source;
        ArgumentException missing = Assert.ThrowsExactly<ArgumentException>(() => TransferPreflightOutcome.Conflicted([conflict], []));
        StringAssert.Contains(missing.Message, "same original tree");
        ArgumentException duplicated = Assert.ThrowsExactly<ArgumentException>(() => TransferPreflightOutcome.Conflicted([conflict], [tree, tree]));
        StringAssert.Contains(duplicated.Message, "two original trees for one root");
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferPreflightOutcome.Conflicted([conflict], [TransferSourceTree.Create(tree.Directories)]));
        TransferConflictTestContext.AssertNullParameter(() => TransferPreflightOutcome.Conflicted([conflict], [null!]), "source");
    }

    /// <summary>Unrequested roots and substituted full identities cannot be frozen through a different root's conflict.</summary>
    [TestMethod]
    [DataRow("foreign-root")]
    [DataRow("changed-identity")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void IsValidConflictSetWhenTreeDoesNotBelongToSelectedRootRejectsIt(string defect)
    {
        TransferConflict conflict = DirectoryMergeConflictTestContext.Conflict("root");
        TransferSourceTree tree = Tree(@"C:\unconflicted");
        FileEntrySnapshot source = defect == "foreign-root" ? Snapshot(Tree(@"C:\different"))
            : FileEntrySnapshot.Create(tree.Root.Entry.Path, Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("changed")).Identity, DeletionCapability.NotRequested);
        ConflictSet set = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([conflict], [conflict.Target.MergeEvidence!.Source, tree]));
        Assert.IsFalse(TransferPreflightValidation.IsValidConflictSet(set, [conflict.Source, source], GatewayTestContext.ParsePath(@"D:\destination"), TransferResolution.None));
    }

    /// <summary>Once a question has been answered, an unobserved root cannot silently acquire a fresh complete source tree.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void IsValidConflictSetWhenTreeAppearsOnlyAfterAnswerRejectsIt()
    {
        TransferConflict conflict = DirectoryMergeConflictTestContext.Conflict("root");
        TransferSourceTree tree = Tree(@"C:\unconflicted");
        ConflictSet set = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([conflict], [conflict.Target.MergeEvidence!.Source, tree]));
        TransferResolution prior = DirectoryMergePlanTestContext.Add(TransferResolution.None, conflict, TransferConflictDecision.KeepBoth);
        FileEntrySnapshot original = conflict.Source.WithDirectoryWork(TransferDirectoryWork.Observe(conflict.Target.MergeEvidence.Source, TransferResolution.None));
        Assert.IsFalse(TransferPreflightValidation.IsValidConflictSet(set, [original, Snapshot(tree)], GatewayTestContext.ParsePath(@"D:\destination"), prior));
    }

    /// <summary>A reconstructed equal-valued tree cannot replace the exact original object already owned by the continuation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void IsValidConflictSetWhenPreviouslyObservedTreeIsReplacedRejectsIt()
    {
        TransferConflict conflict = DirectoryMergeConflictTestContext.Conflict("root");
        TransferSourceTree tree = Tree(@"C:\unconflicted");
        FileEntrySnapshot source = Snapshot(tree).WithDirectoryWork(TransferDirectoryWork.Observe(tree, TransferResolution.None));
        ConflictSet set = Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([conflict],
            [conflict.Target.MergeEvidence!.Source, TransferSourceTree.Create(tree.Directories)]));
        Assert.IsFalse(TransferPreflightValidation.IsValidConflictSet(set, [conflict.Source, source], GatewayTestContext.ParsePath(@"D:\destination"), TransferResolution.None));
    }

    private static TransferSourceTree Tree(string path)
    {
        return TransferSourceTree.Create([DirectoryMergeTestContext.Contents(path)]);
    }

    private static FileEntrySnapshot Snapshot(TransferSourceTree tree)
    {
        return FileEntrySnapshot.Create(tree.Root.Entry.Path, tree.Root.Entry.Identity, DeletionCapability.NotRequested);
    }
}
