using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves immutable complete-batch reservations preserve original, skipped and planned members.</summary>
[TestClass]
public sealed class TransferArtifactReservationsTests
{
    /// <summary>Changing the caller's plan storage cannot erase already admitted future targets.</summary>
    [TestMethod]
    public void CreateWhenCallerReplacesPlanEntryKeepsOriginalReservations()
    {
        TransferOverwriteGatewayFixture fixture = new();
        TransferPlanEntry[] input = [TransferPlanEntry.Transfer(fixture.ResolvedSource, fixture.Conflict.ExistingTarget)];
        TransferArtifactReservations reservations = TransferArtifactReservations.Create(input);
        FileSystemPath foreign = GatewayTestContext.ParsePath("D:/destination/foreign");
        input[0] = TransferPlanEntry.Transfer(fixture.ResolvedSource, foreign);
        Assert.IsTrue(reservations.ContainsPath(fixture.ResolvedSource.Path));
        Assert.IsTrue(reservations.ContainsPath(fixture.Conflict.ExistingTarget));
        Assert.IsTrue(reservations.ContainsPath(fixture.Conflict.KeepBothCandidate));
        Assert.IsFalse(reservations.ContainsPath(foreign));
    }

    /// <summary>Skipping an observed root does not release any original descendant or destination member for preparations.</summary>
    [TestMethod]
    public void CreateWhenObservedRootIsSkippedKeepsItsFullOriginalTree()
    {
        VerifiedDirectoryTestContext fixture = new();
        FileEntrySnapshot source = ProviderDirectoryReceiptTestContext.Source(fixture.Plan);
        TransferArtifactReservations reservations = TransferArtifactReservations.Create([TransferPlanEntry.Skip(source, fixture.Plan.Root.Target)]);
        foreach (TransferDirectorySnapshot directory in fixture.Plan.Source.Directories)
        {
            Assert.IsTrue(reservations.ContainsPath(directory.Entry.Path));
            foreach (TransferDirectoryEntry child in directory.Children)
            {
                Assert.IsTrue(reservations.ContainsPath(child.Entry.Path));
            }
        }
    }

    /// <summary>Paths, stable objects and retained complete identities independently prevent forged preparation ownership.</summary>
    [TestMethod]
    [DataRow("path")]
    [DataRow("object")]
    [DataRow("identity")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void ContainsArtifactWhenAnyOriginalFactAliasesRefusesTheClaim(string alias)
    {
        TransferOverwriteGatewayFixture fixture = new();
        VerifiedEntrySnapshot original = fixture.Conflict.Target.OverwriteEvidence!.Source.Observation.Entry;
        TransferArtifactEntry independent = ReceiptObservationTestContext.ArtifactEntry("D:/destination/independent", TransferPathObservation.LastKnownPath);
        TransferArtifactEntry claim = TransferArtifactEntry.Create(
            alias == "path" ? Assert.IsInstanceOfType<WindowsLocalPath>(original.Path) : independent.Path,
            alias == "object" ? original.ObjectIdentity : independent.ObjectIdentity,
            alias == "identity" ? ArtifactFullIdentityObservation.Observed(original.Identity) : ArtifactFullIdentityObservation.NotObserved,
            TransferPathObservation.LastKnownPath);
        TransferArtifactReservations reservations = TransferArtifactReservations.Create([TransferPlanEntry.Transfer(fixture.ResolvedSource, fixture.Conflict.ExistingTarget)]);
        Assert.IsTrue(reservations.ContainsArtifact(claim));
        Assert.IsFalse(reservations.ContainsArtifact(independent));
    }

    /// <summary>Every derived execution annotation preserves the same immutable complete-batch owner.</summary>
    [TestMethod]
    public void WithTransferReservationsWhenOtherAnnotationsChangeRetainsTheExactOwner()
    {
        TransferDirectoryPlan plan = ProviderDirectoryReceiptTestContext.Overwrites();
        TransferArtifactReservations reservations = ProviderDirectoryReceiptTestContext.Reservations(plan);
        FileEntrySnapshot source = ProviderDirectoryReceiptTestContext.Source(plan).WithTransferReservations(reservations);
        Assert.AreSame(reservations, source.WithTransferTarget(plan.Root.Target).TransferReservations);
        Assert.AreSame(reservations, source.WithConflictChoice(plan.RootChoice).TransferReservations);
        Assert.AreSame(reservations, source.WithDirectoryWork(TransferDirectoryWork.Resolve(plan)).TransferReservations);
    }

    /// <summary>Absent reservations or plan entries cannot masquerade as an admitted empty batch.</summary>
    [TestMethod]
    public void CreateWhenRequiredInputIsAbsentRejectsAtTheBoundary()
    {
        TransferConflictTestContext.AssertNullParameter(() => TransferArtifactReservations.Create(null!), "plan");
        TransferConflictTestContext.AssertNullParameter(() => TransferArtifactReservations.Create([null!]), "entry");
        TransferConflictTestContext.AssertNullParameter(() => TransferArtifactReservations.Empty.ContainsPath(null!), "path");
        TransferConflictTestContext.AssertNullParameter(() => TransferArtifactReservations.Empty.ContainsArtifact(null!), "artifact");
        TransferConflictTestContext.AssertNullParameter(() => new TransferOverwriteGatewayFixture().ResolvedSource.WithTransferReservations(null!), "reservations");
    }
}
