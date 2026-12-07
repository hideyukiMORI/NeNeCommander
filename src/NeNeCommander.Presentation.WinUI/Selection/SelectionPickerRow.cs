using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

// Each rendered row retains its exact result generation; native callbacks never upgrade it.
internal sealed record SelectionPickerRow
{
    internal SelectionPickerRow(SelectionPickerOpen open, SelectionResults results, SelectionCandidate candidate, SelectionPickerProjection projection)
    {
        Open = open;
        Results = results;
        Candidate = candidate;
        Name = projection.Name(candidate);
        Path = projection.Detail(candidate);
    }

    internal SelectionPickerOpen Open { get; }
    internal SelectionResults Results { get; }
    internal SelectionCandidate Candidate { get; }
    public string Name { get; }
    public string Path { get; }
}
