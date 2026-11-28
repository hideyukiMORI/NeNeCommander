using System.Collections.Generic;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Admits only ordered original roots and disclosed descendants under their exact selected merge parents.</summary>
internal sealed class TransferConflictSetValidation
{
    private readonly IReadOnlyList<FileEntrySnapshot> _sources;
    private readonly FileSystemPath _destination;
    private readonly TransferResolution _resolution;
    private readonly Dictionary<FileSystemPath, int> _owners = new(FileSystemPathIdentityComparer.Instance);

    private TransferConflictSetValidation(
        IReadOnlyList<FileEntrySnapshot> sources, FileSystemPath destination, TransferResolution resolution)
    {
        _sources = sources;
        _destination = destination;
        _resolution = resolution;
    }

    internal static bool IsValid(
        ConflictSet conflicts,
        IReadOnlyList<FileEntrySnapshot> sources,
        FileSystemPath destination,
        TransferResolution resolution)
    {
        return new TransferConflictSetValidation(sources, destination, resolution).Matches(conflicts);
    }

    private bool Matches(ConflictSet conflicts)
    {
        if (!IndexSources() || !MatchesTrees(conflicts.SourceTrees))
        {
            return false;
        }
        HashSet<FileSystemPath> seen = new(FileSystemPathIdentityComparer.Instance);
        int previousOwner = -1;
        foreach (TransferConflict conflict in conflicts.Conflicts)
        {
            if (!_owners.TryGetValue(conflict.Source.Path, out int owner) || owner < previousOwner ||
                !seen.Add(conflict.Source.Path) || !MatchesSource(_sources[owner], conflict))
            {
                return false;
            }
            previousOwner = owner;
        }
        return true;
    }

    private bool MatchesTrees(IReadOnlyList<TransferSourceTree> trees)
    {
        foreach (TransferSourceTree tree in trees)
        {
            if (!_owners.TryGetValue(tree.Root.Entry.Path, out int owner))
            {
                return false;
            }
            FileEntrySnapshot root = _sources[owner];
            if (!FileSystemPathIdentityComparer.Instance.Equals(root.Path, tree.Root.Entry.Path) || root.Identity != tree.Root.Entry.Identity ||
                (root.DirectoryWork is TransferDirectoryWork.ObservedDirectory original
                    ? !ReferenceEquals(original.Source, tree) : root.DirectoryWork is not null || _resolution.Choices.Count != 0))
            {
                return false;
            }
        }
        return true;
    }

    private bool IndexSources()
    {
        for (int index = 0; index < _sources.Count; index++)
        {
            FileEntrySnapshot source = _sources[index];
            if (!_owners.TryAdd(source.Path, index) || !IndexDescendants(source.DirectoryWork, index))
            {
                return false;
            }
        }
        return true;
    }

    private bool IndexDescendants(TransferDirectoryWork? work, int owner)
    {
        if (work is null)
        {
            return true;
        }
        if (work is not TransferDirectoryWork.ObservedDirectory original)
        {
            return false;
        }
        foreach (TransferDirectorySnapshot directory in original.Source.Directories)
        {
            foreach (TransferDirectoryEntry child in directory.Children)
            {
                if (!_owners.TryAdd(child.Entry.Path, owner))
                {
                    return false;
                }
            }
        }
        return true;
    }

    private bool MatchesSource(FileEntrySnapshot source, TransferConflict conflict)
    {
        return FileSystemPathIdentityComparer.Instance.Equals(source.Path, conflict.Source.Path)
            ? MatchesRoot(source, conflict)
            : MatchesDescendant(source, conflict);
    }

    private bool MatchesRoot(FileEntrySnapshot source, TransferConflict conflict)
    {
        return source.ConflictChoice?.Decision != TransferConflictDecision.MergeContents &&
            TransferPreflightValidation.MatchesSnapshot(source, conflict.Source) && MatchesCandidate(conflict, _destination) &&
            (conflict.Target.MergeEvidence is not TransferDirectoryMergeEvidence evidence ||
                (source.DirectoryWork is TransferDirectoryWork.ObservedDirectory original
                    ? ReferenceEquals(original.Source, evidence.Source)
                    : _resolution.Choices.Count == 0));
    }

    private static bool MatchesDescendant(FileEntrySnapshot root, TransferConflict conflict)
    {
        if (root.ConflictChoice?.Decision != TransferConflictDecision.MergeContents ||
            root.DirectoryWork is not TransferDirectoryWork.ObservedDirectory original ||
            root.ConflictChoice.Target.MergeEvidence is not TransferDirectoryMergeEvidence evidence ||
            !ReferenceEquals(original.Source, evidence.Source))
        {
            return false;
        }
        TransferDirectoryEntry? source = original.Source.Find(conflict.Source.Path);
        TransferConflictChoice? previous = original.Resolution.Find(conflict.Source.Path);
        return source is not null && MatchesOriginalEntry(source, conflict.Source) &&
            conflict.Target.MergeEvidence is null &&
            (previous is null || previous.Decision == TransferConflictDecision.KeepBoth) &&
            HasSelectedAncestors(source.Entry.Path.Parent, original, evidence) && MatchesMapping(source, conflict, evidence);
    }

    private static bool MatchesOriginalEntry(TransferDirectoryEntry expected, FileEntrySnapshot actual)
    {
        return expected.Entry.Identity == actual.Identity && actual.DeletionCapability == DeletionCapability.NotRequested &&
            actual.TransferTarget is null && actual.ConflictChoice is null && actual.DirectoryWork is null;
    }

    private static bool HasSelectedAncestors(
        FileSystemPath? parent,
        TransferDirectoryWork.ObservedDirectory original,
        TransferDirectoryMergeEvidence evidence)
    {
        for (FileSystemPath? current = parent; current is not null; current = current.Parent)
        {
            if (FileSystemPathIdentityComparer.Instance.Equals(current, original.Source.Root.Entry.Path))
            {
                return true;
            }
            if (evidence.Find(current) is null || original.Resolution.Find(current) is not null)
            {
                return false;
            }
        }
        return false;
    }

    private static bool MatchesMapping(
        TransferDirectoryEntry source, TransferConflict conflict, TransferDirectoryMergeEvidence evidence)
    {
        return source.Entry.Path.Parent is FileSystemPath parent && evidence.Find(parent) is TransferMergeDirectory binding &&
            binding.TargetOf(source) is PathParseSuccess target && FileSystemPathIdentityComparer.Instance.Equals(target.Path, conflict.ExistingTarget) &&
            MatchesCandidate(conflict, binding.Target.Entry.Path);
    }

    private static bool MatchesCandidate(TransferConflict conflict, FileSystemPath parent)
    {
        return conflict.ExistingTarget.Parent is FileSystemPath existingParent &&
            FileSystemPathIdentityComparer.Instance.Equals(existingParent, parent) &&
            conflict.KeepBothCandidate.Parent is FileSystemPath alternateParent &&
            FileSystemPathIdentityComparer.Instance.Equals(alternateParent, parent) &&
            !FileSystemPathIdentityComparer.Instance.Equals(conflict.ExistingTarget, conflict.KeepBothCandidate);
    }
}
