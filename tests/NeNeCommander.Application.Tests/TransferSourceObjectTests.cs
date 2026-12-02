using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves stable source observations cannot be erased or substituted between disclosure and execution.</summary>
[TestClass]
public sealed class TransferSourceObjectTests
{
    /// <summary>Provider plans preserve the exact optional stable identity originally supplied by inspection.</summary>
    [TestMethod]
    [DataRow("original")]
    [DataRow("absent")]
    [DataRow("substituted")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void IsValidPlanWhenSourceObjectChangesRejectsTheSubstitution(string observation)
    {
        VerifiedEntrySnapshot entry = ReceiptObservationTestContext.Entry("C:/source.txt", TransferPathObservation.CurrentPathVerified).Entry;
        FileEntrySnapshot expected = FileEntrySnapshot.Create(entry.Path, entry.Identity, DeletionCapability.NotRequested, entry.ObjectIdentity);
        FileObjectIdentity? actualObject = observation switch
        {
            "original" => entry.ObjectIdentity,
            "absent" => null,
            _ => FileObjectIdentity.Create("foreign"),
        };
        FileEntrySnapshot actual = FileEntrySnapshot.Create(entry.Path, entry.Identity, DeletionCapability.NotRequested, actualObject);
        FileSystemPath destination = GatewayTestContext.ParsePath("D:/destination");
        TransferPlanEntry plan = TransferPlanEntry.Transfer(actual, GatewayTestContext.ParsePath("D:/destination/source.txt"));
        Assert.AreEqual(observation == "original", TransferPreflightValidation.IsValidPlan([plan], [expected], destination));
    }

    /// <summary>All execution annotations retain the original full and stable identity pair.</summary>
    [TestMethod]
    public void WithDirectoryWorkWhenOriginalObjectMatchesRetainsItAcrossAnnotations()
    {
        TransferDirectoryPlan plan = ProviderDirectoryReceiptTestContext.Overwrites();
        VerifiedEntrySnapshot entry = plan.Source.Root.Entry;
        FileEntrySnapshot source = FileEntrySnapshot.Create(entry.Path, entry.Identity, DeletionCapability.NotRequested, entry.ObjectIdentity);
        FileEntrySnapshot copied = source.WithTransferTarget(plan.Root.Target).WithConflictChoice(plan.RootChoice)
            .WithDirectoryWork(TransferDirectoryWork.Resolve(plan)).WithTransferReservations(ProviderDirectoryReceiptTestContext.Reservations(plan));
        Assert.AreSame(entry.ObjectIdentity, copied.ObjectIdentity);
        Assert.AreSame(entry.Identity, copied.Identity);
    }

    /// <summary>A directory tree cannot contradict the stable object frozen by the original source inspection.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void WithDirectoryWorkWhenOriginalObjectDiffersRefusesTheTree()
    {
        TransferDirectoryPlan plan = ProviderDirectoryReceiptTestContext.Overwrites();
        VerifiedEntrySnapshot entry = plan.Source.Root.Entry;
        FileEntrySnapshot foreign = FileEntrySnapshot.Create(entry.Path, entry.Identity, DeletionCapability.NotRequested, FileObjectIdentity.Create("foreign"));
        _ = Assert.ThrowsExactly<ArgumentException>(() => foreign.WithDirectoryWork(TransferDirectoryWork.Resolve(plan)));
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferPlanEntry.Transfer(foreign, plan.Root.Target, plan));
    }

    /// <summary>Exact overwrite evidence must match the optional source object already frozen by inspection.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenOverwriteEvidenceReplacesSourceObjectRefusesDisclosure()
    {
        TransferOverwriteGatewayFixture fixture = new();
        FileEntrySnapshot original = fixture.Conflict.Source;
        FileEntrySnapshot foreign = FileEntrySnapshot.Create(original.Path, original.Identity, original.DeletionCapability, FileObjectIdentity.Create("foreign"));
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferConflict.Create(foreign, fixture.Conflict.Target, fixture.Conflict.KeepBothCandidate));
    }
}
