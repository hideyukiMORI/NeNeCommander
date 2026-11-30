using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves cancellation at successful verification retains its exact completed effects.</summary>
[TestClass]
public sealed class GatewayCopyCancellationBoundaryTests
{
    /// <summary>Copy cancellation after verification stops before the next source without losing either completed effect.</summary>
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task ExecuteAsyncWhenCopyIsCancelledAfterVerificationRetainsEffectsAndStopsBatch(int sourceCount)
    {
        using CancellationTokenSource cancellation = new();
        FileSystemPath first = GatewayTestContext.ParsePath("C:/first");
        FileSystemPath second = GatewayTestContext.ParsePath("C:/second");
        ScriptedFileOperationPort port = ScriptedFileOperationPort.Create(ScriptedCallbackPoint.AfterVerification, cancellation.Cancel);
        port.EnqueueInspection(GatewayTestContext.Inspection(first, DeletionCapability.PermanentOnly));
        if (sourceCount == 2)
        {
            port.EnqueueInspection(GatewayTestContext.Inspection(second, DeletionCapability.PermanentOnly));
        }
        port.EnqueuePreflight(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        port.EnqueueCopy(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        port.EnqueueVerification(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        using FileOperationGateway gateway = new(port);
        RecordingFileOperationProgress progress = RecordingFileOperationProgress.Create();

        FileOperationOutcome outcome = await gateway.ExecuteAsync(GatewayTestContext.CreateCopy(sourceCount == 1 ? [first] : [first, second]),
            progress, cancellation.Token);

        Assert.AreSame(FileOperationCompletionKind.Cancelled, outcome.Completion);
        Assert.HasCount(2, outcome.Effects);
        Assert.AreSame(FileOperationEffectKind.Copied, outcome.Effects[0].Kind);
        Assert.AreSame(FileOperationEffectKind.Verified, outcome.Effects[1].Kind);
        Assert.AreSame(first, outcome.Effects[1].Source);
        Assert.IsEmpty(progress.Reports);
        Assert.HasCount(sourceCount + 3, port.Calls);
        Assert.AreEqual("Verify:" + first.CanonicalText, port.Calls[sourceCount + 2]);
    }
}
