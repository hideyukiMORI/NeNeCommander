using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Derives exact target membership from original containers and separately disclosed child choices.</summary>
internal static class TransferDirectoryTargetSnapshots
{
    internal static ImmutableDictionary<FileSystemPath, TransferDirectorySnapshot> Create(
        IReadOnlyList<TransferDirectoryPlanEntry> entries, IReadOnlyDictionary<FileSystemPath, TransferDirectoryPlanEntry> bySource)
    {
        ImmutableDictionary<FileSystemPath, TransferDirectorySnapshot>.Builder targets =
            ImmutableDictionary.CreateBuilder<FileSystemPath, TransferDirectorySnapshot>(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectoryPlanEntry node in entries)
        {
            if (node is TransferDirectoryPlanEntry.MergedEntry merged)
            {
                targets.Add(node.Source.Entry.Path, FromBinding(merged.Binding, bySource));
            }
        }
        return targets.ToImmutable();
    }

    private static TransferDirectorySnapshot FromBinding(
        TransferMergeDirectory binding, IReadOnlyDictionary<FileSystemPath, TransferDirectoryPlanEntry> bySource)
    {
        Dictionary<FileSystemPath, TransferDirectoryEntry> children = new(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectoryEntry child in binding.Target.Children)
        {
            children.Add(child.Entry.Path, child);
        }
        foreach (TransferDirectoryEntry source in binding.Source.Children)
        {
            TransferDirectoryPlanEntry node = bySource[source.Entry.Path];
            if (node.Choice?.Target.ObservedTarget is TransferDirectoryEntry disclosed)
            {
                if (!children.TryGetValue(disclosed.Entry.Path, out TransferDirectoryEntry? original) || original.Kind != disclosed.Kind)
                {
                    throw new ArgumentException("A child choice cannot replace original target membership or kind.", nameof(bySource));
                }
                children[disclosed.Entry.Path] = disclosed;
            }
        }
        return TransferDirectorySnapshot.Create(binding.Target.Entry, [.. children.Values]);
    }
}
