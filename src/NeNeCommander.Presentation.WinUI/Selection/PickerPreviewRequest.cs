using System;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class PickerPreviewRequest : SelectionPreviewRequest
{
    internal PickerPreviewRequest(SelectionPickerOpen open, SelectionResults results, SelectionCandidate candidate)
    {
        Open = open;
        Results = results;
        Candidate = candidate;
    }

    internal SelectionPickerOpen Open { get; }
    internal SelectionResults Results { get; }
    internal SelectionCandidate Candidate { get; }
    internal override FileSystemPath Location => Candidate switch
    {
        PaneSelectionCandidate pane => pane.Entry.Path,
        DescendantSelectionCandidate descendant => descendant.Entry.Path,
        _ => throw new InvalidOperationException("Only previewable candidates have a location.")
    };

    internal override ContentPreviewReadRequest CreateRead(ContentPreviewPolicy policy)
    {
        return Candidate is DescendantSelectionCandidate item
            ? ContentPreviewReadRequest.ForDescendant(item.Entry, policy)
            : base.CreateRead(policy);
    }

    internal bool Retains(SelectionPickerOpen open, SelectionCandidate candidate)
    {
        return ReferenceEquals(open, Open) && Candidate is DescendantSelectionCandidate original &&
            candidate is DescendantSelectionCandidate current && ReferenceEquals(original.Entry, current.Entry);
    }

    internal override bool IsCurrent(CommanderSelectionCommands commands)
    {
        SelectionResults? current = commands.CurrentSelectionResults;
        if (Candidate is not DescendantSelectionCandidate || ReferenceEquals(current, Results))
        {
            return commands.CanPreviewSelection(Open, Results, Candidate);
        }
        if (current is not null && ReferenceEquals(current.Query, Open.Query))
        {
            foreach (SelectionCandidate row in current.Candidates)
            {
                if (Retains(Open, row))
                {
                    return commands.CanPreviewSelection(Open, current, row);
                }
            }
        }
        return false;
    }
}
