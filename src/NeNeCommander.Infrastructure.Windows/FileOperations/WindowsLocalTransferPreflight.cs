using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Threading;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Owns one local transfer batch's ordered name reservations, choices and conflicts before effects.</summary>
internal sealed class WindowsLocalTransferPreflight
{
    private readonly WindowsLocalPath _destination;
    private readonly WindowsDriveBoundary _driveBoundary;
    private readonly HashSet<string> _reservations = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _ordinaryTargets = new(StringComparer.OrdinalIgnoreCase);
    private readonly IReadOnlyList<FileEntrySnapshot> _sources;
    private readonly WindowsTransferBatchObservation _batch;
    private readonly CancellationToken _cancellationToken;
    private readonly List<TransferPlanEntry> _plan = [];
    private readonly List<TransferConflict> _conflicts = [];

    private WindowsLocalTransferPreflight(IReadOnlyList<FileEntrySnapshot> sources, WindowsLocalPath destination,
        WindowsDriveBoundary driveBoundary, CancellationToken cancellationToken)
    {
        _sources = sources;
        _batch = new WindowsTransferBatchObservation(sources, destination, driveBoundary);
        _cancellationToken = cancellationToken;
        _destination = destination;
        _driveBoundary = driveBoundary;
    }

    internal static TransferPreflightOutcome Inspect(
        IReadOnlyList<FileEntrySnapshot> sources,
        FileSystemPath destination,
        WindowsDriveBoundary driveBoundary, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (destination is not WindowsLocalPath localDestination || !driveBoundary.AdmitsLocal(localDestination))
        {
            return TransferPreflightOutcome.Rejected(FileOperationFailureKind.ProviderUnavailable);
        }
        DirectoryInfo destinationDirectory = new(localDestination.CanonicalText);
        return destinationDirectory switch
        {
            _ when !destinationDirectory.Exists => TransferPreflightOutcome.Rejected(FileOperationFailureKind.NotFound),
            _ when (destinationDirectory.Attributes & FileAttributes.ReparsePoint) != 0 =>
                TransferPreflightOutcome.Rejected(FileOperationFailureKind.ProviderUnavailable),
            _ => new WindowsLocalTransferPreflight(sources, localDestination, driveBoundary, cancellationToken).Plan(),
        };
    }

    private TransferPreflightOutcome Plan()
    {
        if (_batch.Capture(_cancellationToken) is FileOperationFailureKind captureFailure)
        {
            return TransferPreflightOutcome.Rejected(captureFailure);
        }
        foreach (FileEntrySnapshot source in _sources)
        {
            _ = _ordinaryTargets.Add(_batch.Target(source).CanonicalText);
        }
        foreach (FileEntrySnapshot source in _sources)
        {
            _cancellationToken.ThrowIfCancellationRequested();
            if (AdmitSource(source) is FileOperationFailureKind failure)
            {
                return TransferPreflightOutcome.Rejected(failure);
            }
        }
        _batch.RequireFinal(_plan, _conflicts, _cancellationToken);
        return _conflicts.Count > 0
            ? TransferPreflightOutcome.Conflicted(_conflicts, _batch.SourceTrees)
            : TransferPreflightOutcome.Succeeded(_plan);
    }

    private FileOperationFailureKind? AdmitSource(FileEntrySnapshot source)
    {
        return !_batch.HasCompleteSources &&
            WindowsLocalFileOperationAdapter.RevalidateTransferSource(source, _driveBoundary) is EntryRejected rejected
            ? rejected.Failure : PlanTarget(source, _batch.Entry(source), _batch.Target(source));
    }
    private FileOperationFailureKind? PlanTarget(FileEntrySnapshot source, FileSystemInfo entry, FileSystemPath ordinaryTarget)
    {
        TransferConflictChoice? choice = source.ConflictChoice;
        bool ordinaryUnavailable = WindowsLocalTransferDestination.Exists(ordinaryTarget.CanonicalText) ||
            _reservations.Contains(ordinaryTarget.CanonicalText);
        if (!ordinaryUnavailable && choice is null)
        {
            _ = _reservations.Add(ordinaryTarget.CanonicalText);
            return AddTransfer(source, ordinaryTarget);
        }
        if (choice?.Decision == TransferConflictDecision.Skip)
        {
            _plan.Add(TransferPlanEntry.Skip(source, ordinaryTarget));
            return null;
        }
        if (choice?.Decision == TransferConflictDecision.MergeContents)
        {
            return ReserveMerge(source, ordinaryTarget);
        }
        if (choice?.Decision == TransferConflictDecision.OverwriteContents)
        {
            return ReserveOverwrite(source, ordinaryTarget, choice);
        }
        TransferConflictChoice? keepBothChoice = choice is not null &&
            choice.Decision == TransferConflictDecision.KeepBoth ? choice : null;
        return ReserveCandidate(source, entry, ordinaryTarget, keepBothChoice);
    }

    private FileOperationFailureKind? ReserveMerge(FileEntrySnapshot source, FileSystemPath target)
    {
        return _batch.Merge(source) is null || !_reservations.Add(target.CanonicalText)
            ? FileOperationFailureKind.Conflict : AddTransfer(source, target);
    }

