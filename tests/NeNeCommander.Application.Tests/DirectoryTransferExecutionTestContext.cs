using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Runs the existing frozen executor over one exact mixed plan and controlled provider responses.</summary>
internal sealed class DirectoryTransferExecutionTestContext
{
    private readonly TransferExecution _execution;

    internal DirectoryTransferExecutionTestContext()
    {
        Fixture = new VerifiedDirectoryTestContext();
        Port = ScriptedFileOperationPort.Create(null, null);
        FileSystemPath destination = GatewayTestContext.ParsePath("D:/destination");
        Request = Assert.IsInstanceOfType<MoveRequest>(Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            MoveRequest.Create([Fixture.Source.Path], destination)).Request);
        FrozenTransfer frozen = FrozenTransfer.Create(Request, [Fixture.Original.RootConflict.Source], destination)
            .CaptureOriginalTrees(Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([Fixture.Original.RootConflict])));
        Port.ObservePreflightSources(sources => Port.EnqueuePreflight(TransferPreflightOutcome.Succeeded(
            [TransferPlanEntry.Transfer(sources[0], Fixture.Plan.Root.Target, Fixture.Plan)])));
        _execution = new TransferExecution(Port, frozen, new object());
    }

    internal MoveRequest Request { get; }
    internal VerifiedDirectoryTestContext Fixture { get; }
    internal ScriptedFileOperationPort Port { get; }

    internal Task<FileOperationOutcome> MoveAsync(ProviderStepOutcome deletion)
    {
        Port.EnqueueCopy(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderDirectoryReceiptTestContext.Success(Fixture.Plan)));
        Port.EnqueueVerification(CopyVerificationOutcome.Succeeded(VerifiedCopyReceipt.Create(Fixture.Source, Fixture.Root, VerifiedTreeBoundary.Create([], []))));
        Port.EnqueueDeletion(deletion);
        return _execution.ExecuteAsync(Fixture.Original.Resolution, RecordingFileOperationProgress.Create(), CancellationToken.None);
    }
}
