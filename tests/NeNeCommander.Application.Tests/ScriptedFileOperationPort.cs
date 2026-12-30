using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

internal sealed class ScriptedFileOperationPort : IFileOperationPort
{
    private Action<IReadOnlyList<FileEntrySnapshot>>? _preflightSourceObserver;
    private readonly Action? _callback;
    private readonly ScriptedCallbackPoint? _callbackPoint;
    private readonly List<string> _calls;
    private readonly List<FileEntrySnapshot> _copiedSources = [];
    private readonly Queue<ProviderStepOutcome> _copies;
    private readonly Queue<ProviderStepOutcome> _deletions;
    private readonly Queue<ProviderStepOutcome> _directoryCreations;
    private readonly Queue<ProviderStepOutcome> _fileCreations = [];
    private readonly Queue<AtomicMoveCapabilityOutcome> _atomicMoveCapabilities;
    private readonly Queue<ProviderStepOutcome> _atomicMoves;
    private readonly Queue<Task<FileInspectionOutcome>> _inspections;
    private readonly Queue<ProviderStepOutcome> _preflights;
    private readonly Queue<TransferPreflightOutcome> _transferPreflights;
    private readonly Queue<ProviderStepOutcome> _renames;
    private readonly Queue<ProviderStepOutcome> _verifications;
    private readonly Queue<CopyVerificationOutcome> _verificationEvidence = [];
    private readonly List<DeletionExecutionMode> _deletionModes = [];
    private readonly List<FileInspectionPurpose> _inspectionPurposes = [];

    private ScriptedFileOperationPort(ScriptedCallbackPoint? callbackPoint, Action? callback)
    {
        _callbackPoint = callbackPoint;
        _callback = callback;
        _calls = [];
        _copies = [];
        _deletions = [];
        _directoryCreations = [];
        _atomicMoveCapabilities = [];
        _atomicMoves = [];
        _inspections = [];
        _preflights = [];
        _transferPreflights = [];
        _renames = [];
        _verifications = [];
    }

    internal IReadOnlyList<FileEntrySnapshot> CopiedSources => _copiedSources.AsReadOnly();
    internal IReadOnlyList<string> Calls => new ReadOnlyCollection<string>(_calls);
    internal IReadOnlyList<DeletionExecutionMode> DeletionModes => _deletionModes.AsReadOnly();
    internal IReadOnlyList<FileInspectionPurpose> InspectionPurposes => _inspectionPurposes.AsReadOnly();

    internal static ScriptedFileOperationPort Create(
        ScriptedCallbackPoint? callbackPoint,
        Action? callback)
    {
        return new ScriptedFileOperationPort(callbackPoint, callback);
    }

    internal void ObservePreflightSources(Action<IReadOnlyList<FileEntrySnapshot>> observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _preflightSourceObserver = observer;
    }

    internal void EnqueueInspection(FileInspectionOutcome outcome)
    {
        _inspections.Enqueue(Task.FromResult(outcome));
    }

    internal TaskCompletionSource<FileInspectionOutcome> DelayInspection()
    {
        TaskCompletionSource<FileInspectionOutcome> pending = new(TaskCreationOptions.RunContinuationsAsynchronously);
        _inspections.Enqueue(pending.Task);
        return pending;
    }

    internal void EnqueuePreflight(ProviderStepOutcome outcome)
    {
        _preflights.Enqueue(outcome);
    }

    internal void EnqueuePreflight(TransferPreflightOutcome outcome)
    {
        _transferPreflights.Enqueue(outcome);
    }

    internal void EnqueueCopy(ProviderStepOutcome outcome)
    {
        _copies.Enqueue(outcome);
    }

    internal void EnqueueAtomicMoveCapability(AtomicMoveCapabilityOutcome outcome)
    {
        _atomicMoveCapabilities.Enqueue(outcome);
    }

    internal void EnqueueAtomicMove(ProviderStepOutcome outcome)
    {
        _atomicMoves.Enqueue(outcome);
    }

    internal void EnqueueVerification(ProviderStepOutcome outcome)
    {
        _verifications.Enqueue(outcome);
    }

    internal void EnqueueVerification(CopyVerificationOutcome outcome)
    {
        _verificationEvidence.Enqueue(outcome);
    }

    internal void EnqueueDeletion(ProviderStepOutcome outcome)
    {
        _deletions.Enqueue(outcome);
    }

    internal void EnqueueDirectoryCreation(ProviderStepOutcome outcome)
    {
        _directoryCreations.Enqueue(outcome);
    }

    internal void EnqueueFileCreation(ProviderStepOutcome outcome)
    {
        _fileCreations.Enqueue(outcome);
    }

    internal void EnqueueRename(ProviderStepOutcome outcome)
    {
        _renames.Enqueue(outcome);
    }

    public Task<FileInspectionOutcome> InspectAsync(
        FileSystemPath path,
        FileInspectionPurpose purpose,
        CancellationToken cancellationToken)
    {
        _calls.Add("Inspect:" + path.CanonicalText);
        _inspectionPurposes.Add(purpose);
        Task<FileInspectionOutcome> inspection = _inspections.Dequeue();
        InvokeCallback(ScriptedCallbackPoint.AfterInspection);
        return inspection;
    }

