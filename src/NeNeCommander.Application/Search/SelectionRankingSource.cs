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
        Items = Array.AsReadOnly(items);
    }

    /// <summary>Gets the exact application source whose candidate identities are retained.</summary>
    public SelectionSource Source { get; }
    internal IReadOnlyList<SelectionRankingCandidate> Items { get; }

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
