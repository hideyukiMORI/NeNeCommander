using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Freezes original and planned batch members that no overwrite preparation may claim; it grants no filesystem authority.</summary>
public sealed record TransferArtifactReservations
{
    private readonly ImmutableHashSet<FileSystemPath> _paths;
    private readonly ImmutableHashSet<FileObjectIdentity> _objects;
    private readonly ImmutableHashSet<FileIdentity> _identities;

    private TransferArtifactReservations(ImmutableHashSet<FileSystemPath> paths,
        ImmutableHashSet<FileObjectIdentity> objects, ImmutableHashSet<FileIdentity> identities)
    {
        _paths = paths;
        _objects = objects;
        _identities = identities;
    }

    /// <summary>Gets reservations for an isolated step without an admitted batch.</summary>
    public static TransferArtifactReservations Empty { get; } = Create([]);

    /// <summary>Snapshots the complete admitted plan once, including skipped sources, future targets and preserved target members.</summary>
    public static TransferArtifactReservations Create(IReadOnlyList<TransferPlanEntry> plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ImmutableList<TransferPlanEntry> snapshot = [.. plan];
        Capture capture = new();
        foreach (TransferPlanEntry entry in snapshot)
        {
            ArgumentNullException.ThrowIfNull(entry);
            capture.Add(entry);
        }
        return capture.Freeze();
    }

    /// <summary>Reports whether a preparation candidate names an original or planned batch member.</summary>
    public bool ContainsPath(FileSystemPath path)
    {
        ArgumentNullException.ThrowIfNull(path);
        return _paths.Contains(path);
    }

    /// <summary>Rejects an artifact that claims a reserved path or any observed batch identity, independently of current-path qualification.</summary>
    public bool ContainsArtifact(TransferArtifactEntry artifact)
    {
        ArgumentNullException.ThrowIfNull(artifact);
        return _paths.Contains(artifact.Path) || _objects.Contains(artifact.ObjectIdentity) ||
            (artifact.FullIdentity is ObservedArtifactFullIdentity observed && _identities.Contains(observed.Identity));
    }

    private sealed class Capture
    {
        private readonly HashSet<FileSystemPath> _paths = new(FileSystemPathIdentityComparer.Instance);
        private readonly HashSet<FileObjectIdentity> _objects = [];
        private readonly HashSet<FileIdentity> _identities = [];

        internal TransferArtifactReservations Freeze()
        {
            return new TransferArtifactReservations(_paths.ToImmutableHashSet(FileSystemPathIdentityComparer.Instance),
                [.. _objects], [.. _identities]);
        }

        internal void Add(TransferPlanEntry entry)
        {
            _ = _paths.Add(entry.Source.Path);
            _ = _identities.Add(entry.Source.Identity);
            if (entry.Source.ObjectIdentity is FileObjectIdentity objectIdentity)
            {
                _ = _objects.Add(objectIdentity);
            }
            _ = _paths.Add(entry.Target);
            AddChoice(entry.Source.ConflictChoice);
            if (entry.Source.DirectoryWork is TransferDirectoryWork original)
            {
                AddTree(original.Source);
            }
            if (entry.DirectoryPlan is TransferDirectoryPlan plan)
            {
                AddTree(plan.Source);
                AddPlan(plan);
            }
        }

        private void AddTree(TransferSourceTree tree)
        {
            foreach (TransferDirectorySnapshot directory in tree.Directories)
            {
                AddDirectory(directory);
            }
        }

        private void AddPlan(TransferDirectoryPlan plan)
        {
            foreach (TransferDirectoryPlanEntry node in plan.Entries)
            {
                _ = _paths.Add(node.Target);
                AddChoice(node.Choice);
                if (node is TransferDirectoryPlanEntry.MergedEntry merged)
                {
                    AddDirectory(plan.TargetDirectory(merged));
                }
            }
            AddChoice(plan.RootChoice);
        }

        private void AddChoice(TransferConflictChoice? choice)
        {
            if (choice is null)
            {
                return;
            }
            _ = _paths.Add(choice.Source);
            _ = _paths.Add(choice.Target.Path);
            _ = _paths.Add(choice.KeepBothCandidate);
            if (choice.Target.ObservedTarget is TransferDirectoryEntry observed)
            {
                AddEntry(observed.Entry);
            }
            if (choice.Target.OverwriteEvidence is TransferOverwriteEvidence overwrite)
            {
                AddEntry(overwrite.Source.Observation.Entry);
                AddEntry(overwrite.Target.Observation.Entry);
            }
            if (choice.Target.MergeEvidence is TransferDirectoryMergeEvidence merge)
            {
                foreach (TransferMergeDirectory binding in merge.Directories)
                {
                    AddDirectory(binding.Target);
                }
            }
        }

        private void AddDirectory(TransferDirectorySnapshot directory)
        {
            AddEntry(directory.Entry);
            foreach (TransferDirectoryEntry entry in directory.Children)
            {
                AddEntry(entry.Entry);
            }
        }

        private void AddEntry(VerifiedEntrySnapshot entry)
        {
            _ = _paths.Add(entry.Path);
            _ = _objects.Add(entry.ObjectIdentity);
            _ = _identities.Add(entry.Identity);
        }
    }
}
