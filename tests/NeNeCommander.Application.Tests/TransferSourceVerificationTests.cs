using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves original stable source identity remains binding through verification and deletion admission.</summary>
[TestClass]
public sealed class TransferSourceVerificationTests
{
    /// <summary>A verified root cannot replace a stable object already observed by inspection.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public void CreateWhenVerifiedRootReplacesOriginalObjectRejectsReceipt()
    {
        VerifiedEntrySnapshot original = Observation();
        FileEntrySnapshot source = FileEntrySnapshot.Create(original.Path, original.Identity, DeletionCapability.PermanentOnly, original.ObjectIdentity);
        VerifiedEntrySnapshot replaced = VerifiedEntrySnapshot.Create(original.Path, original.Identity, FileObjectIdentity.Create("replacement"));
        _ = Assert.ThrowsExactly<ArgumentException>(() => VerifiedCopyReceipt.Create(source, Root(replaced), VerifiedTreeBoundary.Create([], [])));
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => source.MatchesObservation(null!));
    }

    /// <summary>The gateway refuses erased or substituted receipt observations while retaining completed copy facts.</summary>
    [TestMethod]
    [DataRow("original")]
    [DataRow("absent")]
    [DataRow("substituted")]
    [DataRow("absent-substituted-root")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task ExecuteAsyncWhenReceiptChangesOriginalObjectStopsBeforeDeleteAsync(string change)
    {
        VerifiedEntrySnapshot original = Observation();
        FileEntrySnapshot source = FileEntrySnapshot.Create(original.Path, original.Identity, DeletionCapability.PermanentOnly, original.ObjectIdentity);
        FileObjectIdentity rootObject = change is "substituted" or "absent-substituted-root" ? FileObjectIdentity.Create("replacement") : original.ObjectIdentity;
        FileEntrySnapshot reported = FileEntrySnapshot.Create(source.Path, source.Identity, source.DeletionCapability,
            change is "absent" or "absent-substituted-root" ? null : rootObject);
        VerifiedCopyReceipt receipt = VerifiedCopyReceipt.Create(reported,
            Root(VerifiedEntrySnapshot.Create(source.Path, source.Identity, rootObject)), VerifiedTreeBoundary.Create([], []));
        ScriptedFileOperationPort port = ScriptedFileOperationPort.Create(null, null);
        port.EnqueueInspection(FileInspectionOutcome.Succeeded(source));
        port.EnqueuePreflight(TransferPreflightOutcome.Succeeded([TransferPlanEntry.Transfer(source, receipt.Root.Target.Path)]));
        ProviderStepReceipt copied = ProviderStepReceipt.Create([ProviderStepEffectKind.CopyTargetCreated], null, []);
        port.EnqueueCopy(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, copied));
        port.EnqueueVerification(CopyVerificationOutcome.Succeeded(receipt));
        port.EnqueueDeletion(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        using FileOperationGateway gateway = new(port);

        FileOperationOutcome outcome = await gateway.ExecuteAsync(GatewayTestContext.CreateMove([source.Path]),
            RecordingFileOperationProgress.Create(), CancellationToken.None);

        Assert.AreSame(change == "original" ? null : FileOperationFailureKind.Verification, outcome.Failure);
        Assert.AreEqual(change == "original" ? 1 : 0, port.DeletionModes.Count);
        Assert.AreEqual(change == "original", outcome.Effects.Any(effect => effect.Kind == FileOperationEffectKind.Verified));
        Assert.AreEqual(change == "original", outcome.Effects.Any(effect => effect.Kind == FileOperationEffectKind.SourceDeleted));
        Assert.IsTrue(outcome.Effects.Any(effect => effect.Kind == FileOperationEffectKind.Copied));
        Assert.IsTrue(outcome.Effects.Any(effect => effect.Kind == FileOperationEffectKind.CopyTargetCreated));
        Assert.AreSame(copied, outcome.ProviderSteps[0].Receipt);
    }

    private static VerifiedEntrySnapshot Observation()
    {
        return ReceiptObservationTestContext.Entry("C:/source.txt", TransferPathObservation.CurrentPathVerified).Entry;
    }

    private static VerifiedCopyEntry Root(VerifiedEntrySnapshot source)
    {
        VerifiedEntrySnapshot target = ReceiptObservationTestContext.Entry("D:/destination/source.txt", TransferPathObservation.CurrentPathVerified).Entry;
        return VerifiedCopyEntry.File(source, target, FileContentHash.Create(new string('0', 64)), FileVerificationRequirements.DefaultStream);
    }
}
