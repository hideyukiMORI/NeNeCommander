using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

// Immutable view facts never retain a publication, renderer, image lease or native resource.
internal sealed record SelectionObservation
{
    internal SelectionObservation(SelectionState scope, SelectionQueryObservation query, SelectionPreviewObservation preview)
    {
        Scope = scope;
        Query = query;
        Preview = preview;
    }

    internal SelectionState Scope { get; }
    internal SelectionQueryObservation Query { get; }
    internal SelectionPreviewObservation Preview { get; }
}
