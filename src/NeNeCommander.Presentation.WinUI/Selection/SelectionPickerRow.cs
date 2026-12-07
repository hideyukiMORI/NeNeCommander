using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

// Each rendered row retains its exact result generation; native callbacks never upgrade it.
internal sealed record SelectionPickerRow
{
    internal SelectionPickerRow(SelectionPickerOpen open, SelectionResults results, PaneSelectionCandidate candidate)
    {
        Open = open;
        Results = results;
        Candidate = candidate;
    }

    internal SelectionPickerOpen Open { get; }
    internal SelectionResults Results { get; }
    internal PaneSelectionCandidate Candidate { get; }
    public string Name => Candidate.Entry.Name;
    public string Path => Candidate.Entry.Path.CanonicalText;
}
