using System.Collections.Generic;
using System.IO;
using System.Threading;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Retains original container objects and the exact original-plus-completed membership during one planned copy.</summary>
internal sealed class WindowsDirectoryCopyAdmission
{
    private readonly TransferDirectoryPlan _plan;
    private readonly WindowsDriveBoundary _drives;
    private readonly Dictionary<FileSystemPath, TransferDirectorySnapshot> _containers = new(FileSystemPathIdentityComparer.Instance);
    private readonly Dictionary<FileSystemPath, TransferDirectoryEntry> _completed = new(FileSystemPathIdentityComparer.Instance);
    private readonly HashSet<FileSystemPath> _mutableDirectories = new(FileSystemPathIdentityComparer.Instance);

    internal WindowsDirectoryCopyAdmission(TransferDirectoryPlan plan, WindowsDriveBoundary drives)
    {
        _plan = plan;
        _drives = drives;
        foreach (TransferDirectoryPlanEntry node in plan.Entries)
        {
            if (node.Source.Kind == DirectoryEntryKind.Directory && node is not TransferDirectoryPlanEntry.RetainedEntry)
            {
                _ = _mutableDirectories.Add(node.Target);
            }
            if (node is TransferDirectoryPlanEntry.MergedEntry merged)
            {
                _containers.Add(node.Target, plan.TargetDirectory(merged));
            }
        }
    }

    internal void RequireInitial(CancellationToken cancellationToken)
    {
        WindowsTransferTreeObservation observer = new(_drives);
        observer.RevalidateSource(_plan.Source, cancellationToken);
        foreach (TransferDirectorySnapshot target in _containers.Values)
        {
            WindowsTransferDirectoryObservation.RequireMatch(target,
                WindowsTransferDirectoryObservation.Capture(Local(target.Entry.Path), _drives, cancellationToken));
        }
    }

    internal void RequireBefore(TransferDirectoryPlanEntry node, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        RequireSource(node, cancellationToken);
        for (FileSystemPath? path = node.Target; path is not null; path = path.Parent)
        {
            if (_containers.TryGetValue(path, out TransferDirectorySnapshot? original))
            {
                RequireContainer(original, cancellationToken);
            }
        }
        cancellationToken.ThrowIfCancellationRequested();
    }

    internal void Record(TransferDirectoryPlanEntry node, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (node is not (TransferDirectoryPlanEntry.NewEntry or TransferDirectoryPlanEntry.OverwriteEntry))
        {
            return;
        }
        WindowsLocalPath target = Local(node.Target);
        WindowsLocalPath parent = Local(target.Parent ?? throw new IOException("A planned target has no parent."));
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(parent, WindowsTransferLeaseAccess.Directory, _drives);
        TransferDirectoryEntry current = lease.ObserveChild(target);
        if (current.Kind != node.Source.Kind ||
            (node is TransferDirectoryPlanEntry.OverwriteEntry overwrite &&
                current.Entry.ObjectIdentity != overwrite.Choice.Target.OverwriteEvidence?.Target.Observation.Entry.ObjectIdentity))
        {
            throw new IOException("A completed target changed its planned kind.");
        }
        _completed.Add(node.Target, current);
        if (node.Source.Kind == DirectoryEntryKind.Directory)
        {
            TransferDirectorySnapshot directory = WindowsTransferDirectoryObservation.Capture(target, _drives, cancellationToken);
            WindowsTransferDirectoryObservation.RequireEntry(current.Entry, directory.Entry);
            if (directory.Children.Count != 0)
            {
                throw new IOException("An exclusively created directory acquired unplanned children.");
            }
            _containers.Add(target, directory);
        }
    }

    private void RequireSource(TransferDirectoryPlanEntry node, CancellationToken cancellationToken)
    {
        if (node.Source.Kind == DirectoryEntryKind.Directory)
        {
            TransferDirectorySnapshot original = _plan.Source.FindDirectory(node.Source.Entry.Path)
                ?? throw new IOException("The original source directory is absent.");
            WindowsTransferDirectoryObservation.RequireMatch(original,
                WindowsTransferDirectoryObservation.Capture(Local(node.Source.Entry.Path), _drives, cancellationToken));
            return;
        }
        using WindowsTransferPathLease lease = WindowsTransferPathLease.Open(Local(node.Source.Entry.Path), FileAccess.Read, _drives);
        WindowsTransferDirectoryObservation.RequireEntry(node.Source.Entry, lease.Baseline);
    }

    private void RequireContainer(TransferDirectorySnapshot original, CancellationToken cancellationToken)
    {
        TransferDirectorySnapshot current = WindowsTransferDirectoryObservation.Capture(Local(original.Entry.Path), _drives, cancellationToken);
        RequireObject(original.Entry, current.Entry);
        Dictionary<FileSystemPath, TransferDirectoryEntry> expected = new(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectoryEntry child in original.Children)
        {
            expected.Add(child.Entry.Path, child);
        }
        foreach (TransferDirectoryEntry completed in _completed.Values)
        {
            if (FileSystemPathIdentityComparer.Instance.Equals(completed.Entry.Path.Parent, original.Entry.Path))
            {
                expected[completed.Entry.Path] = completed;
            }
        }
        RequireMembership(current, expected);
    }

    private void RequireMembership(TransferDirectorySnapshot current, Dictionary<FileSystemPath, TransferDirectoryEntry> expected)
    {
        if (current.Children.Count != expected.Count)
        {
            throw new IOException("A planned target container acquired an unrecorded membership change.");
        }
        foreach (TransferDirectoryEntry child in current.Children)
        {
            if (!expected.TryGetValue(child.Entry.Path, out TransferDirectoryEntry? original) || child.Kind != original.Kind)
            {
                throw new IOException("A planned target child changed its name or kind.");
            }
            if (_mutableDirectories.Contains(child.Entry.Path))
            {
                RequireObject(original.Entry, child.Entry);
            }
            else
            {
                WindowsTransferDirectoryObservation.RequireEntry(original.Entry, child.Entry);
            }
        }
    }

    private static void RequireObject(VerifiedEntrySnapshot original, VerifiedEntrySnapshot current)
    {
        if (!FileSystemPathIdentityComparer.Instance.Equals(original.Path, current.Path) || original.ObjectIdentity != current.ObjectIdentity)
        {
            throw new IOException("An admitted target container was replaced.");
        }
    }

    private static WindowsLocalPath Local(FileSystemPath path)
    {
        return path as WindowsLocalPath ?? throw new IOException("Planned copy requires a local path.");
    }
}
