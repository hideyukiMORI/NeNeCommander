using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Owns one complete resolved directory mapping; skipped subtrees retain their original observations only.</summary>
public sealed record TransferDirectoryPlan
{
    private readonly ImmutableDictionary<FileSystemPath, TransferDirectoryPlanEntry> _bySource;
    private readonly ImmutableHashSet<FileSystemPath> _retainedSources;
    private readonly ImmutableDictionary<FileSystemPath, TransferDirectorySnapshot> _targets;

    private TransferDirectoryPlan(
        TransferSourceTree source,
        TransferConflictChoice? rootChoice,
        ImmutableList<TransferDirectoryPlanEntry> entries,
        ImmutableDictionary<FileSystemPath, TransferDirectoryPlanEntry> bySource)
    {
        Source = source;
        RootChoice = rootChoice;
        Entries = entries;
        _bySource = bySource;
        _retainedSources = RetainedSources(entries, bySource);
        _targets = TransferDirectoryTargetSnapshots.Create(entries, bySource);
    }

    /// <summary>Gets the original complete source tree, including retained descendants.</summary>
    public TransferSourceTree Source { get; }
    /// <summary>Gets original merge target bindings, or absence for an exclusive new-tree transfer.</summary>
    public TransferDirectoryMergeEvidence? Evidence => RootChoice?.Target.MergeEvidence;
    /// <summary>Gets the exact root decision, or absence when the entire target is new and unconflicted.</summary>
    public TransferConflictChoice? RootChoice { get; }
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

    /// <summary>Reports whether a skipped original member requires this exact source node to remain after a selective move.</summary>
    public bool RetainsSource(TransferDirectoryPlanEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return !ReferenceEquals(Find(entry.Source.Entry.Path), entry)
            ? throw new ArgumentException("Source retention requires an exact node from this plan.", nameof(entry))
            : _retainedSources.Contains(entry.Source.Entry.Path);
    }

    /// <summary>Gets exact planned target membership while preserving the original full container identity.</summary>
    public TransferDirectorySnapshot TargetDirectory(TransferDirectoryPlanEntry.MergedEntry directory)
    {
        ArgumentNullException.ThrowIfNull(directory);
        return ReferenceEquals(Find(directory.Source.Entry.Path), directory)
            ? _targets[directory.Source.Entry.Path]
            : throw new ArgumentException("Target membership requires an exact merged node from this plan.", nameof(directory));
    }

    private static ImmutableHashSet<FileSystemPath> RetainedSources(
        IReadOnlyList<TransferDirectoryPlanEntry> entries, ImmutableDictionary<FileSystemPath, TransferDirectoryPlanEntry> index)
    {
        ImmutableHashSet<FileSystemPath>.Builder retained = ImmutableHashSet.CreateBuilder(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectoryPlanEntry entry in entries)
        {
            if (entry is TransferDirectoryPlanEntry.RetainedEntry)
            {
                for (FileSystemPath? path = entry.Source.Entry.Path; path is not null && index.ContainsKey(path); path = path.Parent)
                {
                    _ = retained.Add(path);
                }
            }
        }
        return retained.ToImmutable();
    }

    /// <summary>Snapshots once and rejects incomplete coverage, foreign decisions, target collisions and unowned mappings.</summary>
    public static TransferDirectoryPlan Create(
        TransferSourceTree source,
        TransferResolution resolution,
        IReadOnlyList<TransferDirectoryPlanEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(resolution);
        ArgumentNullException.ThrowIfNull(entries);
        ImmutableList<TransferDirectoryPlanEntry> snapshot = [.. entries];
        TransferConflictChoice? rootChoice = resolution.Find(source.Root.Entry.Path);
        if (snapshot.Count == 0 ||
            (rootChoice?.Target.MergeEvidence is TransferDirectoryMergeEvidence evidence && !ReferenceEquals(evidence.Source, source)))
        {
            throw new ArgumentException("A directory plan requires its exact original root decision and mapping.", nameof(entries));
        }
        Dictionary<FileSystemPath, TransferDirectoryPlanEntry> index = Index(source, snapshot);
        TransferDirectoryPlanValidation.Validate(source, resolution, snapshot, index);
        return new TransferDirectoryPlan(source, rootChoice, snapshot,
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
