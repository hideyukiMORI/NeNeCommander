using System;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Search;

internal sealed class SelectionRankingRequest
{
    private SelectionRankingRequest(SelectionRankingSource source, SelectionPickerOpen selection)
    {
        Source = source;
        Selection = selection;
    }

    internal SelectionRankingSource Source { get; }
    internal SelectionPickerOpen Selection { get; }
    internal string Query => Selection.Query.Text;

    internal static SelectionRankingRequest Create(SelectionRankingSource source, SelectionPickerOpen selection)
    {
        return !ReferenceEquals(source.Source, selection.Source) ? throw new ArgumentException("The exact captured source is required.", nameof(source)) : new SelectionRankingRequest(source, selection);
    }
}
