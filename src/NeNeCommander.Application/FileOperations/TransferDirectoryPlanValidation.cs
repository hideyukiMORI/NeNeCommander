using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using NeNeCommander.Application.Directories;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Validates complete original membership and decision ownership at the single directory-plan factory.</summary>
internal sealed class TransferDirectoryPlanValidation
{
    private readonly TransferDirectoryMergeEvidence _evidence;
    private readonly TransferResolution _resolution;
    private readonly Dictionary<FileSystemPath, TransferDirectoryPlanEntry> _index;

    private TransferDirectoryPlanValidation(
        TransferDirectoryMergeEvidence evidence,
        TransferResolution resolution,
        Dictionary<FileSystemPath, TransferDirectoryPlanEntry> index)
    {
        _evidence = evidence;
        _resolution = resolution;
        _index = index;
    }
    internal static void Validate(
        TransferDirectoryMergeEvidence evidence,
        TransferResolution resolution,
        ImmutableList<TransferDirectoryPlanEntry> entries,
        Dictionary<FileSystemPath, TransferDirectoryPlanEntry> index)
    {
        new TransferDirectoryPlanValidation(evidence, resolution, index).ValidateEntries(entries);
    }

    private void ValidateEntries(ImmutableList<TransferDirectoryPlanEntry> entries)
    {
        ValidateRoot(entries[0]);
        foreach (TransferDirectoryPlanEntry parent in entries)
        {
            if (parent.Source.Kind == DirectoryEntryKind.Directory && parent is not TransferDirectoryPlanEntry.RetainedEntry)
            {
                ValidateChildren(parent);
            }
        }
    }

    private void ValidateRoot(TransferDirectoryPlanEntry root)
    {
        TransferConflictChoice? choice = _resolution.Find(root.Source.Entry.Path);
        bool valid = root switch
        {
            TransferDirectoryPlanEntry.MergedEntry merged => choice?.Decision == TransferConflictDecision.MergeContents &&
                ReferenceEquals(merged.Binding, _evidence.Root),
            TransferDirectoryPlanEntry.NewEntry copied => choice?.Decision == TransferConflictDecision.KeepBoth &&
                ReferenceEquals(copied.Choice, choice) && SameParent(copied.Target, _evidence.Root.Target.Entry.Path) &&
                !FileSystemPathIdentityComparer.Instance.Equals(copied.Target, _evidence.Root.Target.Entry.Path),
            TransferDirectoryPlanEntry.RetainedEntry retained => choice?.Decision == TransferConflictDecision.Skip &&
                ReferenceEquals(retained.Choice, choice),
            _ => false,
        };
        if (!valid)
        {
            throw new ArgumentException("The root plan does not implement its exact original directory decision.", nameof(root));
        }
    }

    private void ValidateChildren(TransferDirectoryPlanEntry parent)
    {
        TransferDirectorySnapshot source = _evidence.Source.FindDirectory(parent.Source.Entry.Path) ??
            throw new ArgumentException("A planned directory requires complete original membership.", nameof(parent));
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
                ? choice is null && existing.Kind == DirectoryEntryKind.Directory && ReferenceEquals(merged.Binding, _evidence.Find(child.Source.Entry.Path))
                : MatchesConflict(child, choice, ordinary) && MatchesExistingChild(child, existing, targets);
        if (!valid)
        {
            throw new ArgumentException("A descendant mapping must retain its original parent, selected decision and exclusive target reservation.", nameof(child));
        }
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
        return entry switch
        {
            TransferDirectoryPlanEntry.NewEntry => SameParent(entry.Target, existing.Entry.Path) && !targets.ContainsKey(entry.Target),
            TransferDirectoryPlanEntry.OverwriteEntry => existing.Kind == DirectoryEntryKind.File,
            TransferDirectoryPlanEntry.RetainedEntry => true,
            _ => false,
        };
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
