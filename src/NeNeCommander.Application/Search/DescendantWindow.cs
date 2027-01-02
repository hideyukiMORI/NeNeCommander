using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Search;

internal sealed class DescendantWindow
{
    internal DescendantWindow(SelectionPickerOpen open, DescendantListing rows, long matchCount, SelectionResultStatus status)
    {
        Open = open;
        Rows = rows;
        More = matchCount > rows.Candidates.Count;
        Status = status;
    }

    internal bool SameRows(DescendantWindow previous)
    {
        if (!ReferenceEquals(previous.Open, Open) || previous.More != More || previous.Status != Status ||
            previous.Rows.Candidates.Count != Rows.Candidates.Count)
        {
            return false;
        }
        for (int index = 0; index < Rows.Candidates.Count; index++)
        {
            DescendantEntry before = ((DescendantSelectionCandidate)previous.Rows.Candidates[index]).Entry;
            if (!ReferenceEquals(before, ((DescendantSelectionCandidate)Rows.Candidates[index]).Entry))
            {
                return false;
            }
        }
        return true;
    }

    internal SelectionPickerOpen Open { get; }
    internal DescendantListing Rows { get; }
    internal bool More { get; }
    internal SelectionResultStatus Status { get; }
}
