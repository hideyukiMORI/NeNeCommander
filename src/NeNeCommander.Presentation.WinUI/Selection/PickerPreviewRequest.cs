using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class PickerPreviewRequest : SelectionPreviewRequest
{
    internal PickerPreviewRequest(SelectionPickerOpen open, SelectionResults results, PaneSelectionCandidate candidate)
    {
        Open = open;
        Results = results;
        Candidate = candidate;
    }

    internal SelectionPickerOpen Open { get; }
    internal SelectionResults Results { get; }
    internal PaneSelectionCandidate Candidate { get; }
    internal override FileSystemPath Location => Candidate.Entry.Path;

    internal override bool IsCurrent(CommanderSelectionCommands commands)
    {
        return commands.CanPreviewSelection(Open, Results, Candidate);
    }
}
