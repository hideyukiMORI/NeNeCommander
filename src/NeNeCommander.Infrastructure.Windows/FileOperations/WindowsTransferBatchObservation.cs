using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Observes all selected roots before questions and retains complete original trees for qualified merge batches.</summary>
internal sealed class WindowsTransferBatchObservation
{
    private readonly IReadOnlyList<FileEntrySnapshot> _sources;
    private readonly WindowsLocalPath _destination;
    private readonly WindowsDriveBoundary _drives;
    private readonly Dictionary<FileSystemPath, FileSystemInfo> _entries = new(FileSystemPathIdentityComparer.Instance);
    private readonly Dictionary<FileSystemPath, WindowsLocalPath> _targets = new(FileSystemPathIdentityComparer.Instance);
    private readonly Dictionary<FileSystemPath, TransferSourceTree> _trees = new(FileSystemPathIdentityComparer.Instance);
    private readonly Dictionary<FileSystemPath, TransferDirectoryMergeEvidence> _merges = new(FileSystemPathIdentityComparer.Instance);
    private readonly WindowsTransferBatchIdentity _identity = new();

    internal WindowsTransferBatchObservation(IReadOnlyList<FileEntrySnapshot> sources, WindowsLocalPath destination, WindowsDriveBoundary drives)
    {
        _sources = sources;
        _destination = destination;
        _drives = drives;
    }

    internal bool HasCompleteSources => _trees.Count != 0;
    internal IReadOnlyList<TransferSourceTree> SourceTrees => [.. _trees.Values];
    internal FileSystemInfo Entry(FileEntrySnapshot source)
    {
        return _entries[source.Path];
    }
    internal WindowsLocalPath Target(FileEntrySnapshot source)
    {
        return _targets[source.Path];
    }
    internal TransferDirectoryMergeEvidence? Merge(FileEntrySnapshot source)
    {
        return _merges.TryGetValue(source.Path, out TransferDirectoryMergeEvidence? evidence) ? evidence : null;
    }

