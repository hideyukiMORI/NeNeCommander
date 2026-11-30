using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using NeNeCommander.Application.Directories;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Validates complete original membership and decision ownership at the single directory-plan factory.</summary>
internal sealed class TransferDirectoryPlanValidation
{
    private readonly TransferSourceTree _source;
    private readonly TransferResolution _resolution;
    private readonly Dictionary<FileSystemPath, TransferDirectoryPlanEntry> _index;

    private TransferDirectoryPlanValidation(
        TransferSourceTree source,
        TransferResolution resolution,
        Dictionary<FileSystemPath, TransferDirectoryPlanEntry> index)
    {
        _source = source;
        _resolution = resolution;
        _index = index;
    }
    internal static void Validate(
        TransferSourceTree source,
        TransferResolution resolution,
        ImmutableList<TransferDirectoryPlanEntry> entries,
        Dictionary<FileSystemPath, TransferDirectoryPlanEntry> index)
    {
        new TransferDirectoryPlanValidation(source, resolution, index).ValidateEntries(entries);
    }

    private void ValidateEntries(ImmutableList<TransferDirectoryPlanEntry> entries)
    {
        ValidateRoot(entries[0]);
        foreach (TransferDirectoryPlanEntry parent in entries.Where(parent => parent.Source.Kind == DirectoryEntryKind.Directory && parent is not TransferDirectoryPlanEntry.RetainedEntry))
        {
            ValidateChildren(parent);
        }
    }

    private void ValidateRoot(TransferDirectoryPlanEntry root)
    {
        TransferConflictChoice? choice = _resolution.Find(root.Source.Entry.Path);
        // The original root is a directory; the file-only overwrite factory cannot produce this node.
        bool valid = root is TransferDirectoryPlanEntry.MergedEntry merged
            ? choice is not null && choice.Target.MergeEvidence is TransferDirectoryMergeEvidence evidence &&
                ReferenceEquals(merged.Binding, evidence.Root) && choice.Decision == TransferConflictDecision.MergeContents
            : root is TransferDirectoryPlanEntry.NewEntry copied
                ? MatchesNewRoot(copied, choice)
                : choice?.Decision == TransferConflictDecision.Skip &&
                    ReferenceEquals(((TransferDirectoryPlanEntry.RetainedEntry)root).Choice, choice);
        if (!valid)
        {
            throw new ArgumentException("The root plan does not implement its exact original directory decision.", nameof(root));
        }
    }

    private static bool MatchesNewRoot(TransferDirectoryPlanEntry.NewEntry root, TransferConflictChoice? choice)
    {
        return choice is null
            ? root.Choice is null
            : choice.Decision == TransferConflictDecision.KeepBoth && ReferenceEquals(root.Choice, choice) &&
                SameParent(root.Target, choice.Target.Path) && !FileSystemPathIdentityComparer.Instance.Equals(root.Target, choice.Target.Path);
    }

    private void ValidateChildren(TransferDirectoryPlanEntry parent)
    {
        TransferDirectorySnapshot source = _source.DirectoryAt(parent.Source.Entry.Path);
        Dictionary<FileSystemPath, TransferDirectoryEntry> targets = TargetChildren(parent);
        foreach (TransferDirectoryEntry child in source.Children)
        {
            if (!_index.TryGetValue(child.Entry.Path, out TransferDirectoryPlanEntry? planned))
            {
                throw new ArgumentException("Every original child needs a selected or explicitly retained plan node.", nameof(parent));
            }
            ValidateChild(parent, planned, targets);
        }
    }

    private static Dictionary<FileSystemPath, TransferDirectoryEntry> TargetChildren(TransferDirectoryPlanEntry parent)
    {
        Dictionary<FileSystemPath, TransferDirectoryEntry> targets = new(FileSystemPathIdentityComparer.Instance);
        if (parent is TransferDirectoryPlanEntry.MergedEntry merged)
        {
            foreach (TransferDirectoryEntry child in merged.Binding.Target.Children)
            {
                targets.Add(child.Entry.Path, child);
            }
        }
        return targets;
    }

    private void ValidateChild(
        TransferDirectoryPlanEntry parent,
        TransferDirectoryPlanEntry child,
        Dictionary<FileSystemPath, TransferDirectoryEntry> targets)
    {
        FileSystemPath ordinary = OrdinaryTarget(parent, child.Source);
        _ = targets.TryGetValue(ordinary, out TransferDirectoryEntry? existing);
        TransferConflictChoice? choice = _resolution.Find(child.Source.Entry.Path);
        bool valid = existing is null
            ? child is TransferDirectoryPlanEntry.NewEntry && child.Choice is null && choice is null &&
                FileSystemPathIdentityComparer.Instance.Equals(child.Target, ordinary)
            : child is TransferDirectoryPlanEntry.MergedEntry merged
                ? choice is null && existing.Kind == DirectoryEntryKind.Directory && MatchesMergeBinding(merged)
                : MatchesConflict(child, choice, ordinary) && MatchesExistingChild(child, existing, targets);
        if (!valid)
        {
            throw new ArgumentException("A descendant mapping must retain its original parent, selected decision and exclusive target reservation.", nameof(child));
        }
    }

    private bool MatchesMergeBinding(TransferDirectoryPlanEntry.MergedEntry merged)
    {
        // Root admission has already established the exact merge capability.
        TransferConflictChoice? root = _resolution.Find(_source.Root.Entry.Path);
        ArgumentNullException.ThrowIfNull(root);
        TransferDirectoryMergeEvidence? evidence = root.Target.MergeEvidence;
        ArgumentNullException.ThrowIfNull(evidence);
        return ReferenceEquals(merged.Binding, evidence.Find(merged.Source.Entry.Path));
    }

    private static bool MatchesConflict(
        TransferDirectoryPlanEntry entry, TransferConflictChoice? choice, FileSystemPath ordinary)
    {
        return choice is not null && ReferenceEquals(entry.Choice, choice) &&
            choice.SourceSnapshot.Identity == entry.Source.Entry.Identity &&
            FileSystemPathIdentityComparer.Instance.Equals(choice.Source, entry.Source.Entry.Path) &&
            FileSystemPathIdentityComparer.Instance.Equals(choice.Target.Path, ordinary);
    }

    private static bool MatchesExistingChild(
        TransferDirectoryPlanEntry entry,
        TransferDirectoryEntry existing,
        Dictionary<FileSystemPath, TransferDirectoryEntry> targets)
    {
        // The closed merged case was handled by the caller; the remaining third case is retention.
        return entry is TransferDirectoryPlanEntry.NewEntry
            ? SameParent(entry.Target, existing.Entry.Path) && !targets.ContainsKey(entry.Target)
            : entry is not TransferDirectoryPlanEntry.OverwriteEntry || existing.Kind == DirectoryEntryKind.File;
    }

    private static FileSystemPath OrdinaryTarget(TransferDirectoryPlanEntry parent, TransferDirectoryEntry child)
    {
        string name = child.Entry.Path.CanonicalText[(parent.Source.Entry.Path.CanonicalText.Length + 1)..];
        return parent.Target.Child(name) is PathParseSuccess success
            ? success.Path
            : throw new ArgumentException("The exact child target cannot be represented.", nameof(child));
    }

    private static bool SameParent(FileSystemPath first, FileSystemPath second)
    {
        return first.Parent is FileSystemPath parent && FileSystemPathIdentityComparer.Instance.Equals(parent, second.Parent);
    }

}
