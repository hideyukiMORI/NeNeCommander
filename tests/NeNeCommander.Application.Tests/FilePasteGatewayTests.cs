using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Exercises paste qualification through the gateway with deterministic provider responses.</summary>
[TestClass]
public sealed class FilePasteGatewayTests
{
    /// <summary>Target creation is also recorded on a successful, verified transfer.</summary>
    [TestMethod]
    [DataRow("copy")]
    [DataRow("move")]
    public async Task ExecuteAsyncWhenCreatedTargetIsVerifiedQualifiesCompletedTransfer(string action)
    {
        FileOperationRequest request = Request(action == "copy" ? OperationKind.Copy : OperationKind.Move, [@"C:\item"]);
        ScriptedFileOperationPort port = ScriptedFileOperationPort.Create(null, null);
        port.EnqueueInspection(TransferConflictTestContext.Inspection(request.Sources[0]));
        port.EnqueuePreflight(Success());
        EnqueueTransfer(port);
        using FileOperationGateway gateway = new(port);

        FileOperationOutcome outcome = await gateway.ExecuteAsync(request, RecordingFileOperationProgress.Create(), CancellationToken.None);

        Assert.AreSame(FileOperationCompletionKind.Succeeded, outcome.Completion);
        Assert.AreSame(FileOperationEffectKind.CopyTargetCreated, outcome.Effects[0].Kind);
        Assert.AreSame(FileOperationEffectKind.Verified, outcome.Effects[2].Kind);
        Assert.IsTrue(FilePasteCompletion.IsComplete(request, outcome));
    }

    /// <summary>A created target cannot authorize completion when verification fails.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task ExecuteAsyncWhenVerificationFailsPreservesTargetAndRefusesCompletion()
    {
        FileOperationRequest request = Request(OperationKind.Move, [@"C:\item"]);
        ScriptedFileOperationPort port = ScriptedFileOperationPort.Create(null, null);
        port.EnqueueInspection(TransferConflictTestContext.Inspection(request.Sources[0]));
        port.EnqueuePreflight(Success());
        EnqueueCopy(port);
        port.EnqueueVerification(ProviderStepOutcome.Create(
            ProviderStepCompletion.Failed(FileOperationFailureKind.Verification), ProviderStepReceipt.Empty));
        using FileOperationGateway gateway = new(port);

        FileOperationOutcome outcome = await gateway.ExecuteAsync(request, RecordingFileOperationProgress.Create(), CancellationToken.None);

        Assert.AreSame(FileOperationFailureKind.Verification, outcome.Failure);
        Assert.AreSame(FileOperationEffectKind.CopyTargetCreated, outcome.Effects[0].Kind);
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, outcome));
        Assert.IsEmpty(port.DeletionModes);
    }

    /// <summary>A successful resume can still leave one or every original source behind.</summary>
    [TestMethod]
    [DataRow("copy", "all")]
    [DataRow("copy", "one")]
    [DataRow("move", "all")]
    [DataRow("move", "one")]
    public async Task ResumeAsyncWhenSkippedRejectsWholeOfferAndPreservesActualTransfer(string action, string skipped)
    {
        FileOperationRequest request = Request(action == "copy" ? OperationKind.Copy : OperationKind.Move,
            skipped == "all" ? [@"C:\skip"] : [@"C:\skip", @"C:\item"]);
        FileSystemPath destination = request is MoveRequest move ? move.Destination : Assert.IsInstanceOfType<CopyRequest>(request).Destination;
        FileSystemPath source = request.Sources[0];
        TransferConflict conflict = TransferConflictTestContext.Conflict(source, destination, "skip (2)");
        ScriptedFileOperationPort port = ScriptedFileOperationPort.Create(null, null);
        port.EnqueueInspection(TransferConflictTestContext.Inspection(source));
        port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([conflict]));
        TransferPlanEntry skip = TransferPlanEntry.Skip(
            TransferConflictTestContext.ResolvedSource(conflict, TransferConflictDecision.Skip), conflict.ExistingTarget);
        if (skipped == "one")
        {
            FileInspectionSucceeded item = TransferConflictTestContext.Inspection(request.Sources[1]);
            port.EnqueueInspection(item);
            port.EnqueuePreflight(TransferPreflightOutcome.Succeeded([skip,
                TransferPlanEntry.Transfer(item.Snapshot, GatewayTestContext.ParsePath(@"D:\destination\item"))]));
            EnqueueTransfer(port);
        }
        else
        {
            port.EnqueuePreflight(TransferPreflightOutcome.Succeeded([skip]));
        }
        using FileOperationGateway gateway = new(port);
        FileOperationOutcome paused = await gateway.ExecuteAsync(request, RecordingFileOperationProgress.Create(), CancellationToken.None);
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, paused));
        TransferContinuation continuation = Assert.IsInstanceOfType<TransferContinuation>(paused.Continuation);

        FileOperationOutcome outcome = await TransferConflictTestContext.ResumeSkipAsync(gateway, continuation);

        Assert.AreSame(FileOperationCompletionKind.Succeeded, outcome.Completion);
        Assert.HasCount(1, outcome.NotTransferred);
        Assert.AreSame(source, outcome.NotTransferred[0]);
        Assert.IsFalse(FilePasteCompletion.IsComplete(request, outcome));
        Assert.HasCount(request is MoveRequest ? request.Sources.Count - 1 : 0, port.DeletionModes);
        if (skipped == "one")
        {
            Assert.AreSame(request is MoveRequest ? FileOperationEffectKind.SourceDeleted : FileOperationEffectKind.Verified, outcome.Effects[^1].Kind);
            Assert.AreSame(request.Sources[1], outcome.Effects[^1].Source);
        }
    }

    /// <summary>A completed directory merge can retain a skipped descendant and the source root.</summary>
    [TestMethod]
    public async Task MoveAsyncWhenDirectoryRetainsSkippedChildRefusesCompletion()
    {
        DirectoryTransferExecutionTestContext context = new();
        ProviderStepReceipt receipt = ProviderDirectoryReceiptTestContext.Removed(context.Fixture.Plan);

        FileOperationOutcome outcome = await context.MoveAsync(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, receipt));

        Assert.AreSame(FileOperationCompletionKind.Succeeded, outcome.Completion);
        Assert.AreSame(FileOperationEffectKind.SourcePartiallyDeleted, outcome.Effects[^1].Kind);
        Assert.HasCount(1, outcome.NotTransferred);
        Assert.IsFalse(FilePasteCompletion.IsComplete(context.Request, outcome));
        Assert.AreSame(receipt, outcome.ProviderSteps[^1].Receipt);
    }

    private static FileOperationRequest Request(OperationKind kind, string[] names)
    {
        return Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            FilePasteRequest.Create(names, kind, GatewayTestContext.ParsePath(@"D:\destination"))).Request;
    }

    private static void EnqueueTransfer(ScriptedFileOperationPort port)
    {
        EnqueueCopy(port);
        port.EnqueueVerification(Success());
        port.EnqueueDeletion(Success());
    }

    private static void EnqueueCopy(ScriptedFileOperationPort port)
    {
        ProviderStepReceipt created = ProviderStepReceipt.Create([ProviderStepEffectKind.CopyTargetCreated], null, []);
        port.EnqueueCopy(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, created));
    }

    private static ProviderStepOutcome Success()
    {
        return ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty);
    }
}
