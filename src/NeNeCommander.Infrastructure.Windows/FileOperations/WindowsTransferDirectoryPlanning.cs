using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Resolves one original directory tree into the existing preflight result without performing any transfer effect.</summary>
internal sealed class WindowsTransferDirectoryPlanning
{
    private readonly TransferSourceTree _source;
    private readonly TransferResolution _resolution;
    private readonly WindowsDriveBoundary _driveBoundary;
    private readonly WindowsDirectoryTargetContinuation _targets;
    private readonly WindowsTransferDirectoryReservations _reservations = new();
    private readonly List<TransferDirectoryPlanEntry> _entries = [];
    private readonly List<TransferConflict> _conflicts = [];

    internal WindowsTransferDirectoryPlanning(TransferSourceTree source, TransferResolution resolution, WindowsDriveBoundary driveBoundary)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(resolution);
        ArgumentNullException.ThrowIfNull(driveBoundary);
        _source = source;
        _resolution = resolution;
        _driveBoundary = driveBoundary;
        _targets = new WindowsDirectoryTargetContinuation(driveBoundary, resolution);
    }

    internal TransferPreflightOutcome Plan(FileEntrySnapshot source, WindowsLocalPath target, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        if (_entries.Count != 0 || !source.MatchesObservation(_source.Root.Entry))
        {
            throw new ArgumentException("Directory planning requires one attempt over its original source.", nameof(source));
        }
        WindowsTransferTreeObservation observation = new(_driveBoundary);
        observation.RevalidateSource(_source, cancellationToken);
        TransferDirectoryPlanEntry root = CreateRoot(target, cancellationToken);
        _entries.Add(root);
        if (root is TransferDirectoryPlanEntry.MergedEntry && _resolution.Find(source.Path)?.Target.MergeEvidence is TransferDirectoryMergeEvidence evidence)
        {
            _targets.Capture(evidence, cancellationToken);
        }
        for (int index = 0; index < _entries.Count; index++)
        {
            AppendChildren(_entries[index], cancellationToken);
        }
        observation.RevalidateSource(_source, cancellationToken);
        _targets.RequireUnchanged(cancellationToken);
        return _conflicts.Count > 0 ? TransferPreflightOutcome.Conflicted(_conflicts)
            : root is TransferDirectoryPlanEntry.RetainedEntry ? TransferPreflightOutcome.Succeeded([TransferPlanEntry.Skip(source, target)])
                : TransferPreflightOutcome.Succeeded([TransferPlanEntry.Transfer(source, target, TransferDirectoryPlan.Create(_source, _resolution, _entries))]);
    }

    private TransferDirectoryPlanEntry CreateRoot(WindowsLocalPath target, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        TransferDirectoryEntry source = _source.Find(_source.Root.Entry.Path) ?? throw new IOException("The original source root is absent.");
        TransferConflictChoice? choice = _resolution.Find(source.Entry.Path);
        if (choice is not null && choice.Decision == TransferConflictDecision.Skip)
        {
            return TransferDirectoryPlanEntry.Skip(source, choice);
        }
        if (choice is not null && choice.Decision == TransferConflictDecision.MergeContents)
        {
            TransferDirectoryMergeEvidence evidence = choice.Target.MergeEvidence ?? throw new IOException("The original merge observation is absent.");
            return ReferenceEquals(evidence.Source, _source) && FileSystemPathIdentityComparer.Instance.Equals(evidence.Root.Target.Entry.Path, target)
                ? TransferDirectoryPlanEntry.Merge(source, evidence.Root) : throw new IOException("The merge root or original tree was substituted.");
        }
        return WindowsLocalTransferDestination.Exists(target)
            ? throw new IOException("An exclusive directory target is no longer absent.")
            : TransferDirectoryPlanEntry.Copy(source, target, choice);
    }

    private void AppendChildren(TransferDirectoryPlanEntry parent, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (parent.Source.Kind != DirectoryEntryKind.Directory || parent is TransferDirectoryPlanEntry.RetainedEntry)
        {
            return;
        }
        TransferDirectorySnapshot directory = _source.FindDirectory(parent.Source.Entry.Path) ?? throw new IOException("The original directory is absent.");
        _reservations.ReserveChildren(directory, parent);
        Dictionary<FileSystemPath, TransferDirectoryEntry> targets = IndexTargets(parent);
        foreach (TransferDirectoryEntry child in directory.Children)
        {
            cancellationToken.ThrowIfCancellationRequested();
            FileSystemPath target = WindowsTransferDirectoryReservations.TargetOf(parent, child);
            if (targets.TryGetValue(target, out TransferDirectoryEntry? existing))
            {
                PlanExisting(child, existing, cancellationToken);
            }
            else
            {
                _entries.Add(TransferDirectoryPlanEntry.Copy(child, target, null));
            }
        }
    }

    private void PlanExisting(TransferDirectoryEntry source, TransferDirectoryEntry existing, CancellationToken cancellationToken)
    {
        TransferConflictChoice? choice = _resolution.Find(source.Entry.Path);
        if (choice is not null)
        {
            PlanSelected(source, existing, choice, cancellationToken);
        }
        else if (source.Kind == DirectoryEntryKind.Directory && existing.Kind == DirectoryEntryKind.Directory)
        {
            TransferDirectoryMergeEvidence? evidence = _resolution.Find(_source.Root.Entry.Path)?.Target.MergeEvidence;
            _entries.Add(TransferDirectoryPlanEntry.Merge(source, evidence?.Find(source.Entry.Path) ?? throw new IOException("A nested merge binding is absent.")));
        }
        else
        {
            RecordConflict(source, existing, cancellationToken);
        }
    }

    private void PlanSelected(TransferDirectoryEntry source, TransferDirectoryEntry existing, TransferConflictChoice choice, CancellationToken cancellationToken)
    {
        if (choice.Decision == TransferConflictDecision.KeepBoth && choice.Target.ObservedTarget != existing)
        {
            RecordConflict(source, existing, cancellationToken);
        }
        else if (choice.Decision == TransferConflictDecision.Skip)
        {
            _entries.Add(TransferDirectoryPlanEntry.Skip(source, choice));
        }
        else if (choice.Decision == TransferConflictDecision.OverwriteContents)
        {
            PlanOverwrite(source, existing, choice);
        }
        else if (choice.Decision == TransferConflictDecision.KeepBoth &&
            FileSystemPathIdentityComparer.Instance.Equals(choice.KeepBothCandidate.Parent, existing.Entry.Path.Parent) &&
            _reservations.ReserveAlternate(choice.KeepBothCandidate))
        {
            _entries.Add(TransferDirectoryPlanEntry.Copy(source, choice.KeepBothCandidate, choice));
        }
        else
        {
            RecordConflict(source, existing, cancellationToken);
        }
    }

    private void PlanOverwrite(TransferDirectoryEntry source, TransferDirectoryEntry existing, TransferConflictChoice choice)
    {
        TransferOverwriteEvidence original = choice.Target.OverwriteEvidence ?? throw new IOException("The exact overwrite consent is absent.");
        WindowsTransferDirectoryObservation.RequireEntry(existing.Entry, original.Target.Observation.Entry);
        if (existing.Entry.Path is not WindowsLocalPath target)
        {
            throw new IOException("A descendant overwrite target must remain local.");
        }
        using WindowsOverwritePairLease pair = WindowsOverwritePairLease.Open(Snapshot(source), target, _driveBoundary);
        pair.Revalidate(original);
        _entries.Add(TransferDirectoryPlanEntry.Overwrite(source, choice));
    }

    private void RecordConflict(TransferDirectoryEntry source, TransferDirectoryEntry existing, CancellationToken cancellationToken)
    {
        FileSystemPath target = existing.Entry.Path;
        FileSystemPath candidate = _reservations.Allocate(source, target, cancellationToken);
        FileEntrySnapshot snapshot = Snapshot(source);
        TransferOverwriteCapability overwrite = WindowsOverwriteEligibility.Inspect(snapshot, target, _driveBoundary);
        _conflicts.Add(TransferConflict.Create(snapshot, TransferConflictTarget.Create(target, overwrite, null, existing), candidate));
    }

    private static FileEntrySnapshot Snapshot(TransferDirectoryEntry source)
    {
        return FileEntrySnapshot.Create(source.Entry.Path, source.Entry.Identity, DeletionCapability.NotRequested, source.Entry.ObjectIdentity);
    }

    private Dictionary<FileSystemPath, TransferDirectoryEntry> IndexTargets(TransferDirectoryPlanEntry parent)
    {
        Dictionary<FileSystemPath, TransferDirectoryEntry> targets = new(FileSystemPathIdentityComparer.Instance);
        if (parent is TransferDirectoryPlanEntry.MergedEntry merged)
        {
            foreach (TransferDirectoryEntry child in _targets.For(merged).Children)
            {
                targets.Add(child.Entry.Path, child);
            }
        }
        return targets;
    }
}
