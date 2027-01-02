using System;
using System.Collections.Generic;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Search;
/// <summary>Owns one immutable label capture over an exact selection source for all of its query generations.</summary>
public sealed class SelectionRankingSource
{
    private SelectionRankingSource(SelectionSource source, SelectionRankingCandidate[] items)
    {
        Source = source;
        WindowQuery = source.Window?.Open.Query;
        Items = Array.AsReadOnly(items);
    }

    /// <summary>Gets the exact application source whose candidate identities are retained.</summary>
    public SelectionSource Source { get; }
    /// <summary>Gets the qualifying query when this snapshot contains only a ranked window.</summary>
    public SelectionQuery? WindowQuery { get; }

    internal IReadOnlyList<SelectionRankingCandidate> Items { get; }

    internal static SelectionRankingSource ForBatch(SelectionSource source, DescendantListing batch)
    {
        SelectionRankingCandidate[] rows = new SelectionRankingCandidate[batch.Candidates.Count];
        for (int index = 0; index < rows.Length; index++)
        {
            DescendantSelectionCandidate item = (DescendantSelectionCandidate)batch.Candidates[index];
            rows[index] = SelectionRankingCandidate.Create(item, item.Entry.Name);
        }
        return new SelectionRankingSource(source, rows);
    }

    /// <summary>Captures each candidate label once; later query edits reuse this immutable source.</summary>
    public static SelectionRankingSource Create(SelectionSource source, Func<SelectionCandidate, string> label)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(label);
        SelectionRankingCandidate[] items = new SelectionRankingCandidate[source.Candidates.Count];
        for (int index = 0; index < items.Length; index++)
        {
            SelectionCandidate target = source.Candidates[index];
            string text = label(target);
            ArgumentNullException.ThrowIfNull(text);
            items[index] = SelectionRankingCandidate.Create(target, text);
        }

        return new SelectionRankingSource(source, items);
    }
}
