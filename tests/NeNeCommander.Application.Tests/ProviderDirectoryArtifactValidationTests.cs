using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves live artifact reservations include undispatched and retained facts while historical receipts remain lossless.</summary>
[TestClass]
public sealed class ProviderDirectoryArtifactValidationTests
{
    /// <summary>A candidate collision without an observed owned object remains a recorded attempt, never cleanup permission.</summary>
    [TestMethod]
    public void CreateWhenUnidentifiedCandidateNamesAnotherChildPreservesBothFacts()
    {
        TransferDirectoryPlan plan = ProviderDirectoryReceiptTestContext.Overwrites();
        ProviderChildReceipt first = ProviderDirectoryReceiptTestContext.Success(plan.Entries[1]);
        TransferArtifactReceipt attempted = TransferArtifactReceipt.Unidentified(TransferArtifactRole.PreparedContent, first.Target);
        ProviderChildReceipt second = ProviderChildTestContext.Child(plan.Entries[2], attempted);
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], [first, second]);
        Assert.AreSame(attempted, receipt.Children[1].Outcome.Receipt.Artifacts[0]);
        Assert.IsTrue(ProviderTransferArtifactValidation.Matches(ProviderDirectoryReceiptTestContext.Reservations(plan), receipt));
        Assert.IsTrue(receipt.HasReportedEffects);
    }

    /// <summary>A later preparation may reuse a removed link's old name or stable object component without erasing history.</summary>
    [TestMethod]
    [DataRow("path")]
    [DataRow("object")]
    public void CreateWhenRemovedArtifactIdentityIsReusedPreservesBothIndependentObservations(string reuse)
    {
        TransferDirectoryPlan plan = ProviderDirectoryReceiptTestContext.Overwrites();
        IdentifiedTransferArtifact first = Assert.IsInstanceOfType<IdentifiedTransferArtifact>(ProviderChildTestContext.Artifact("a"));
        TransferArtifactReceipt removed = TransferArtifactReceipt.Identified(first.Role, first.Artifact, first.Content, ArtifactLinkObservation.Removed);
        TransferArtifactEntry secondEntry = reuse == "path" ? first.Artifact : TransferArtifactEntry.Create(
            ReceiptObservationTestContext.ArtifactEntry("D:/target/b.backup", TransferPathObservation.LastKnownPath).Path,
            first.Artifact.ObjectIdentity, ArtifactFullIdentityObservation.NotObserved, TransferPathObservation.LastKnownPath);
        TransferArtifactReceipt retained = TransferArtifactReceipt.Identified(first.Role, secondEntry, first.Content, ArtifactLinkObservation.Retained);
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [],
            [ProviderChildTestContext.Child(plan.Entries[1], removed), ProviderChildTestContext.Child(plan.Entries[2], retained)]);
        Assert.IsTrue(ProviderTransferArtifactValidation.Matches(ProviderDirectoryReceiptTestContext.Reservations(plan), receipt));
        Assert.AreSame(removed, receipt.Children[0].Outcome.Receipt.Artifacts[0]);
        Assert.AreSame(retained, receipt.Children[1].Outcome.Receipt.Artifacts[0]);
    }

    /// <summary>Even a partial result cannot claim artifacts at undispatched, skipped or destination-only entries.</summary>
    [TestMethod]
    [DataRow("source", "path")]
    [DataRow("source", "object")]
    [DataRow("skipped", "path")]
    [DataRow("skipped", "object")]
    [DataRow("preserved", "path")]
    [DataRow("preserved", "object")]
    [DataRow("reserved", "path")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void HasIndependentLiveArtifactsWhenArtifactAliasesCompletePlanRefusesIt(string member, string alias)
    {
        VerifiedDirectoryTestContext fixture = new();
        VerifiedEntrySnapshot reserved = member switch
        {
            "source" => fixture.Original.Nodes[3].Source.Entry,
            "skipped" => fixture.Original.Nodes[4].Source.Entry,
            "preserved" => fixture.Coverage(0).PreservedTargets[0].Entry,
            _ => DirectoryMergeTestContext.File(fixture.Original.Nodes[2].Target.CanonicalText).Entry,
        };
        TransferArtifactEntry own = ReceiptObservationTestContext.ArtifactEntry("D:/target/independent.backup", TransferPathObservation.LastKnownPath);
        TransferArtifactEntry aliased = TransferArtifactEntry.Create(
            alias == "path" ? Assert.IsInstanceOfType<NeNeCommander.Domain.Paths.WindowsLocalPath>(reserved.Path) : own.Path,
            alias == "object" ? reserved.ObjectIdentity : own.ObjectIdentity, ArtifactFullIdentityObservation.NotObserved, TransferPathObservation.LastKnownPath);
        TransferArtifactReceipt artifact = TransferArtifactReceipt.Identified(TransferArtifactRole.OriginalBackup,
            aliased, ArtifactContentObservation.Unknown, ArtifactLinkObservation.Uncertain);
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], [ProviderChildTestContext.Child(ProviderChildTestContext.Overwrite("external"), artifact)]);
        Assert.IsFalse(ProviderTransferArtifactValidation.Matches(ProviderDirectoryReceiptTestContext.Reservations(fixture.Plan), receipt));
        Assert.AreSame(artifact, receipt.Children[0].Outcome.Receipt.Artifacts[0]);
    }
}
