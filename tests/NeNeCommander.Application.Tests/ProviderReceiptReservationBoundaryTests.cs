using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Separates receipt observations from preflight reservations when admitting reported preparations.</summary>
[TestClass]
public sealed class ProviderReceiptReservationBoundaryTests
{
    /// <summary>A preparation cannot claim another returned child or a root target even without a batch reservation.</summary>
    [TestMethod]
    [DataRow("source", "path")]
    [DataRow("source", "object")]
    [DataRow("target", "path")]
    [DataRow("target", "object")]
    [DataRow("new-target", "path")]
    [DataRow("root-target", "path")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void MatchesWhenArtifactAliasesReceiptObservationRejectsItsClaim(string member, string component)
    {
        TransferDirectoryPlanEntry first = member == "new-target"
            ? TransferDirectoryPlanEntry.Copy(DirectoryMergeTestContext.File("C:/source/new"), GatewayTestContext.ParsePath("D:/target/new"), null)
            : ProviderChildTestContext.Overwrite("a");
        VerifiedEntrySnapshot observed = member == "source" ? first.Source.Entry
            : member == "new-target" ? DirectoryMergeTestContext.File(first.Target.CanonicalText).Entry
                : first.Choice!.Target.OverwriteEvidence!.Target.Observation.Entry;
        TransferArtifactEntry independent = ReceiptObservationTestContext.ArtifactEntry("D:/target/independent.backup", TransferPathObservation.LastKnownPath);
        TransferArtifactEntry claimed = TransferArtifactEntry.Create(
            component == "path" ? Assert.IsInstanceOfType<WindowsLocalPath>(observed.Path) : independent.Path,
            component == "object" ? observed.ObjectIdentity : independent.ObjectIdentity,
            ArtifactFullIdentityObservation.NotObserved, TransferPathObservation.LastKnownPath);
        TransferArtifactReceipt artifact = TransferArtifactReceipt.Identified(TransferArtifactRole.OriginalBackup,
            claimed, ArtifactContentObservation.Unknown, ArtifactLinkObservation.Retained);
        ProviderStepReceipt receipt = member == "root-target"
            ? ProviderStepReceipt.Create([], ProviderChildTestContext.Target(first), [artifact])
            : ProviderStepReceipt.Create([], null, [],
                [ProviderDirectoryReceiptTestContext.Success(first), ProviderChildTestContext.Child(ProviderChildTestContext.Overwrite("b"), artifact)]);

        Assert.IsFalse(ProviderTransferArtifactValidation.Matches(TransferArtifactReservations.Empty, receipt));
        Assert.AreSame(artifact, member == "root-target" ? receipt.Artifacts[0] : receipt.Children[1].Outcome.Receipt.Artifacts[0]);
        Assert.IsTrue(receipt.HasReportedEffects);
    }

    /// <summary>Unreserved independent facts remain admissible through the same receipt check.</summary>
    [TestMethod]
    public void MatchesWhenArtifactIsIndependentOfReturnedEntriesAcceptsIt()
    {
        ProviderChildReceipt first = ProviderDirectoryReceiptTestContext.Success(ProviderChildTestContext.Overwrite("a"));
        ProviderChildReceipt second = ProviderChildTestContext.Child(ProviderChildTestContext.Overwrite("b"), ProviderChildTestContext.Artifact("independent"));
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], [first, second]);

        Assert.IsTrue(ProviderTransferArtifactValidation.Matches(TransferArtifactReservations.Empty, receipt));
        Assert.AreSame(first, receipt.Children[0]);
        Assert.AreSame(second, receipt.Children[1]);
    }
}
