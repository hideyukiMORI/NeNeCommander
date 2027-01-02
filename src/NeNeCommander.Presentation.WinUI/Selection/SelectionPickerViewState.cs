using System;
using System.Collections.Generic;
using System.Linq;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

// Presentation selection is a view of exact admitted rows, never application authority.
internal sealed class SelectionPickerViewState
{
    private readonly SelectionPickerProjection _projection;

    internal SelectionPickerViewState(SelectionPickerProjection projection)
    {
        ArgumentNullException.ThrowIfNull(projection);
        _projection = projection;
    }

    internal SelectionSource Source => _projection.Source;
    internal SelectionPickerOpen? Open { get; private set; }
    internal SelectionResults? Results { get; private set; }
    internal IReadOnlyList<SelectionPickerRow> Rows { get; private set; } = Array.Empty<SelectionPickerRow>();
    private SelectionQuery? _chosenQuery;
    internal SelectionPickerRow? Selected { get; private set; }

    internal void Observe(SelectionObservation observation)
    {
        ArgumentNullException.ThrowIfNull(observation);
        SelectionPickerOpen? open = observation.Scope is SelectionPickerOpen candidate &&
            ReferenceEquals(candidate.Source, Source) ? candidate : null;
        SelectionResults? results = observation.Query is SelectionQueryReady ready && open is not null &&
            ReferenceEquals(ready.Results.Query, open.Query) && ready.Results.Status == SelectionResultStatus.Complete
                ? ready.Results : null;
        Open = open;
        if (ReferenceEquals(Results, results))
        {
            return;
        }
        Results = results;
        Rows = open is not null && results is not null
            ? Array.AsReadOnly(results.Candidates.Select(row => new SelectionPickerRow(open, results, row, _projection)).ToArray())
            : Array.Empty<SelectionPickerRow>();
        Selected = RetainedSelection(results) ?? InitialSelection();
    }

    private SelectionPickerRow? RetainedSelection(SelectionResults? results)
    {
        return Selected?.Candidate is not DescendantSelectionCandidate previous ||
            !ReferenceEquals(_chosenQuery, results?.Query) ? null :
            Rows.FirstOrDefault(row => row.Candidate is DescendantSelectionCandidate next &&
            next.Entry.Path == previous.Entry.Path && next.Entry.Identity == previous.Entry.Identity &&
            next.Entry.RootIdentity == previous.Entry.RootIdentity);
    }

    private SelectionPickerRow? InitialSelection()
    {
        PaneSnapshot pane = Source.Side == PaneSide.Left ? Source.Left : Source.Right;
        return Open?.Query.Text.Length == 0 && pane.Content is PaneContentListed listed
            ? Rows.FirstOrDefault(row => row.Candidate is PaneSelectionCandidate candidate && ReferenceEquals(candidate.Entry.Path, listed.State.FocusItem)) ?? (Rows.Count == 0 ? null : Rows[0])
            : (Rows.Count == 0 ? null : Rows[0]);
    }

    internal bool Select(SelectionPickerRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        if (!Rows.Any(current => ReferenceEquals(current, row)))
        {
            return false;
        }
        _chosenQuery = row.Results.Query;
        Selected = row;
        return true;
    }

    internal void MoveNext()
    {
        Move(1);
    }

    internal void MovePrevious()
    {
        Move(-1);
    }

    private void Move(int step)
    {
        if (Rows.Count == 0)
        {
            return;
        }
        int index = 0;
        for (int current = 0; current < Rows.Count; current++)
        {
            if (ReferenceEquals(Rows[current], Selected))
            {
                index = current;
                break;
            }
        }
        _chosenQuery = Results?.Query;
        Selected = Rows[Math.Clamp(index + step, 0, Rows.Count - 1)];
    }

    internal bool Owns(SelectionState state)
    {
        return state switch
        {
            SelectionPickerOpen open => ReferenceEquals(open.Source, Source),
            PendingSelectionAction pending => ReferenceEquals(pending.Source, Source),
            SelectionCancelling cancelling => ReferenceEquals(cancelling.Source, Source),
            _ => false,
        };
    }
}
