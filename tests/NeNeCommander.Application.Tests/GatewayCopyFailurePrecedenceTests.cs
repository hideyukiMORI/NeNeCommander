using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Preserves a returned copy failure when cancellation arrives at the same provider boundary.</summary>
[TestClass]
public sealed class GatewayCopyFailurePrecedenceTests
{
    /// <summary>A returned failed copy and its existing effects are not replaced by a later cancellation label.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task ExecuteAsyncWhenCopyFailsAsCancellationArrivesKeepsFailureAndReceipt()
    {
        using CancellationTokenSource cancellation = new();
        FileSystemPath source = GatewayTestContext.ParsePath("C:/first");
        ScriptedFileOperationPort port = ScriptedFileOperationPort.Create(ScriptedCallbackPoint.AfterCopy, cancellation.Cancel);
        port.EnqueueInspection(GatewayTestContext.Inspection(source, DeletionCapability.NotRequested));
        port.EnqueuePreflight(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([ProviderStepEffectKind.CopyTargetCreated], null, []);
        port.EnqueueCopy(ProviderStepOutcome.Create(ProviderStepCompletion.Failed(FileOperationFailureKind.Copy), receipt));
        using FileOperationGateway gateway = new(port);
        RecordingFileOperationProgress progress = RecordingFileOperationProgress.Create();

        FileOperationOutcome outcome = await gateway.ExecuteAsync(GatewayTestContext.CreateCopy([source]), progress, cancellation.Token);

        Assert.AreSame(FileOperationFailureKind.Copy, outcome.Failure);
        Assert.AreSame(FileOperationCompletionKind.PartiallyCompleted, outcome.Completion);
        Assert.AreSame(receipt, outcome.ProviderSteps[0].Receipt);
        Assert.HasCount(1, outcome.Effects);
        Assert.AreSame(FileOperationEffectKind.CopyTargetCreated, outcome.Effects[0].Kind);
        Assert.HasCount(3, port.Calls);
        Assert.IsEmpty(progress.Reports);
    }
}
