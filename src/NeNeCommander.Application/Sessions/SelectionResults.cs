using System;
using System.Collections.Generic;
using System.Linq;

namespace NeNeCommander.Application.Sessions;

/// <summary>An owned result snapshot for one exact query; a refused whole query has no candidates.</summary>
public sealed class SelectionResults
{
    private SelectionResults(SelectionQuery query, SelectionCandidates candidates, SelectionResultStatus status)
    {
        Query = query;
        Candidates = candidates;
        Status = status;
    }

    /// <summary>Gets the whole-query completion or explicit limit outcome.</summary>
    public SelectionResultStatus Status { get; }

    /// <summary>Gets the exact query whose work produced this snapshot.</summary>
    public SelectionQuery Query { get; }

    /// <summary>Gets captured references in rank order, without a mutable collection alias.</summary>
    public SelectionCandidates Candidates { get; }

    internal static SelectionResults Create(SelectionQuery query, IReadOnlyList<SelectionCandidate> candidates, SelectionResultStatus status)
    {
        return TryCapture(query, candidates, status)
            ?? throw new ArgumentException("A ranking cannot contain more rows than its source.", nameof(candidates));
    }

    internal static SelectionResults? TryCapture(SelectionQuery query, IReadOnlyList<SelectionCandidate> candidates, SelectionResultStatus status)
    {
        ArgumentNullException.ThrowIfNull(status);
        int maximum = status == SelectionResultStatus.Complete ? query.Source.Candidates.Count : 0;
        SelectionCandidates? captured = SelectionCandidates.CaptureWithin(candidates, maximum);
        return captured is not null
            ? new SelectionResults(query, captured, status)
            : status == SelectionResultStatus.Complete
                ? null
                : throw new ArgumentException("A refused whole query cannot contain candidates.", nameof(candidates));
    }

    internal bool Contains(SelectionCandidate candidate)
    {
        return Candidates.Any(row => ReferenceEquals(row, candidate));
    }
}
