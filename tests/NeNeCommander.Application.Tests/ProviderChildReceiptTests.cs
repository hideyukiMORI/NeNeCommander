using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves complete ordered per-child receipts preserve independent uncertainty and preparations.</summary>
[TestClass]
public sealed class ProviderChildReceiptTests
{
    /// <summary>Two overwrite descendants retain two separate sets of same-role artifacts through the same parent receipt.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public void CreateWhenTwoChildrenHavePreparationsRetainsBothIndependentOutcomes()
    {
        ProviderChildReceipt first = ProviderChildTestContext.Child(ProviderChildTestContext.Overwrite("a"), ProviderChildTestContext.Artifact("a"));
        ProviderChildReceipt second = ProviderChildTestContext.Child(ProviderChildTestContext.Overwrite("b"), ProviderChildTestContext.Artifact("b"));
        ProviderChildReceipt[] input = [first, second];
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], input);
        input[0] = second;
        _ = Assert.ThrowsExactly<NotSupportedException>(() => ((IList<ProviderChildReceipt>)receipt.Children).Clear());
        IList storage = Assert.IsInstanceOfType<IList>(Assert.IsInstanceOfType<ICollection>(receipt.Children).SyncRoot);
        _ = Assert.ThrowsExactly<NotSupportedException>(storage.Clear);
        Assert.AreSame(first, receipt.Children[0]);
        Assert.AreSame(second, receipt.Children[1]);
        Assert.AreSame(first.Entry, receipt.Children[0].Entry);
        Assert.AreEqual(GatewayTestContext.ParsePath("C:/source/a").CanonicalText, first.Source.CanonicalText);
        Assert.AreEqual(GatewayTestContext.ParsePath("D:/target/b").CanonicalText, second.Target.CanonicalText);
        Assert.HasCount(1, first.Outcome.Receipt.Artifacts);
        Assert.HasCount(1, second.Outcome.Receipt.Artifacts);
        Assert.IsTrue(receipt.HasReportedEffects);
        ProviderStepReceipt copy = receipt with { };
        Assert.AreEqual(receipt, copy);
        Assert.AreEqual(receipt.GetHashCode(), copy.GetHashCode());
    }

    /// <summary>A late failure with only child target uncertainty still makes the operation partially completed.</summary>
    [TestMethod]
    public void RecordProviderWhenOnlyChildHasEffectsPreservesPartialCompletion()
    {
        TransferDirectoryPlanEntry entry = ProviderChildTestContext.Overwrite("a");
        ProviderChildReceipt child = ProviderChildReceipt.Create(entry, ProviderStepOutcome.Create(ProviderStepCompletion.Failed(FileOperationFailureKind.Copy),
            ProviderStepReceipt.Create([], ProviderChildTestContext.Target(entry), [])));
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], [child]);
        FileOperationEffectJournal journal = new();
        journal.RecordProvider(GatewayTestContext.ParsePath("C:/source"), receipt);
        FileOperationOutcome outcome = FileOperationOutcome.Failed(journal.Snapshot([]), FileOperationFailureKind.Copy);
        Assert.AreSame(FileOperationCompletionKind.PartiallyCompleted, outcome.Completion);
        Assert.AreSame(receipt, outcome.ProviderSteps[0].Receipt);
        Assert.IsEmpty(outcome.Effects);
        Assert.AreSame(child, outcome.ProviderSteps[0].Receipt.Children[0]);
    }

    /// <summary>Explicit skips retain a typed non-effect and never count as transferred provider work.</summary>
    [TestMethod]
    public void CreateWhenChildWasSkippedRetainsNonEffectWithoutCopyClaim()
    {
        DirectoryMergePlanTestContext fixture = new();
        ProviderChildReceipt child = ProviderChildReceipt.Create(fixture.Nodes[4], ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], [child]);
        Assert.IsFalse(receipt.HasReportedEffects);
        Assert.AreSame(fixture.Nodes[4], child.Entry);
        Assert.IsEmpty(child.Outcome.Receipt.Effects);
    }

    /// <summary>The supplied child enumeration is captured exactly once before validation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public void CreateWhenChildCollectionChangesRetainsTheOneValidatedSnapshot()
    {
        TransferDirectoryPlanEntry entry = ProviderChildTestContext.Overwrite("a");
        ProviderChildReceipt child = ProviderChildReceipt.Create(entry, ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        ChangingReceiptCollection<ProviderChildReceipt> supplied = new(child, null!);
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], supplied);
        Assert.HasCount(1, receipt.Children);
        Assert.AreSame(child, receipt.Children[0]);
    }

    /// <summary>Uncertain new creation cannot be attached to a merged, retained or overwritten existing entry.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(4)]
    [DataRow(5)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenCreationUncertaintyTargetsExistingEntryRejectsIt(int selection)
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryPlanEntry entry = selection == 5 ? ProviderChildTestContext.Overwrite("a") : fixture.Nodes[selection];
        ProviderStepOutcome outcome = ProviderStepOutcome.Create(ProviderStepCompletion.Failed(FileOperationFailureKind.Copy),
            ProviderStepReceipt.Create([ProviderStepEffectKind.CopyTargetCreationUncertain], null, []));
        _ = Assert.Throws<ArgumentException>(() => ProviderChildReceipt.Create(entry, outcome));
    }

    /// <summary>Current post-write full metadata may differ while the child still names its original exact target object.</summary>
    [TestMethod]
    public void CreateWhenTargetMetadataChangedRetainsExactObjectWithNewContentKnowledge()
    {
        TransferDirectoryPlanEntry entry = ProviderChildTestContext.Overwrite("a");
        VerifiedEntrySnapshot original = entry.Choice!.Target.OverwriteEvidence!.Target.Observation.Entry;
        VerifiedEntrySnapshot current = VerifiedEntrySnapshot.Create(original.Path, Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("after")).Identity, original.ObjectIdentity);
        ProviderTargetObservation target = ProviderTargetObservation.DesiredVerified(
            ObservedTransferEntry.Create(current, TransferPathObservation.LastKnownPath), ReceiptObservationTestContext.Content(3));
        ProviderChildReceipt child = ProviderChildReceipt.Create(entry,
            ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Create([], target, [])));
        Assert.AreSame(target, child.Outcome.Receipt.Target);
    }
}
