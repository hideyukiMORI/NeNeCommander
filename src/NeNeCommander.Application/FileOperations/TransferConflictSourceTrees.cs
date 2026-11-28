using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Owns each initially observed selected source tree independently of whether that root has a conflict.</summary>
internal static class TransferConflictSourceTrees
{
    internal static ImmutableList<TransferSourceTree> Snapshot(
        ImmutableList<TransferConflict> conflicts, IReadOnlyList<TransferSourceTree>? sources)
    {
        ImmutableList<TransferSourceTree> snapshot = sources is null ? FromConflicts(conflicts) : [.. sources];
        Dictionary<FileSystemPath, TransferSourceTree> index = new(FileSystemPathIdentityComparer.Instance);
        foreach (TransferSourceTree source in snapshot)
        {
            ArgumentNullException.ThrowIfNull(source);
            if (!index.TryAdd(source.Root.Entry.Path, source))
            {
                throw new ArgumentException("A conflict set cannot carry two original trees for one root.", nameof(sources));
            }
        }
        foreach (TransferConflict conflict in conflicts)
        {
            if (conflict.Target.MergeEvidence is TransferDirectoryMergeEvidence evidence &&
                (!index.TryGetValue(conflict.Source.Path, out TransferSourceTree? source) || !ReferenceEquals(source, evidence.Source)))
            {
                throw new ArgumentException("Every merge conflict must retain the same original tree carried by its set.", nameof(sources));
            }
        }
        return snapshot;
    }

    private static ImmutableList<TransferSourceTree> FromConflicts(ImmutableList<TransferConflict> conflicts)
    {
        ImmutableList<TransferSourceTree>.Builder sources = ImmutableList.CreateBuilder<TransferSourceTree>();
        HashSet<TransferSourceTree> seen = new(ReferenceEqualityComparer.Instance);
        foreach (TransferConflict conflict in conflicts)
        {
            if (conflict.Target.MergeEvidence is TransferDirectoryMergeEvidence evidence && seen.Add(evidence.Source))
            {
                sources.Add(evidence.Source);
            }
        }
        return sources.ToImmutable();
    }
}
