using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves a different pending root's original descendants are frozen before the first modal answer.</summary>
[TestClass]
public sealed class TransferUnansweredDirectoryTests
{
    /// <summary>Answering a file first cannot cause an unanswered folder to acquire a newly observed source tree.</summary>
    [TestMethod]
    public async Task ResumeAsyncWhenAnotherRootWasAnsweredRetainsUnansweredDirectoryTree()
    {
        DirectoryMergePlanTestContext fixture = new();
        FileSystemPath destination = GatewayTestContext.ParsePath(@"D:\destination");
        TransferConflict first = TransferConflictTestContext.Conflict(GatewayTestContext.ParsePath(@"C:\first.txt"), destination, "first (2).txt");
        ScriptedFileOperationPort port = ScriptedFileOperationPort.Create(null, null);
        List<IReadOnlyList<FileEntrySnapshot>> attempts = [];
        port.EnqueueInspection(FileInspectionOutcome.Succeeded(first.Source));
        port.EnqueueInspection(FileInspectionOutcome.Succeeded(fixture.RootConflict.Source));
        port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([first, fixture.RootConflict]));
        port.ObservePreflightSources(sources =>
        {
            attempts.Add(sources);
            if (attempts.Count == 2)
            {
                port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([TransferConflict.Create(sources[1],
                    fixture.RootConflict.Target, fixture.RootConflict.KeepBothCandidate)]));
            }
        });
        using FileOperationGateway gateway = new(port);
        FileOperationOutcome paused = await gateway.ExecuteAsync(TransferConflictTestContext.CreateCopy([first.Source.Path, fixture.RootConflict.Source.Path], destination),
            RecordingFileOperationProgress.Create(), CancellationToken.None);

        FileOperationOutcome next = await gateway.ResumeAsync(Assert.IsInstanceOfType<TransferContinuation>(paused.Continuation),
            TransferConflictResponse.Create(TransferConflictDecision.KeepBoth, TransferConflictScope.Current), RecordingFileOperationProgress.Create(), CancellationToken.None);

        _ = Assert.IsInstanceOfType<TransferContinuation>(next.Continuation);
        TransferDirectoryWork.ObservedDirectory folder = Assert.IsInstanceOfType<TransferDirectoryWork.ObservedDirectory>(attempts[1][1].DirectoryWork);
        Assert.AreSame(fixture.Evidence.Source, folder.Source);
        Assert.IsEmpty(folder.Resolution.Choices);
        Assert.IsNull(attempts[1][1].ConflictChoice);
        Assert.AreSame(first.Target, attempts[1][0].ConflictChoice?.Target);
        Assert.IsEmpty(next.Effects);
        Assert.IsEmpty(next.ProviderSteps);
    }
}