    public Task<TransferPreflightOutcome> PreflightTransferAsync(
        IReadOnlyList<FileEntrySnapshot> sources,
        FileSystemPath destination,
        CancellationToken cancellationToken)
    {
        _preflightSourceObserver?.Invoke(sources);
        _calls.Add("Preflight:" + destination.CanonicalText);
        TransferPreflightOutcome outcome;
        if (_transferPreflights.Count > 0)
        {
            outcome = _transferPreflights.Dequeue();
        }
        else
        {
            ProviderStepOutcome legacy = _preflights.Dequeue();
            if (legacy.Completion == ProviderStepCompletion.Cancelled)
            {
                throw new InvalidOperationException("A cancelled mutation cannot supply preflight evidence.");
            }
            outcome = legacy.Failure is FileOperationFailureKind failure
                ? TransferPreflightOutcome.Rejected(failure)
                : TransferPreflightOutcome.Succeeded(CreatePlan(sources, destination));
        }
        InvokeCallback(ScriptedCallbackPoint.AfterPreflight);
        return Task.FromResult(outcome);
    }

    private static List<TransferPlanEntry> CreatePlan(
        IReadOnlyList<FileEntrySnapshot> sources,
        FileSystemPath destination)
    {
        List<TransferPlanEntry> plan = [];
        foreach (FileEntrySnapshot source in sources)
        {
            string name = source.Path.CanonicalText[(source.Path.CanonicalText.LastIndexOf('\\') + 1)..];
            FileSystemPath target = ((PathParseSuccess)destination.Child(name)).Path;
            plan.Add(TransferPlanEntry.Transfer(source, target));
        }
        return plan;
    }

    public Task<ProviderStepOutcome> CopyAsync(
        FileEntrySnapshot source,
        FileSystemPath destination,
        CancellationToken cancellationToken)
    {
        _calls.Add("Copy:" + source.Path.CanonicalText);
        _copiedSources.Add(source);
        ProviderStepOutcome outcome = _copies.Dequeue();
        InvokeCallback(ScriptedCallbackPoint.AfterCopy);
        return Task.FromResult(outcome);
    }

    public Task<AtomicMoveCapabilityOutcome> GetAtomicMoveCapabilityAsync(
        FileEntrySnapshot source,
        FileSystemPath destination,
        CancellationToken cancellationToken)
    {
        if (_atomicMoveCapabilities.Count == 0)
        {
            return Task.FromResult(AtomicMoveCapabilityOutcome.Unsupported);
        }
        _calls.Add("AtomicCapability:" + source.Path.CanonicalText);
        AtomicMoveCapabilityOutcome outcome = _atomicMoveCapabilities.Dequeue();
        InvokeCallback(ScriptedCallbackPoint.AfterAtomicCapability);
        return Task.FromResult(outcome);
    }

    public Task<ProviderStepOutcome> MoveAsync(
        FileEntrySnapshot source,
        FileSystemPath destination,
        CancellationToken cancellationToken)
    {
        _calls.Add("AtomicMove:" + source.Path.CanonicalText);
        ProviderStepOutcome outcome = _atomicMoves.Dequeue();
        InvokeCallback(ScriptedCallbackPoint.AfterAtomicMove);
        return Task.FromResult(outcome);
    }

    public Task<CopyVerificationOutcome> VerifyCopyAsync(
        FileEntrySnapshot source,
        FileSystemPath destination,
        CancellationToken cancellationToken)
    {
        _calls.Add("Verify:" + source.Path.CanonicalText);
        if (_verificationEvidence.Count != 0)
        {
            return Task.FromResult(_verificationEvidence.Dequeue());
        }
        ProviderStepOutcome outcome = _verifications.Dequeue();
        InvokeCallback(ScriptedCallbackPoint.AfterVerification);
        return Task.FromResult(VerificationTestEvidence.FromStep(outcome, source, destination));
    }

    public Task<ProviderStepOutcome> DeleteAsync(
        FileEntrySnapshot source,
        DeletionExecutionMode mode,
        CancellationToken cancellationToken)
    {
        string operation = mode == DeletionExecutionMode.Recycle ? "Recycle:" : "Delete:";
        _deletionModes.Add(mode);
        _calls.Add(operation + source.Path.CanonicalText);
        ProviderStepOutcome outcome = _deletions.Dequeue();
        InvokeCallback(ScriptedCallbackPoint.AfterDeletion);
        return Task.FromResult(outcome);
    }

    public Task<ProviderStepOutcome> CreateDirectoryAsync(
        FileEntrySnapshot location,
        FileSystemPath target,
        CancellationToken cancellationToken)
    {
        _calls.Add("CreateDirectory:" + target.CanonicalText);
        return Task.FromResult(_directoryCreations.Dequeue());
    }

    public Task<ProviderStepOutcome> CreateEmptyFileAsync(
        FileEntrySnapshot location,
        FileSystemPath target,
        CancellationToken cancellationToken)
    {
        _calls.Add("CreateEmptyFile:" + target.CanonicalText);
        ProviderStepOutcome outcome = _fileCreations.Dequeue();
        InvokeCallback(ScriptedCallbackPoint.AfterFileCreation);
        return Task.FromResult(outcome);
    }

    public Task<ProviderStepOutcome> RenameAsync(
        FileEntrySnapshot source,
        FileSystemPath target,
        CancellationToken cancellationToken)
    {
        _calls.Add("Rename:" + source.Path.CanonicalText + ">" + target.CanonicalText);
        return Task.FromResult(_renames.Dequeue());
    }

    private void InvokeCallback(ScriptedCallbackPoint point)
    {
        if (_callbackPoint == point)
        {
            _callback?.Invoke();
        }
    }
}
