using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves flat child ownership cannot hide duplicate mappings, substitute targets or erase failed outcomes.</summary>
[TestClass]
public sealed class ProviderChildReceiptRefusalTests
{
    /// <summary>Duplicate returned mappings remain available for rejection after journal retention.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenChildIsRepeatedPreservesBothForExecutionRejection()
    {
        ProviderChildReceipt child = ProviderChildTestContext.Child(ProviderChildTestContext.Overwrite("a"), ProviderChildTestContext.Artifact("a"));
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], [child, child]);
        Assert.HasCount(2, receipt.Children);
        Assert.AreSame(child, receipt.Children[0]);
        Assert.AreSame(child, receipt.Children[1]);
    }

    /// <summary>Aliasing preparation facts are retained while the separate execution validator refuses their ownership.</summary>
    [TestMethod]
    [DataRow("path")]
    [DataRow("object")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public void CreateWhenPreparationsAliasAcrossChildrenPreservesFactsAndRejectsAuthority(string defect)
    {
        TransferArtifactReceipt firstArtifact = ProviderChildTestContext.Artifact("a");
        IdentifiedTransferArtifact original = Assert.IsInstanceOfType<IdentifiedTransferArtifact>(firstArtifact);
        TransferArtifactReceipt secondArtifact = defect == "path" ? firstArtifact : TransferArtifactReceipt.Identified(TransferArtifactRole.OriginalBackup,
            TransferArtifactEntry.Create(ReceiptObservationTestContext.ArtifactEntry("D:/target/b.backup", TransferPathObservation.LastKnownPath).Path,
                original.Artifact.ObjectIdentity, ArtifactFullIdentityObservation.NotObserved, TransferPathObservation.LastKnownPath),
            ArtifactContentObservation.Unknown, ArtifactLinkObservation.Retained);
        ProviderChildReceipt first = ProviderChildTestContext.Child(ProviderChildTestContext.Overwrite("a"), firstArtifact);
        ProviderChildReceipt second = ProviderChildTestContext.Child(ProviderChildTestContext.Overwrite("b"), secondArtifact);
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], [first, second]);
        Assert.HasCount(2, receipt.Children);
        Assert.AreSame(firstArtifact, receipt.Children[0].Outcome.Receipt.Artifacts[0]);
        Assert.AreSame(secondArtifact, receipt.Children[1].Outcome.Receipt.Artifacts[0]);
        Assert.IsFalse(ProviderTransferArtifactValidation.Matches(ProviderDirectoryReceiptTestContext.Reservations(new VerifiedDirectoryTestContext().Plan), receipt));
    }

    /// <summary>A child cannot switch its reported target to a different object's exact consent.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenTargetBelongsToAnotherChildRejectsIt()
    {
        TransferDirectoryPlanEntry first = ProviderChildTestContext.Overwrite("a");
        TransferDirectoryPlanEntry second = ProviderChildTestContext.Overwrite("b");
        ProviderStepOutcome outcome = ProviderStepOutcome.Create(ProviderStepCompletion.Failed(FileOperationFailureKind.Copy),
            ProviderStepReceipt.Create([], ProviderChildTestContext.Target(second), []));
        _ = Assert.ThrowsExactly<ArgumentException>(() => ProviderChildReceipt.Create(first, outcome));
    }

    /// <summary>A parent may fail after child work, but success cannot erase a failed or cancelled child.</summary>
    [TestMethod]
    [DataRow("failed")]
    [DataRow("cancelled")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public void CreateWhenChildDidNotCompleteRefusesSuccessfulParent(string completion)
    {
        TransferDirectoryPlanEntry entry = ProviderChildTestContext.Overwrite("a");
        ProviderStepCompletion state = completion == "failed" ? ProviderStepCompletion.Failed(FileOperationFailureKind.Copy) : ProviderStepCompletion.Cancelled;
        ProviderChildReceipt child = ProviderChildReceipt.Create(entry, ProviderStepOutcome.Create(state, ProviderStepReceipt.Empty));
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], [child]);
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, receipt));
        StringAssert.Contains(rejected.Message, "failed or cancelled descendant");
        Assert.AreSame(receipt, ProviderStepOutcome.Create(state, receipt).Receipt);
    }

    /// <summary>Skipped and already-existing merge directories cannot be labeled as newly created copy targets.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(4)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public void CreateWhenNonCopyActionClaimsTargetCreationRefusesIt(int node)
    {
        DirectoryMergePlanTestContext fixture = new();
        ProviderStepOutcome outcome = ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded,
            ProviderStepReceipt.Create([ProviderStepEffectKind.CopyTargetCreated], null, []));
        _ = Assert.ThrowsExactly<ArgumentException>(() => ProviderChildReceipt.Create(fixture.Nodes[node], outcome));
    }

    /// <summary>Nested receipt inventories are refused so descendants cannot be counted by multiple traversal routes.</summary>
    [TestMethod]
    public void CreateWhenChildContainsAnotherChildRefusesNestedTransport()
    {
        TransferDirectoryPlanEntry entry = ProviderChildTestContext.Overwrite("a");
        ProviderChildReceipt inner = ProviderChildReceipt.Create(entry, ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        ProviderStepOutcome outer = ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Create([], null, [], [inner]));
        _ = Assert.ThrowsExactly<ArgumentException>(() => ProviderChildReceipt.Create(entry, outer));
    }

    /// <summary>Parent file overwrite facts and a directory-child inventory cannot be mixed into one ambiguous receipt.</summary>
    [TestMethod]
    public void CreateWhenParentHasOverwriteTargetAndChildrenRefusesIt()
    {
        TransferDirectoryPlanEntry entry = ProviderChildTestContext.Overwrite("a");
        ProviderChildReceipt child = ProviderChildReceipt.Create(entry, ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        ArgumentException rejected = Assert.ThrowsExactly<ArgumentException>(() => ProviderStepReceipt.Create([], ProviderChildTestContext.Target(entry), [], [child]));
        StringAssert.Contains(rejected.Message, "cannot also own directory child receipts");
    }

    /// <summary>Missing child inputs cannot be used to erase part of a returned inventory.</summary>
    [TestMethod]
    public void CreateWhenRequiredChildFactsAreAbsentRejectsThem()
    {
        TransferDirectoryPlanEntry entry = ProviderChildTestContext.Overwrite("a");
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => ProviderChildReceipt.Create(null!, ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty)));
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => ProviderChildReceipt.Create(entry, null!));
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => ProviderStepReceipt.Create([], null, [], [null!]));
    }
}
