using NeNeCommander.Application.Search;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class SelectionQueryWork
{
    internal SelectionQueryWork(SelectionRankingSource source, SelectionPickerOpen open)
    {
        Source = source;
        Open = open;
    }

    internal SelectionRankingSource Source { get; }
    internal SelectionPickerOpen Open { get; }
}
