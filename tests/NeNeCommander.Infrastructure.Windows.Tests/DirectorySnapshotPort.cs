using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Obtains the exact gateway-created copy snapshot without granting tests access to application internals or performing effects.</summary>
internal sealed class DirectorySnapshotPort : IFileOperationPort
{
    private readonly TransferConflict _conflict;
    private FileEntrySnapshot? _captured;

    private DirectorySnapshotPort(TransferConflict conflict)
    {
        _conflict = conflict;
    }

    internal static async Task<FileEntrySnapshot> CaptureAsync(WindowsDirectoryPlanningFixture fixture, Func<TransferConflict, TransferConflictDecision> decision,
        TransferConflictDecision? rootDecision = null)
    {
        FileEntrySnapshot source = fixture.Source;
        TransferConflict conflict = fixture.Conflict;
        DirectorySnapshotPort port = new(conflict);
        using FileOperationGateway gateway = new(port);
        CopyRequest request = Assert.IsInstanceOfType<CopyRequest>(Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            CopyRequest.Create([source.Path], fixture.Target.Parent!)).Request);
        FileOperationOutcome paused = await gateway.ExecuteAsync(request, IgnoredFileOperationProgress.Create(), CancellationToken.None);
        FileOperationOutcome stopped = paused;
        while (stopped.Continuation is TransferContinuation continuation)
        {
            TransferConflict shown = stopped.Conflicts!.Conflicts[0];
            TransferConflictDecision selected = shown.Target.MergeEvidence is not null ? rootDecision ?? TransferConflictDecision.MergeContents : decision(shown);
            stopped = await gateway.ResumeAsync(continuation,
                TransferConflictResponse.Create(selected, TransferConflictScope.Current), IgnoredFileOperationProgress.Create(), CancellationToken.None);
        }
        Assert.AreSame(FileOperationFailureKind.Copy, stopped.Failure);
        return port._captured ?? throw new AssertFailedException("The gateway did not construct the provider copy snapshot.");
    }

    public Task<FileInspectionOutcome> InspectAsync(FileSystemPath path, FileInspectionPurpose purpose, CancellationToken cancellationToken)
    {
        Assert.AreEqual(_conflict.Source.Path, path);
        return Task.FromResult(FileInspectionOutcome.Succeeded(_conflict.Source));
    }

    public Task<TransferPreflightOutcome> PreflightTransferAsync(IReadOnlyList<FileEntrySnapshot> sources,
        FileSystemPath destination, CancellationToken cancellationToken)
    {
        Assert.HasCount(1, sources);
        if (sources[0].DirectoryWork is not TransferDirectoryWork.ObservedDirectory original)
        {
            return Task.FromResult(TransferPreflightOutcome.Conflicted([_conflict]));
        }
        WindowsTransferDirectoryPlanning planner = new(original.Source, original.Resolution, new NeNeCommander.Infrastructure.Windows.Drives.WindowsDriveBoundary());
        TransferConflictChoice? rootChoice = original.Resolution.Find(sources[0].Path);
        FileSystemPath target = rootChoice is not null && rootChoice.Decision == TransferConflictDecision.KeepBoth ? rootChoice.KeepBothCandidate : _conflict.ExistingTarget;
        return Task.FromResult(planner.Plan(sources[0], (WindowsLocalPath)target, cancellationToken));
    }

    public Task<ProviderStepOutcome> CopyAsync(FileEntrySnapshot source, FileSystemPath destination, CancellationToken cancellationToken)
    {
        _captured = source;
        return Task.FromResult(ProviderStepOutcome.Create(ProviderStepCompletion.Failed(FileOperationFailureKind.Copy), ProviderStepReceipt.Empty));
    }

    public Task<AtomicMoveCapabilityOutcome> GetAtomicMoveCapabilityAsync(FileEntrySnapshot source, FileSystemPath destination, CancellationToken cancellationToken)
    {
        throw new InvalidOperationException("Snapshot capture must stop before this provider step.");
    }

    public Task<ProviderStepOutcome> MoveAsync(FileEntrySnapshot source, FileSystemPath destination, CancellationToken cancellationToken)
    {
        throw new InvalidOperationException("Snapshot capture must stop before this provider step.");
    }

    public Task<CopyVerificationOutcome> VerifyCopyAsync(FileEntrySnapshot source, FileSystemPath destination, CancellationToken cancellationToken)
    {
        throw new InvalidOperationException("Snapshot capture must stop before this provider step.");
    }

    public Task<ProviderStepOutcome> DeleteAsync(FileEntrySnapshot source, DeletionExecutionMode mode, CancellationToken cancellationToken)
    {
        throw new InvalidOperationException("Snapshot capture must stop before this provider step.");
    }

    public Task<ProviderStepOutcome> CreateDirectoryAsync(FileEntrySnapshot location, FileSystemPath target, CancellationToken cancellationToken)
    {
        throw new InvalidOperationException("Snapshot capture must stop before this provider step.");
    }

    public Task<ProviderStepOutcome> CreateEmptyFileAsync(FileEntrySnapshot location, FileSystemPath target, CancellationToken cancellationToken)
    {
        throw new InvalidOperationException("Snapshot capture must stop before this provider step.");
    }

    public Task<ProviderStepOutcome> RenameAsync(FileEntrySnapshot source, FileSystemPath target, CancellationToken cancellationToken)
    {
        throw new InvalidOperationException("Snapshot capture must stop before this provider step.");
    }
}
