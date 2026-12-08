using System.Collections.Generic;
using System.IO;
using System.Threading;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Preserves approved containers and decisions while freshly disclosing only undecided conflicting children.</summary>
internal sealed class WindowsDirectoryTargetContinuation
{
    private readonly WindowsDriveBoundary _drives;
    private readonly TransferResolution _resolution;
    private readonly Dictionary<FileSystemPath, TransferDirectorySnapshot> _observed = new(FileSystemPathIdentityComparer.Instance);

    internal WindowsDirectoryTargetContinuation(WindowsDriveBoundary drives, TransferResolution resolution)
    {
        _drives = drives;
        _resolution = resolution;
    }

    internal void Capture(TransferDirectoryMergeEvidence evidence, CancellationToken cancellationToken)
    {
        foreach (TransferMergeDirectory binding in evidence.Directories)
        {
            TransferDirectorySnapshot current = Observe(binding.Target.Entry.Path, cancellationToken);
            WindowsTransferDirectoryObservation.RequireEntry(binding.Target.Entry, current.Entry);
            RequireMembership(binding, current);
            _observed.Add(binding.Source.Entry.Path, current);
        }
    }

    internal TransferDirectorySnapshot For(TransferDirectoryPlanEntry.MergedEntry directory)
    {
        return _observed[directory.Source.Entry.Path];
    }

    internal void RequireUnchanged(CancellationToken cancellationToken)
    {
        foreach (TransferDirectorySnapshot current in _observed.Values)
        {
            WindowsTransferDirectoryObservation.RequireMatch(current, Observe(current.Entry.Path, cancellationToken));
        }
    }

    private void RequireMembership(TransferMergeDirectory binding, TransferDirectorySnapshot current)
    {
        if (binding.Target.Children.Count != current.Children.Count)
        {
            throw new IOException("The approved target directory membership changed.");
        }
        Dictionary<FileSystemPath, TransferDirectoryEntry> children = new(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectoryEntry child in current.Children)
        {
            children.Add(child.Entry.Path, child);
        }
        foreach (TransferDirectoryEntry original in binding.Target.Children)
        {
            if (!children.TryGetValue(original.Entry.Path, out TransferDirectoryEntry? child) || original.Kind != child.Kind)
            {
                throw new IOException("An approved target member changed its path or kind.");
            }
            TransferDirectoryEntry expected = Expected(binding, original, child);
            WindowsTransferDirectoryObservation.RequireEntry(expected.Entry, child.Entry);
        }
    }

    private TransferDirectoryEntry Expected(
        TransferMergeDirectory binding, TransferDirectoryEntry original, TransferDirectoryEntry current)
    {
        foreach (TransferDirectoryEntry source in binding.Source.Children)
        {
            if (binding.TargetOf(source) is PathParseSuccess target && FileSystemPathIdentityComparer.Instance.Equals(target.Path, original.Entry.Path))
            {
                return source.Kind == DirectoryEntryKind.Directory && original.Kind == DirectoryEntryKind.Directory
                    ? original : ExpectedConflict(source, original, current);
            }
        }
        return original;
    }

    private TransferDirectoryEntry ExpectedConflict(
        TransferDirectoryEntry source, TransferDirectoryEntry original, TransferDirectoryEntry current)
    {
        TransferConflictChoice? choice = _resolution.Find(source.Entry.Path);
        return choice is null || choice.Decision == TransferConflictDecision.KeepBoth
            ? current : choice.Target.ObservedTarget ?? original;
    }

    private TransferDirectorySnapshot Observe(FileSystemPath path, CancellationToken cancellationToken)
    {
        return path is WindowsLocalPath local
            ? WindowsTransferDirectoryObservation.Capture(local, _drives, cancellationToken)
            : throw new IOException("An approved target container must remain Windows local.");
    }
}
