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
        ArgumentNullException.ThrowIfNull(status);
        SelectionCandidates captured = SelectionCandidates.Capture(candidates);
        return status != SelectionResultStatus.Complete && captured.Count != 0
            ? throw new ArgumentException("A refused whole query cannot contain candidates.", nameof(candidates))
            : new SelectionResults(query, captured, status);
    }

    internal bool Contains(SelectionCandidate candidate)
    {
        return Candidates.Any(row => ReferenceEquals(row, candidate));
    }
}
