using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed record SelectionQueryReady : SelectionQueryObservation
{
    internal SelectionQueryReady(SelectionResults results)
    {
        Results = results;
    }

    internal SelectionResults Results { get; }
}
