using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves the existing copy/move executor transports only the admitted resolved directory plan.</summary>
[TestClass]
public sealed class TransferDirectoryExecutionPlanTests
{
    /// <summary>A selected merge cannot use atomic move and its exact resolved plan reaches the existing CopyAsync port.</summary>
    [TestMethod]
    public async Task ResumeAsyncWhenMergePlanIsAdmittedUsesCopyPortWithExactResolvedOwner()
    {
        TransferConflict conflict = DirectoryMergeConflictTestContext.Conflict("empty");
        ScriptedFileOperationPort port = ScriptedFileOperationPort.Create(null, null);
        List<TransferDirectoryPlan> admitted = [];
        port.EnqueueInspection(FileInspectionOutcome.Succeeded(conflict.Source));
        port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([conflict]));
        port.EnqueueCopy(ProviderStepOutcome.Create(ProviderStepCompletion.Failed(FileOperationFailureKind.Copy), ProviderStepReceipt.Empty));
        ConfigurePlan(port, conflict, admitted);
        using FileOperationGateway gateway = new(port);
        FileSystemPath destination = GatewayTestContext.ParsePath(@"D:\destination");
        MoveRequest request = Assert.IsInstanceOfType<MoveRequest>(Assert.IsInstanceOfType<FileOperationRequestAccepted>(MoveRequest.Create([conflict.Source.Path], destination)).Request);
        FileOperationOutcome paused = await gateway.ExecuteAsync(request, RecordingFileOperationProgress.Create(), CancellationToken.None);

        FileOperationOutcome stopped = await gateway.ResumeAsync(Assert.IsInstanceOfType<TransferContinuation>(paused.Continuation),
            TransferConflictResponse.Create(TransferConflictDecision.MergeContents, TransferConflictScope.Current), RecordingFileOperationProgress.Create(), CancellationToken.None);

        Assert.AreSame(FileOperationFailureKind.Copy, stopped.Failure);
        Assert.HasCount(1, port.CopiedSources);
        Assert.HasCount(1, admitted);
        TransferDirectoryWork.ResolvedDirectory work = Assert.IsInstanceOfType<TransferDirectoryWork.ResolvedDirectory>(port.CopiedSources[0].DirectoryWork);
        Assert.AreSame(admitted[0], work.Plan);
        Assert.AreSame(admitted[0].Source, work.Source);
        Assert.AreSame(admitted[0].RootChoice, port.CopiedSources[0].ConflictChoice);
        Assert.AreSame(conflict.ExistingTarget, port.CopiedSources[0].TransferTarget);
        Assert.IsFalse(port.Calls.Any(call => call.StartsWith("Atomic", System.StringComparison.Ordinal) || call.StartsWith("Delete:", System.StringComparison.Ordinal)));
        Assert.IsEmpty(stopped.Effects);
    }

    private static void ConfigurePlan(ScriptedFileOperationPort port, TransferConflict conflict, List<TransferDirectoryPlan> admitted)
    {
        port.ObservePreflightSources(sources =>
        {
            if (sources[0].DirectoryWork is TransferDirectoryWork.ObservedDirectory original)
            {
                TransferDirectoryMergeEvidence evidence = Assert.IsInstanceOfType<TransferDirectoryMergeEvidence>(conflict.Target.MergeEvidence);
                TransferDirectoryEntry root = Assert.IsInstanceOfType<TransferDirectoryEntry>(original.Source.Find(conflict.Source.Path));
                TransferDirectoryPlan plan = TransferDirectoryPlan.Create(original.Source, original.Resolution,
                    [TransferDirectoryPlanEntry.Merge(root, evidence.Root)]);
                admitted.Add(plan);
                port.EnqueuePreflight(TransferPreflightOutcome.Succeeded([TransferPlanEntry.Transfer(sources[0], conflict.ExistingTarget, plan)]));
            }
        });
    }
}
