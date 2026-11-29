using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Rejects inconsistent provider success while retaining exact created and removed observations.</summary>
[TestClass]
public sealed class ProviderDirectoryReceiptBoundaryTests
{
    /// <summary>A directory provider cannot report file-target state as successful root copying or removal.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public void MatchesWhenDirectoryRootClaimsFileTargetRejectsIt()
    {
        VerifiedDirectoryTestContext fixture = new();
        ProviderTargetObservation target = ProviderTargetObservation.Untouched(
            ReceiptObservationTestContext.Entry("D:/target", TransferPathObservation.CurrentPathVerified));
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], target, []);
        Assert.IsFalse(ProviderDirectoryCopyValidation.Matches(fixture.Source, receipt));
        Assert.IsFalse(ProviderDirectoryRemovalValidation.Matches(fixture.Source, receipt));
        Assert.AreSame(target, receipt.Target);
    }

    /// <summary>Exclusive creation requires the exact one creation observation, not missing or unrelated effects.</summary>
    [TestMethod]
    [DataRow("missing")]
    [DataRow("wrong")]
    [DataRow("duplicate")]
    public void MatchesWhenNewRootCreationIsNotConfirmedRejectsIt(string defect)
    {
        TransferDirectorySnapshot original = DirectoryMergeTestContext.Contents("C:/source");
        TransferSourceTree tree = TransferSourceTree.Create([original]);
        TransferDirectoryPlanEntry node = TransferDirectoryPlanEntry.Copy(tree.Find(original.Entry.Path)!,
            GatewayTestContext.ParsePath("D:/target"), null);
        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(tree, TransferResolution.None, [node]);
        IReadOnlyList<ProviderStepEffectKind> effects = defect switch
        {
            "missing" => [],
            "wrong" => [ProviderStepEffectKind.SourceEntryRemoved],
            _ => [ProviderStepEffectKind.CopyTargetCreated, ProviderStepEffectKind.CopyTargetCreated],
        };
        ProviderStepReceipt receipt = ProviderStepReceipt.Create(effects, null, [], [ProviderDirectoryReceiptTestContext.Success(node)]);
        Assert.IsFalse(ProviderDirectoryCopyValidation.Matches(ProviderDirectoryReceiptTestContext.Source(plan), receipt));
        Assert.IsTrue(ProviderDirectoryCopyValidation.Matches(ProviderDirectoryReceiptTestContext.Source(plan),
            ProviderDirectoryReceiptTestContext.Success(plan)));
    }

    /// <summary>Retained roots require exactly the partial-removal fact while ordinary sources cannot acquire child authority.</summary>
    [TestMethod]
    public void MatchesWhenRemovalRootEffectsContradictChildrenRejectsThem()
    {
        VerifiedDirectoryTestContext fixture = new();
        ProviderStepReceipt removed = ProviderDirectoryReceiptTestContext.Removed(fixture.Plan);
        ProviderStepReceipt wrong = ProviderStepReceipt.Create([ProviderStepEffectKind.SourceEntryRemoved], null, [], removed.Children);
        Assert.IsFalse(ProviderDirectoryRemovalValidation.Matches(fixture.Source, wrong));
        Assert.IsFalse(ProviderDirectoryRemovalValidation.Matches(fixture.Original.RootConflict.Source, removed));
        Assert.IsTrue(ProviderDirectoryRemovalValidation.Matches(fixture.Original.RootConflict.Source, ProviderStepReceipt.Empty));
        Assert.IsFalse(ProviderDirectoryCopyValidation.Matches(fixture.Source, wrong));
        ProviderStepReceipt duplicate = ProviderStepReceipt.Create(
            [ProviderStepEffectKind.SourcePartiallyDeleted, ProviderStepEffectKind.SourcePartiallyDeleted], null, [], removed.Children);
        Assert.IsFalse(ProviderDirectoryRemovalValidation.Matches(fixture.Source, duplicate));
    }

    /// <summary>An observed preparation without an admitted target cannot become a valid receipt.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public void CreateWhenIdentifiedArtifactHasNoTargetRejectsIt()
    {
        IdentifiedTransferArtifact artifact = ReceiptObservationTestContext.Artifact(
            TransferArtifactRole.OriginalBackup, ArtifactLinkObservation.Removed);
        _ = Assert.ThrowsExactly<ArgumentException>(() => ProviderStepReceipt.Create([], null, [artifact]));
    }
}