    internal FileOperationFailureKind? Capture(CancellationToken cancellationToken)
    {
        foreach (FileEntrySnapshot source in _sources)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (CaptureRoot(source) is FileOperationFailureKind failure)
            {
                return failure;
            }
            CaptureOriginalTree(source, cancellationToken);
            CaptureMerge(source, cancellationToken);
        }
        if (_trees.Count != 0)
        {
            CaptureCompleteBatch(cancellationToken);
        }
        return null;
    }

    private FileOperationFailureKind? CaptureRoot(FileEntrySnapshot source)
    {
        RevalidationOutcome result = WindowsLocalFileOperationAdapter.RevalidateLocal(source, _drives);
        if (result is EntryRejected rejected)
        {
            return rejected.Failure;
        }
        FileSystemInfo entry = ((EntryMatched)result).Entry;
        if (ProviderPathContainment.Evaluate(source.Path, _destination) is ContainedPath)
        {
            return FileOperationFailureKind.Conflict;
        }
        if (entry.Name.Length > 255 || _destination.Child(entry.Name) is not PathParseSuccess { Path: WindowsLocalPath target } ||
            !_entries.TryAdd(source.Path, entry))
        {
            return FileOperationFailureKind.ProviderUnavailable;
        }
        _targets.Add(source.Path, target);
        return null;
    }

    private void CaptureOriginalTree(FileEntrySnapshot source, CancellationToken cancellationToken)
    {
        if (source.DirectoryWork is TransferDirectoryWork.ObservedDirectory original)
        {
            new WindowsTransferTreeObservation(_drives).RevalidateSource(original.Source, cancellationToken);
            _trees.Add(source.Path, original.Source);
        }
        else if (source.DirectoryWork is not null)
        {
            throw new IOException("Preflight requires original observed directory work, never an already resolved plan.");
        }
    }

    private void CaptureMerge(FileEntrySnapshot source, CancellationToken cancellationToken)
    {
        if (source.ConflictChoice?.Decision == TransferConflictDecision.MergeContents)
        {
            TransferDirectoryMergeEvidence evidence = source.ConflictChoice.Target.MergeEvidence
                ?? throw new IOException("The selected merge lost its original target observation.");
            if (!_trees.TryGetValue(source.Path, out TransferSourceTree? tree) || !ReferenceEquals(tree, evidence.Source))
            {
                throw new IOException("The selected merge replaced its frozen source tree.");
            }
            _merges.Add(source.Path, evidence);
            return;
        }
        if (Entry(source) is not DirectoryInfo || source.ConflictChoice?.Decision == TransferConflictDecision.Skip || source.ConflictChoice?.Decision == TransferConflictDecision.OverwriteContents || !Directory.Exists(Target(source).CanonicalText) ||
            (!_trees.ContainsKey(source.Path) && _sources.Any(root => root.ConflictChoice is not null || root.DirectoryWork is not null)))
        {
            return;
        }
        TransferDirectoryMergeEvidence? qualified = ObserveMerge(source, cancellationToken);
        if (qualified is not null)
        {
            _trees[source.Path] = qualified.Source;
            _merges.Add(source.Path, qualified);
        }
    }

    private TransferDirectoryMergeEvidence? ObserveMerge(FileEntrySnapshot source, CancellationToken cancellationToken)
    {
        try
        {
            WindowsTransferTreeObservation observer = new(_drives);
            TransferSourceTree tree = _trees.TryGetValue(source.Path, out TransferSourceTree? original)
                ? original : observer.CaptureSource(source, cancellationToken);
            return observer.CaptureMerge(tree, Target(source), cancellationToken);
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private void CaptureCompleteBatch(CancellationToken cancellationToken)
    {
        WindowsTransferBatchIdentity.RequireSeparateRoots(_sources, _destination);
        using WindowsTransferPathLease destination = WindowsTransferPathLease.Open(_destination, WindowsTransferLeaseAccess.Directory, _drives);
        foreach (FileEntrySnapshot source in _sources)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (Entry(source) is DirectoryInfo)
            {
                TransferSourceTree tree = _trees.TryGetValue(source.Path, out TransferSourceTree? original)
                    ? original : new WindowsTransferTreeObservation(_drives).CaptureSource(source, cancellationToken);
                _trees[source.Path] = tree;
                _identity.AddSource(tree);
            }
            else
            {
                RequireFileSource(source);
            }
        }
        destination.Revalidate();
    }

    internal void RequireFinal(IReadOnlyList<TransferPlanEntry> plan, IReadOnlyList<TransferConflict> conflicts, CancellationToken cancellationToken)
    {
        if (_trees.Count == 0)
        {
            return;
        }
        WindowsTransferTreeObservation observer = new(_drives);
        foreach (TransferSourceTree source in _trees.Values)
        {
            observer.RevalidateSource(source, cancellationToken);
        }
        foreach (FileEntrySnapshot source in _sources)
        {
            if (!_trees.ContainsKey(source.Path))
            {
                RequireFileSource(source);
            }
            RequireCurrentTarget(Target(source), cancellationToken);
        }
        foreach (TransferDirectoryMergeEvidence evidence in _merges.Values)
        {
            foreach (TransferMergeDirectory binding in evidence.Directories)
            {
                _identity.RequireTarget(binding.Target);
            }
        }
        RequireSelectedTargets(plan, conflicts, cancellationToken);
    }

    private void RequireSelectedTargets(IReadOnlyList<TransferPlanEntry> plan, IReadOnlyList<TransferConflict> conflicts, CancellationToken cancellationToken)
    {
        foreach (TransferPlanEntry entry in plan)
        {
            if (entry.DirectoryPlan is TransferDirectoryPlan directory)
            {
                foreach (TransferDirectoryPlanEntry.MergedEntry merged in directory.Entries.OfType<TransferDirectoryPlanEntry.MergedEntry>())
                {
                    TransferDirectorySnapshot target = directory.TargetDirectory(merged);
                    WindowsTransferDirectoryObservation.RequireMatch(target,
                        WindowsTransferDirectoryObservation.Capture((WindowsLocalPath)target.Entry.Path, _drives, cancellationToken));
                    _identity.RequireTarget(target);
                }
            }
        }
        RequireDisclosedTargets(conflicts, cancellationToken);
    }

    private void RequireDisclosedTargets(IReadOnlyList<TransferConflict> conflicts, CancellationToken cancellationToken)
    {
        foreach (TransferConflict conflict in conflicts)
        {
            if (conflict.Target.MergeEvidence is TransferDirectoryMergeEvidence evidence)
            {
                new WindowsTransferTreeObservation(_drives).RevalidateTargets(evidence, cancellationToken);
            }
            if (conflict.Target.ObservedTarget is TransferDirectoryEntry observed)
            {
                using WindowsTransferPathLease parent = WindowsTransferPathLease.Open(conflict.ExistingTarget.Parent as WindowsLocalPath ?? throw new IOException("A disclosed conflict lost its local parent."),
                    WindowsTransferLeaseAccess.Directory, _drives);
                TransferDirectoryEntry current = parent.ObserveChild((WindowsLocalPath)conflict.ExistingTarget);
                WindowsTransferDirectoryObservation.RequireEntry(observed.Entry, current.Entry);
                _identity.RequireTarget(observed.Entry);
            }
        }
    }

    private void RequireFileSource(FileEntrySnapshot source)
    {
        using WindowsTransferPathLease file = WindowsTransferPathLease.Open((WindowsLocalPath)source.Path, FileAccess.Read, _drives);
        if (file.Baseline.Identity != source.Identity)
        {
            throw new IOException("A selected source changed during complete batch observation.");
        }
        _identity.AddSource(file.Baseline);
    }

    private void RequireCurrentTarget(WindowsLocalPath target, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (WindowsLocalTransferDestination.Exists(target))
        {
            using WindowsTransferPathLease parent = WindowsTransferPathLease.Open(_destination, WindowsTransferLeaseAccess.Directory, _drives);
            _identity.RequireTarget(parent.ObserveChild(target).Entry);
        }
    }
}
