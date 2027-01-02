using System;
using System.Collections.Generic;
using System.Linq;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Sessions;

/// <summary>An immutable batch, ranked window or explicit refusal.</summary>
public sealed class DescendantListing
{
    private DescendantListing(SelectionResultStatus status, SelectionCandidates candidates)
    {
        Status = status;
        Candidates = candidates;
    }

    /// <summary>Gets the complete or refused source status.</summary>
    public SelectionResultStatus Status { get; }
    /// <summary>Gets only completed candidates in relative path order.</summary>
    public SelectionCandidates Candidates { get; }

    /// <summary>Creates a refusal without retaining any partial rows.</summary>
    public static DescendantListing Refused(SelectionResultStatus status)
    {
        ArgumentNullException.ThrowIfNull(status);
        return status == SelectionResultStatus.Complete
            ? throw new ArgumentException("A refusal requires a reason.", nameof(status))
            : new DescendantListing(status, SelectionCandidates.Capture([]));
    }

    internal static DescendantListing Ranked(IEnumerable<DescendantEntry> entries)
    {
        IEnumerable<SelectionCandidate> rows = entries.Select((entry, index) => new DescendantSelectionCandidate(index, entry));
        return new DescendantListing(SelectionResultStatus.Complete, SelectionCandidates.Capture(rows));
    }

    /// <summary>Bounds and sorts one root's entries before assigning stable ordinals.</summary>
    public static DescendantListing Capture(WindowsLocalPath root, IReadOnlyList<DescendantEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(entries);
        Dictionary<FileSystemPath, DescendantEntry> paths = new(FileSystemPathIdentityComparer.Instance);
        DescendantEntry? first = null;
        int remaining = MaximumUnits;
        foreach (DescendantEntry entry in entries)
        {
            if (paths.Count == MaximumCount || entry.RelativePath.Length > remaining)
            {
                return Refused(SelectionResultStatus.TraversalLimit);
            }
            first ??= entry;
            if (entry.Root != root || first.RootIdentity != entry.RootIdentity || !paths.TryAdd(entry.Path, entry))
            {
                return Refused(SelectionResultStatus.TraversalFailed);
            }
            remaining -= entry.RelativePath.Length;
        }
        IEnumerable<SelectionCandidate> rows = paths.Values.OrderBy(entry => entry.RelativePath, StringComparer.Ordinal)
            .Select((entry, index) => new DescendantSelectionCandidate(index, entry));
        return new DescendantListing(SelectionResultStatus.Complete, SelectionCandidates.Capture(rows));
    }

    /// <summary>Maximum candidates in one snapshot, independent of traversal size.</summary>
    public const int MaximumCount = 10000;
    /// <summary>Maximum retained relative path units.</summary>
    public const int MaximumUnits = 4194304;

}