    private FileOperationFailureKind? ReserveOverwrite(FileEntrySnapshot source, FileSystemPath ordinaryTarget, TransferConflictChoice choice)
    {
        if (ordinaryTarget is not WindowsLocalPath target || choice.Target.OverwriteEvidence is not TransferOverwriteEvidence original ||
            !FileSystemPathIdentityComparer.Instance.Equals(choice.Source, source.Path) ||
            !FileSystemPathIdentityComparer.Instance.Equals(choice.Target.Path, ordinaryTarget) ||
            _reservations.Contains(ordinaryTarget.CanonicalText))
        {
            return FileOperationFailureKind.Conflict;
        }
        using WindowsOverwritePairLease pair = WindowsOverwritePairLease.Open(source, target, _driveBoundary);
        pair.Revalidate(original);
        _ = _reservations.Add(ordinaryTarget.CanonicalText);
        _plan.Add(TransferPlanEntry.Transfer(source, ordinaryTarget));
        return null;
    }

    private FileOperationFailureKind? ReserveCandidate(
        FileEntrySnapshot source,
        FileSystemInfo entry,
        FileSystemPath ordinaryTarget,
        TransferConflictChoice? keepBothChoice)
    {
        FileSystemPath? candidate = keepBothChoice is not null
            ? keepBothChoice.KeepBothCandidate : AllocateKeepBoth(entry);
        if (candidate is null ||
            candidate.Parent is not FileSystemPath candidateParent ||
            !FileSystemPathIdentityComparer.Instance.Equals(candidateParent, _destination) ||
            WindowsLocalTransferDestination.Exists(candidate.CanonicalText) ||
            _reservations.Contains(candidate.CanonicalText) || _ordinaryTargets.Contains(candidate.CanonicalText))
        {
            FileSystemPath? replacement = AllocateKeepBoth(entry);
            if (replacement is null)
            {
                return FileOperationFailureKind.ProviderUnavailable;
            }
            RecordConflict(source, ordinaryTarget, replacement);
            return null;
        }
        if (keepBothChoice is not null)
        {
            _ = _reservations.Add(candidate.CanonicalText);
            return AddTransfer(source, candidate);
        }
        RecordConflict(source, ordinaryTarget, candidate);
        return null;
    }

    private void RecordConflict(FileEntrySnapshot source, FileSystemPath ordinaryTarget, FileSystemPath candidate)
    {
        TransferDirectoryMergeEvidence? merge = _reservations.Contains(ordinaryTarget.CanonicalText) ? null : _batch.Merge(source);
        TransferOverwriteCapability overwrite = merge is not null
            ? TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Folder)
            : _reservations.Contains(ordinaryTarget.CanonicalText)
            ? TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.ReservedTarget)
            : WindowsOverwriteEligibility.Inspect(source, ordinaryTarget, _driveBoundary);
        _ = _reservations.Add(ordinaryTarget.CanonicalText);
        _ = _reservations.Add(candidate.CanonicalText);
        _conflicts.Add(TransferConflict.Create(source, TransferConflictTarget.Create(ordinaryTarget, overwrite, merge), candidate));
    }

    private FileSystemPath? AllocateKeepBoth(FileSystemInfo entry)
    {
        string extension = entry is FileInfo ? Path.GetExtension(entry.Name) : string.Empty;
        string stem = extension.Length == 0 ? entry.Name : entry.Name[..^extension.Length];
        for (BigInteger suffix = 2; ; suffix++)
        {
            _cancellationToken.ThrowIfCancellationRequested();
            string candidateName = stem + " (" + suffix.ToString(CultureInfo.InvariantCulture) + ")" + extension;
            FileSystemPath? candidate = DirectChild(_destination, candidateName);
            if (candidate is null)
            {
                return null;
            }
            if (!WindowsLocalTransferDestination.Exists(candidate.CanonicalText) && !_reservations.Contains(candidate.CanonicalText) && !_ordinaryTargets.Contains(candidate.CanonicalText))
            {
                return candidate;
            }
        }
    }

    private FileOperationFailureKind? AddTransfer(FileEntrySnapshot source, FileSystemPath target)
    {
        if (source.DirectoryWork is not TransferDirectoryWork.ObservedDirectory original)
        {
            _plan.Add(TransferPlanEntry.Transfer(source, target));
            return null;
        }
        WindowsTransferDirectoryPlanning planner = new(original.Source, original.Resolution, _driveBoundary);
        TransferPreflightOutcome outcome = planner.Plan(source, (WindowsLocalPath)target, _cancellationToken);
        if (outcome is ConflictSet conflicts)
        {
            _conflicts.AddRange(conflicts.Conflicts);
            return null;
        }
        if (outcome is TransferPreflightSucceeded completed)
        {
            _plan.AddRange(completed.Plan);
            return null;
        }
        return outcome.Failure;
    }

    private static FileSystemPath? DirectChild(WindowsLocalPath destination, string name)
    {
        return name.Length > 255 ? null : (destination.Child(name) as PathParseSuccess)?.Path;
    }
}
