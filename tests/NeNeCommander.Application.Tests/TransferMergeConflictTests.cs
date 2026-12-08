using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves directory decisions retain the exact original tree and cannot imply file overwrite.</summary>
[TestClass]
public sealed class TransferMergeConflictTests
{
    /// <summary>The allowed decisions carry a merge binding with no file-overwrite permission.</summary>
    [TestMethod]
    public void CreateWhenMergeIsQualifiedRetainsItsOriginalBindingAndDistinctDecision()
    {
        TransferConflict conflict = DirectoryMergeConflictTestContext.Conflict("first");
        TransferConflictChoice choice = TransferConflictChoice.Create(conflict, TransferConflictDecision.MergeContents);
        TransferDirectoryMergeEvidence evidence = Assert.IsInstanceOfType<TransferDirectoryMergeEvidence>(choice.Target.MergeEvidence);

        Assert.AreSame(conflict.Target, choice.Target);
        Assert.AreSame(conflict.Source.Path, choice.Source);
        Assert.AreSame(conflict.KeepBothCandidate, choice.KeepBothCandidate);
        Assert.AreSame(evidence.Root.Target.Entry.Path, conflict.ExistingTarget);
        Assert.AreEqual(evidence.Source.Root.Entry.Identity, conflict.Source.Identity);
        Assert.IsNull(choice.Target.OverwriteEvidence);
        CollectionAssert.AreEqual(new[] { TransferConflictDecision.Skip, TransferConflictDecision.KeepBoth,
            TransferConflictDecision.MergeContents, TransferConflictDecision.Cancel }, conflict.AllowedDecisions.ToArray());
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferConflictChoice.Create(conflict, TransferConflictDecision.OverwriteContents));
    }

    /// <summary>No different source identity, source path or target path can reuse the merge observation.</summary>
    [TestMethod]
    [DataRow("sourcePath")]
    [DataRow("sourceIdentity")]
    [DataRow("targetPath")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenBindingChangesRejectsForeignMergeEvidence(string scenario)
    {
        TransferConflict original = DirectoryMergeConflictTestContext.Conflict("first");
        FileSystemPath sourcePath = scenario == "sourcePath" ? GatewayTestContext.ParsePath(@"C:\source\other") : original.Source.Path;
        FileIdentity identity = scenario == "sourceIdentity"
            ? Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("changed")).Identity : original.Source.Identity;
        FileEntrySnapshot source = FileEntrySnapshot.Create(sourcePath, identity, DeletionCapability.NotRequested);
        FileSystemPath targetPath = scenario == "targetPath" ? GatewayTestContext.ParsePath(@"D:\destination\other") : original.ExistingTarget;

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferConflict.Create(source,
            TransferConflictTarget.Create(targetPath, original.Target.Overwrite, original.Target.MergeEvidence), original.KeepBothCandidate));
    }

    /// <summary>Path spelling follows the provider comparer while the full source identity remains exact.</summary>
    [TestMethod]
    public void CreateWhenOnlyLocalPathCaseChangesRetainsQualifiedEvidence()
    {
        TransferConflict original = DirectoryMergeConflictTestContext.Conflict("first");
        FileEntrySnapshot source = FileEntrySnapshot.Create(GatewayTestContext.ParsePath(@"C:\SOURCE\FIRST"),
            original.Source.Identity, DeletionCapability.NotRequested);
        TransferConflictTarget target = TransferConflictTarget.Create(GatewayTestContext.ParsePath(@"D:\DESTINATION\FIRST"),
            original.Target.Overwrite, original.Target.MergeEvidence);

        TransferConflict result = TransferConflict.Create(source, target, original.KeepBothCandidate);

        Assert.AreSame(original.Target.MergeEvidence, result.Target.MergeEvidence);
        Assert.Contains(TransferConflictDecision.MergeContents, result.AllowedDecisions);
    }

    /// <summary>Conflicting file permission cannot coexist with directory merge.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenFileOverwriteAndMergeAreCombinedRejectsTheContradiction()
    {
        TransferConflict merge = DirectoryMergeConflictTestContext.Conflict("first");
        TransferOverwriteGatewayFixture overwrite = new();

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferConflictTarget.Create(
            merge.ExistingTarget, overwrite.Conflict.Target.Overwrite, merge.Target.MergeEvidence));
    }

    /// <summary>Unsupported or unconfirmed objects and reservations do not become observed directories.</summary>
    [TestMethod]
    [DataRow("reserved")]
    [DataRow("unconfirmed")]
    [DataRow("unsupported")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenRefusalContradictsDirectoryEvidenceRejectsIt(string scenario)
    {
        TransferConflict merge = DirectoryMergeConflictTestContext.Conflict("first");
        TransferOverwriteUnavailableReason reason = scenario switch
        {
            "reserved" => TransferOverwriteUnavailableReason.ReservedTarget,
            "unsupported" => TransferOverwriteUnavailableReason.UnsupportedLocation,
            _ => TransferOverwriteUnavailableReason.Unconfirmed,
        };

        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferConflictTarget.Create(
            merge.ExistingTarget, TransferOverwriteCapability.Unavailable(reason), merge.Target.MergeEvidence));
    }

    /// <summary>Missing evidence never adds merge to an existing safe-choice conflict.</summary>
    [TestMethod]
    public void CreateWhenMergeEvidenceIsAbsentRejectsMergeChoice()
    {
        TransferConflict conflict = TransferConflictTestContext.Conflict(GatewayTestContext.ParsePath(@"C:\source\first"),
            GatewayTestContext.ParsePath(@"D:\destination"), "first (2)");

        Assert.IsNull(conflict.Target.MergeEvidence);
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferConflictChoice.Create(conflict, TransferConflictDecision.MergeContents));
    }

    /// <summary>The atomic factory migration still rejects an absent typed target.</summary>
    [TestMethod]
    public void CreateWhenTypedTargetIsAbsentRejectsBeforeReadingItsEvidence()
    {
        TransferConflict conflict = DirectoryMergeConflictTestContext.Conflict("first");

        TransferConflictTestContext.AssertNullParameter(() => TransferConflict.Create(conflict.Source, null!, conflict.KeepBothCandidate), "target");
    }
}
