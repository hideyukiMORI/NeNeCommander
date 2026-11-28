using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Owns one complete resolved directory mapping; skipped subtrees retain their original observations only.</summary>
public sealed record TransferDirectoryPlan
{
    private readonly ImmutableDictionary<FileSystemPath, TransferDirectoryPlanEntry> _bySource;

    private TransferDirectoryPlan(
        TransferDirectoryMergeEvidence evidence,
        TransferConflictChoice rootChoice,
        ImmutableList<TransferDirectoryPlanEntry> entries,
        ImmutableDictionary<FileSystemPath, TransferDirectoryPlanEntry> bySource)
    {
        Evidence = evidence;
        RootChoice = rootChoice;
        Entries = entries;
        _bySource = bySource;
    }

    /// <summary>Gets the original complete source tree and the disclosed existing target directories.</summary>
    public TransferDirectoryMergeEvidence Evidence { get; }
    /// <summary>Gets the exact root decision that authorizes this plan.</summary>
    public TransferConflictChoice RootChoice { get; }
    /// <summary>Gets owned entries in parent-before-child execution order with the root first.</summary>
    public IReadOnlyList<TransferDirectoryPlanEntry> Entries { get; }
    /// <summary>Gets the root mapping, including a whole-root KeepBoth or Skip decision.</summary>
    public TransferDirectoryPlanEntry Root => Entries[0];

    /// <summary>Finds one executable or explicitly retained source node; skipped descendants are absent.</summary>
    public TransferDirectoryPlanEntry? Find(FileSystemPath source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return _bySource.TryGetValue(source, out TransferDirectoryPlanEntry? entry) ? entry : null;
    }

    /// <summary>Snapshots once and rejects incomplete coverage, foreign decisions, target collisions and unowned mappings.</summary>
    public static TransferDirectoryPlan Create(
        TransferDirectoryMergeEvidence evidence,
        TransferResolution resolution,
        IReadOnlyList<TransferDirectoryPlanEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        ArgumentNullException.ThrowIfNull(resolution);
        ArgumentNullException.ThrowIfNull(entries);
        ImmutableList<TransferDirectoryPlanEntry> snapshot = [.. entries];
        if (snapshot.Count == 0 || resolution.Find(evidence.Source.Root.Entry.Path) is not TransferConflictChoice rootChoice ||
            !ReferenceEquals(rootChoice.Target.MergeEvidence, evidence))
        {
            throw new ArgumentException("A directory plan requires its exact original root decision and mapping.", nameof(entries));
        }
        Dictionary<FileSystemPath, TransferDirectoryPlanEntry> index = Index(evidence.Source, snapshot);
        TransferDirectoryPlanValidation.Validate(evidence, resolution, snapshot, index);
        return new TransferDirectoryPlan(evidence, rootChoice, snapshot,
            index.ToImmutableDictionary(FileSystemPathIdentityComparer.Instance));
    }

    private static Dictionary<FileSystemPath, TransferDirectoryPlanEntry> Index(
        TransferSourceTree source, ImmutableList<TransferDirectoryPlanEntry> entries)
    {
        Dictionary<FileSystemPath, TransferDirectoryPlanEntry> index = new(FileSystemPathIdentityComparer.Instance);
        HashSet<FileSystemPath> targets = new(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectoryPlanEntry entry in entries)
        {
            ArgumentNullException.ThrowIfNull(entry);
            if (!ReferenceEquals(source.Find(entry.Source.Entry.Path), entry.Source) ||
                !HasOriginalParent(entry, source, index) || !index.TryAdd(entry.Source.Entry.Path, entry) || !targets.Add(entry.Target))
            {
                throw new ArgumentException("Plan entries must uniquely retain original sources, reserved targets and ordered selected parents.", nameof(entries));
            }
        }
        return index;
    }

    private static bool HasOriginalParent(
        TransferDirectoryPlanEntry entry,
        TransferSourceTree source,
        Dictionary<FileSystemPath, TransferDirectoryPlanEntry> index)
    {
        return index.Count == 0
            ? FileSystemPathIdentityComparer.Instance.Equals(entry.Source.Entry.Path, source.Root.Entry.Path)
            : entry.Source.Entry.Path.Parent is FileSystemPath parent && index.TryGetValue(parent, out TransferDirectoryPlanEntry? planned) &&
                planned is not TransferDirectoryPlanEntry.RetainedEntry;
    }
}
