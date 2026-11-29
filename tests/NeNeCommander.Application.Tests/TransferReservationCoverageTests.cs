using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves original descendants retain independent object and full-identity reservations in every admitted transport.</summary>
[TestClass]
public sealed class TransferReservationCoverageTests
{
    /// <summary>Skipped observed roots and bare planned roots both reserve every original child independently of its path.</summary>
    [TestMethod]
    [DataRow("observed", 1, "object")]
    [DataRow("observed", 1, "full")]
    [DataRow("observed", 3, "object")]
    [DataRow("observed", 3, "full")]
    [DataRow("planned", 1, "object")]
    [DataRow("planned", 1, "full")]
    [DataRow("planned", 3, "object")]
    [DataRow("planned", 3, "full")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void ContainsArtifactWhenOriginalDescendantIsAliasedRefusesItsClaim(string transport, int index, string component)
    {
        VerifiedDirectoryTestContext fixture = new();
        TransferPlanEntry outer = transport == "observed"
            ? TransferPlanEntry.Skip(fixture.Source, fixture.Plan.Root.Target)
            : TransferPlanEntry.Transfer(fixture.Original.RootConflict.Source, fixture.Plan.Root.Target, fixture.Plan);
        TransferArtifactReservations reservations = TransferArtifactReservations.Create([outer]);
        VerifiedEntrySnapshot original = fixture.Original.Nodes[index].Source.Entry;
        TransferArtifactEntry independent = ReceiptObservationTestContext.ArtifactEntry("D:/independent", TransferPathObservation.LastKnownPath);
        TransferArtifactEntry claim = TransferArtifactEntry.Create(independent.Path,
            component == "object" ? original.ObjectIdentity : independent.ObjectIdentity,
            component == "full" ? ArtifactFullIdentityObservation.Observed(original.Identity) : ArtifactFullIdentityObservation.NotObserved,
            TransferPathObservation.LastKnownPath);

        Assert.IsTrue(reservations.ContainsArtifact(claim));
        Assert.IsFalse(reservations.ContainsArtifact(independent));
    }

    /// <summary>Consent preserves even undispatched alternates and target-only members outside executed new targets.</summary>
    [TestMethod]
    public void ContainsPathWhenOnlyRootMergeChoiceNamesAlternateKeepsItReserved()
    {
        VerifiedDirectoryTestContext fixture = new();
        TransferArtifactReservations reservations = ProviderDirectoryReceiptTestContext.Reservations(fixture.Plan);

        Assert.IsTrue(reservations.ContainsPath(fixture.Original.RootConflict.KeepBothCandidate));
        Assert.IsTrue(reservations.ContainsPath(fixture.Original.NewConflict.ExistingTarget));
        Assert.IsTrue(reservations.ContainsPath(fixture.Original.NestedConflict.KeepBothCandidate));
        Assert.IsTrue(reservations.ContainsPath(GatewayTestContext.ParsePath("D:/destination/source/keep.txt")));
    }
}
