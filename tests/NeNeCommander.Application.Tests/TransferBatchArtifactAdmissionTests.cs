using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves complete batch reservations reach providers and invalid facts survive refusal before verification.</summary>
[TestClass]
public sealed class TransferBatchArtifactAdmissionTests
{
    /// <summary>Every completion retains its original receipt while an artifact at a future target stops further work.</summary>
    [TestMethod]
    [DataRow("success", "path")]
    [DataRow("failure", "path")]
    [DataRow("cancelled", "path")]
    [DataRow("success", "object")]
    [DataRow("failure", "object")]
    [DataRow("cancelled", "object")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public async Task ExecuteAsyncWhenArtifactClaimsLaterTargetRetainsReceiptAndStopsBatch(string completion, string alias)
    {
        FileEntrySnapshot first = Source("C:/a");
        FileEntrySnapshot second = Source("C:/b");
        FileSystemPath destination = GatewayTestContext.ParsePath("D:/destination");
        FileSystemPath firstTarget = GatewayTestContext.ParsePath("D:/destination/a");
        FileSystemPath laterTarget = GatewayTestContext.ParsePath("D:/destination/b");
        ScriptedFileOperationPort port = ScriptedFileOperationPort.Create(null, null);
        port.EnqueuePreflight(TransferPreflightOutcome.Succeeded(
            [TransferPlanEntry.Transfer(first, firstTarget), TransferPlanEntry.Transfer(second, laterTarget)]));
        TransferArtifactReceipt artifact = Claim(laterTarget, second, alias);
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([ProviderStepEffectKind.CopyTargetCreated],
            ProviderTargetObservation.MayHaveChanged(ReceiptObservationTestContext.Entry(firstTarget.CanonicalText, TransferPathObservation.LastKnownPath)), [artifact]);
        ProviderStepCompletion result = completion switch
        {
            "success" => ProviderStepCompletion.Succeeded,
            "failure" => ProviderStepCompletion.Failed(FileOperationFailureKind.Copy),
            _ => ProviderStepCompletion.Cancelled,
        };
        port.EnqueueCopy(ProviderStepOutcome.Create(result, receipt));
        CopyRequest request = TransferConflictTestContext.CreateCopy([first.Path, second.Path], destination);
        TransferExecution execution = new(port, FrozenTransfer.Create(request, [first, second], destination), new object());
        FileOperationOutcome outcome = await execution.ExecuteAsync(TransferResolution.None, RecordingFileOperationProgress.Create(), CancellationToken.None);
        Assert.AreSame(FileOperationFailureKind.ProviderUnavailable, outcome.Failure);
        Assert.HasCount(1, port.CopiedSources);
        Assert.AreSame(receipt, outcome.ProviderSteps.Single().Receipt);
        Assert.AreSame(artifact, outcome.ProviderSteps.Single().Receipt.Artifacts.Single());
        Assert.IsTrue(outcome.Effects.Any(effect => effect.Kind == FileOperationEffectKind.CopyTargetCreated));
        Assert.IsFalse(port.Calls.Any(call => call.StartsWith("Verify:", System.StringComparison.Ordinal)));
        TransferArtifactReservations reservations = Assert.IsInstanceOfType<TransferArtifactReservations>(port.CopiedSources.Single().TransferReservations);
        Assert.IsTrue(reservations.ContainsPath(first.Path));
        Assert.IsTrue(reservations.ContainsPath(second.Path));
        Assert.IsTrue(reservations.ContainsPath(laterTarget));
    }

    private static TransferArtifactReceipt Claim(FileSystemPath laterTarget, FileEntrySnapshot source, string alias)
    {
        TransferArtifactEntry claim = alias == "object"
            ? TransferArtifactEntry.Create(Assert.IsInstanceOfType<WindowsLocalPath>(GatewayTestContext.ParsePath("D:/destination/independent")),
                Assert.IsInstanceOfType<FileObjectIdentity>(source.ObjectIdentity), ArtifactFullIdentityObservation.NotObserved, TransferPathObservation.LastKnownPath)
            : ReceiptObservationTestContext.ArtifactEntry(laterTarget.CanonicalText, TransferPathObservation.LastKnownPath);
        return TransferArtifactReceipt.Identified(TransferArtifactRole.PreparedContent, claim,
            ArtifactContentObservation.Unknown, ArtifactLinkObservation.Retained);
    }

    private static FileEntrySnapshot Source(string path)
    {
        VerifiedEntrySnapshot entry = ReceiptObservationTestContext.Entry(path, TransferPathObservation.CurrentPathVerified).Entry;
        return FileEntrySnapshot.Create(entry.Path, entry.Identity, DeletionCapability.NotRequested, entry.ObjectIdentity);
    }
}
