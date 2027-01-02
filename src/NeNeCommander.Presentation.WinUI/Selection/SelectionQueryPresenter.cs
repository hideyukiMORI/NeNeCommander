using System;
using System.Globalization;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

// Only a complete query can describe its candidate count; refusal is never zero matches.
internal static class SelectionQueryPresenter
{
    internal static string Status(SelectionObservation observation, Func<string, string> localize)
    {
        ArgumentNullException.ThrowIfNull(observation);
        ArgumentNullException.ThrowIfNull(localize);
        return observation.Scope switch
        {
            SelectionPickerOpen { AwaitingRootQuery: true } => localize("SelectionRootQuery"),
            PendingSelectionAction pending when pending.Source.Kind == SelectionSourceKind.Descendants =>
                localize("SelectionActionPreparingReveal"),
            PendingSelectionAction => localize("SelectionActionWaiting"),
            SelectionCancelling => localize("SelectionActionCancelling"),
            _ => Present(observation.Query, localize)
        };
    }

    internal static string Present(SelectionQueryObservation observation, Func<string, string> localize)
    {
        ArgumentNullException.ThrowIfNull(observation);
        ArgumentNullException.ThrowIfNull(localize);
        return observation switch
        {
            SelectionQueryInactive => string.Empty,
            SelectionQueryWaiting => localize("SelectionQueryWaiting"),
            SelectionQueryWorkerFailed => localize("SelectionQueryWorkerFailed"),
            SelectionQueryReady ready => CompletedNotice(ready.Results, localize),
            _ => throw new InvalidOperationException("Unknown query observation.")
        };
    }

    private static string CompletedNotice(SelectionResults results, Func<string, string> localize)
    {
        return results.Status switch
        {
            _ when results.Status != SelectionResultStatus.Complete => localize(LimitKey(results.Status)),
            _ when results.IsSearching => string.Format(CultureInfo.InvariantCulture,
                localize("SelectionSearchingFormat"), results.Candidates.Count),
            _ when results.IncompleteReason is SelectionResultStatus reason => localize(LimitKey(reason)),
            _ when results.HasMoreMatches => string.Format(CultureInfo.InvariantCulture,
                localize("SelectionBestMatchesFormat"), results.Candidates.Count),
            _ when results.Candidates.Count == 0 => localize("SelectionQueryEmpty"),
            _ => string.Format(CultureInfo.InvariantCulture, localize("SelectionQueryMatchesFormat"), results.Candidates.Count)
        };
    }

    private static string LimitKey(SelectionResultStatus status)
    {
        return status switch
        {
            _ when status == SelectionResultStatus.TraversalUnsupported => "SelectionTraversalUnsupported",
            _ when status == SelectionResultStatus.TraversalDenied => "SelectionTraversalDenied",
            _ when status == SelectionResultStatus.TraversalFailed => "SelectionTraversalFailed",
            _ when status == SelectionResultStatus.TraversalSkipped => "SelectionTraversalSkipped",
            _ when status == SelectionResultStatus.TraversalOffline => "SelectionTraversalOffline",
            _ when status == SelectionResultStatus.TraversalLimit => "SelectionTraversalLimit",
            _ when status == SelectionResultStatus.WorkLimitReached => "SelectionQueryWorkLimit",
            _ when status == SelectionResultStatus.SourceCountLimit => "SelectionQuerySourceCountLimit",
            _ when status == SelectionResultStatus.LabelLengthLimit => "SelectionQueryLabelLengthLimit",
            _ when status == SelectionResultStatus.TotalTextLimit => "SelectionQueryTotalTextLimit",
            _ when status == SelectionResultStatus.QueryLengthLimit => "SelectionQueryLengthLimit",
            _ => throw new InvalidOperationException("Unknown query limit.")
        };
    }
}
