using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Retains one gateway and records the exact source work received by each non-mutating attempt.</summary>
internal sealed class DirectoryContinuationTestContext : IDisposable
{
    private readonly List<IReadOnlyList<FileEntrySnapshot>> _attempts = [];

    internal DirectoryContinuationTestContext()
    {
        Gateway = new FileOperationGateway(Port);
        Port.EnqueueInspection(FileInspectionOutcome.Succeeded(Model.RootConflict.Source));
        Port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([Model.RootConflict]));
        Port.ObservePreflightSources(_attempts.Add);
    }

    internal DirectoryMergePlanTestContext Model { get; } = new();
    internal ScriptedFileOperationPort Port { get; } = ScriptedFileOperationPort.Create(null, null);
    internal FileOperationGateway Gateway { get; }
    internal IReadOnlyList<IReadOnlyList<FileEntrySnapshot>> Attempts => _attempts.AsReadOnly();

    internal Task<FileOperationOutcome> StartAsync()
    {
        CopyRequest request = TransferConflictTestContext.CreateCopy([Model.RootConflict.Source.Path], GatewayTestContext.ParsePath(@"D:\destination"));
        return Gateway.ExecuteAsync(request, RecordingFileOperationProgress.Create(), CancellationToken.None);
    }

    internal Task<FileOperationOutcome> ContinueAsync(FileOperationOutcome paused, TransferConflictDecision decision)
    {
        TransferContinuation continuation = Assert.IsInstanceOfType<TransferContinuation>(paused.Continuation);
        return Gateway.ResumeAsync(continuation, TransferConflictResponse.Create(decision, TransferConflictScope.Current),
            RecordingFileOperationProgress.Create(), CancellationToken.None);
    }

    public void Dispose()
    {
        Gateway.Dispose();
    }
}
