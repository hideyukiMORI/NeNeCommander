using System;
using System.Linq;
using System.Threading;
using NeNeCommander.Application.Commands;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Search;

namespace NeNeCommander.Application.Sessions;

/// <summary>
/// Owns the shared selection transient scope, including the original palette and context surfaces: its closed state under one lock, its admission rule,
/// and the expected-state validation of one qualified submission. It knows no other owner, holds
/// no freeze predicate, performs no pane effect, and dispatches nothing.
/// </summary>
public sealed class SelectionSession
{
    /// <summary>Creates a selection owner without filesystem traversal.</summary>
    public SelectionSession() { }

    /// <summary>Creates a selection owner with a bounded descendant provider.</summary>
    public SelectionSession(IDescendantSearchPort descendants)
    {
        ArgumentNullException.ThrowIfNull(descendants);
        Descendants = descendants;
    }

    internal IDescendantSearchPort? Descendants { get; }

    // Claim before invoking the provider. Query edits reuse the source and cannot start another walk.
    internal PaneState? BeginDescendantCapture(SelectionSource source, SelectionContext context)
    {
        lock (_sync)
        {
            if (_descendantCaptureStarted || _state is SelectionPickerOpen { AwaitingRootQuery: true } || source.Kind != SelectionSourceKind.Descendants || !RetainsSource(source, context))
            {
                return null;
            }
            _descendantCaptureStarted = true;
            return ((PaneContentListed)context.Panes.Of(source.Side).Content).State;
        }
    }

    private bool RetainsSource(SelectionSource source, SelectionContext context)
    {
        return _state is SelectionPickerOpen open && ReferenceEquals(open.Source, source) &&
            source.Retains(context.Panes, context.Settings, context.Ownership);
    }

    internal bool PublishWindow(DescendantWindow window, SelectionContext context)
    {
        lock (_sync)
        {
            SelectionPickerOpen open = window.Open;
            if (!_descendantCaptureStarted || !ReferenceEquals(open, _state) ||
                open.Source.TraversalStatus is not null || !RetainsSource(open.Source, context))
            {
                return false;
            }
            open.Source.UpdateWindow(window);
            _results = SelectionResults.Create(open.Query, window.Rows.Candidates, window.Rows.Status);
            return true;
        }
    }

    internal bool AcceptListing(SelectionSource source, DescendantListing listing, SelectionContext context, DescendantWindow? final = null)
    {
        lock (_sync)
        {
            if (!_descendantCaptureStarted || source.TraversalStatus is not null || !RetainsSource(source, context))
            {
                return false;
            }
            source.AcceptListing(listing, final);
            _results = null;
            return true;
        }
    }

    private readonly Lock _sync = new();
    private SelectionState _state = SelectionState.Closed;
    private bool _descendantCaptureStarted;

    /// <summary>Gets the current immutable shared selection state.</summary>
    public SelectionState Current
    {
        get
        {
            lock (_sync)
            {
                return _state;
            }
        }
    }

    /// <summary>Opens the palette over both captured endpoints when this scope may own input.</summary>
    /// <param name="panes">Pane snapshot captured by the scope and compared on every later decision.</param>
    /// <param name="surface">Closed selection surface whose catalog candidates are captured.</param>
    /// <param name="ownership">Input ownership the session derived for this scope.</param>
    /// <returns>The state current after this admission decision.</returns>
    public SelectionState Open(DualPaneSnapshot panes, CommandSurface surface, InteractionOwnership ownership)
    {
        ArgumentNullException.ThrowIfNull(panes);
        ArgumentNullException.ThrowIfNull(surface);
        ArgumentNullException.ThrowIfNull(ownership);
        lock (_sync)
        {
            if ((_state is SelectionClosed or CommandPaletteOpen) && ownership == InteractionOwnership.ScopeOwnsInput &&
                panes.Of(panes.ActiveSide).Content is PaneContentListed)
            {
                _state = new CommandPaletteOpen(panes, surface, CommandCatalog.Capture(panes, surface));
            }
            return _state;
        }
    }

    /// <summary>Validates one expected-state-qualified palette intent against the current state.</summary>
    /// <param name="intent">Intent offered while this scope owns precedence.</param>
    /// <param name="panes">Pane snapshot current at validation time.</param>
    /// <param name="ownership">Input ownership the session derived for this scope.</param>
    /// <returns>The catalog intent the session must dispatch, or nothing to dispatch.</returns>
    public CommandPaletteValidation Validate(
        UserIntent intent,
        DualPaneSnapshot panes,
        InteractionOwnership ownership)
    {
        ArgumentNullException.ThrowIfNull(intent);
        ArgumentNullException.ThrowIfNull(panes);
        ArgumentNullException.ThrowIfNull(ownership);
        lock (_sync)
        {
            if (intent is CommandPaletteCancellation cancellation)
            {
                Cancel(cancellation.ExpectedState, panes, ownership);
                return CommandPaletteValidation.NothingToDispatch;
            }
            return intent is CommandPaletteSubmission submission
                ? Submit(submission, panes, ownership)
                : CommandPaletteValidation.NothingToDispatch;
        }
    }

    private void Cancel(
        CommandPaletteOpen expected,
        DualPaneSnapshot panes,
        InteractionOwnership ownership)
    {
        if (!ReferenceEquals(_state, expected))
        {
            return;
        }
        _state = RetainsInput(expected, panes, ownership)
            ? SelectionState.CloseFocusing(expected.ActiveSide)
            : SelectionState.Closed;
    }

    private CommandPaletteValidation Submit(
        CommandPaletteSubmission submission,
        DualPaneSnapshot panes,
        InteractionOwnership ownership)
    {
        CommandPaletteOpen expected = submission.ExpectedState;
        if (!ReferenceEquals(_state, expected))
        {
            return CommandPaletteValidation.NothingToDispatch;
        }
        if (!RetainsInput(expected, panes, ownership))
        {
            _state = SelectionState.Closed;
            return CommandPaletteValidation.NothingToDispatch;
        }
        if (AdmitCommand(expected.Candidates, submission.SelectedIntent) is null)
        {
            return CommandPaletteValidation.NothingToDispatch;
        }
        _state = SelectionState.Closed;
        return new CommandPaletteIntentAccepted(submission.SelectedIntent);
    }

    internal static bool IsContextRequest(UserIntent intent)
    {
        return intent switch
        {
            PaneRowInteraction row => row.Action == PaneEntryAction.OpenContextMenu,
            PaneSurfaceInteraction surface => surface.Action == PaneSurfaceAction.OpenContextMenu,
            _ => intent == UserIntent.OpenContextMenu,
        };
    }

    /// <summary>Admits replacement only from a closed owner or an exact current context capture.</summary>
    internal bool CanAcquireContext(DualPaneSnapshot panes, InteractionOwnership ownership)
    {
        lock (_sync)
        {
            return _state is SelectionClosed ||
                (_state is CommandPaletteOpen open && open.Surface != CommandSurface.Palette &&
                    RetainsInput(open, panes, ownership));
        }
    }

    private static bool RetainsInput(
        CommandPaletteOpen expected,
        DualPaneSnapshot panes,
        InteractionOwnership ownership)
    {
        return ownership == InteractionOwnership.ScopeOwnsInput &&
            panes.ActiveSide == expected.ActiveSide &&
            ReferenceEquals(panes.Left, expected.Left) &&
            ReferenceEquals(panes.Right, expected.Right);
    }

    private SelectionResults? _results;
    /// <summary>Gets the current owned result snapshot, or absence before publication and after invalidation.</summary>
    public SelectionResults? CurrentResults
    {
        get
        {
            lock (_sync)
            {
                return _results;
            }
        }
    }
    internal static UserIntent? AdmitCommand(System.Collections.Generic.IReadOnlyList<CommandCandidate> candidates, UserIntent intent)
    {
        CommandCandidate? candidate = candidates.FirstOrDefault(item => item.Intent == intent);
        return candidate is not null && candidate.Availability == CommandAvailability.Available ? candidate.Intent : null;
    }
    internal SelectionState OpenPicker(SelectionSourceKind kind, SelectionContext context)
    {
        lock (_sync)
        {
            if (_state is SelectionClosed && context.Ownership == InteractionOwnership.ScopeOwnsInput &&
                context.Panes.CanInteractWithPanes && context.Panes.Of(context.Panes.ActiveSide).Content is PaneContentListed)
            {
                _ = CapturePicker(kind, context, string.Empty);
            }
            return _state;
        }
    }
    internal SelectionPickerOpen? SwitchPicker(SelectionPickerOpen expected, SelectionSourceKind kind, SelectionContext context)
    {
        lock (_sync)
        {
            return ReferenceEquals(_state, expected) && expected.Source.Kind != kind && RetainsSource(expected.Source, context)
                ? CapturePicker(kind, context, expected.Query.Text) : null;
        }
    }

    private SelectionPickerOpen CapturePicker(SelectionSourceKind kind, SelectionContext context, string text)
    {
        SelectionPickerOpen next = SelectionPickerOpen.Create(SelectionSource.Capture(context.Panes, context.Settings, kind), text);
        _results = null;
        _descendantCaptureStarted = false;
        _state = next;
        return next;
    }

    internal SelectionState ChangeQuery(SelectionPickerOpen expected, string text, SelectionContext context)
    {
        lock (_sync)
        {
            if (ReferenceEquals(_state, expected))
            {
                _results = null;
                SelectionPickerOpen next = SelectionPickerOpen.Create(expected.Source, text);
                if (next.AwaitingRootQuery || (expected.Source.Window is not null && expected.Source.TraversalStatus is not null))
                {
                    expected.Source.ResetWindow();
                    _descendantCaptureStarted = false;
                }
                _state = expected.Source.Retains(context.Panes, context.Settings, context.Ownership)
                    ? next : SelectionCancelling.Create(expected);
            }
            return _state;
        }
    }
    internal SelectionResults? Publish(SelectionPickerOpen expected, SelectionResults captured,
        SelectionContext context)
    {
        lock (_sync)
        {
            if (!ReferenceEquals(_state, expected) || !ReferenceEquals(expected.Query, captured.Query) ||
                (expected.Source.Kind == SelectionSourceKind.Descendants &&
                    expected.Source.TraversalStatus != SelectionResultStatus.Complete && expected.Source.TraversalStatus != captured.Status) ||
                !expected.Source.Retains(context.Panes, context.Settings, context.Ownership) ||
                !OwnsDistinctRows(expected.Source, captured.Candidates))
            {
                return null;
            }

            _results = captured;
            return captured;
        }
    }
    // Scratch bits belong to the session lock. They retain no rows and carry no authority between calls.
    private readonly System.Collections.BitArray _seenOrdinals = new(0);

    private bool OwnsDistinctRows(SelectionSource source, SelectionCandidates rows)
    {
        _seenOrdinals.Length = source.Candidates.Count;
        _seenOrdinals.SetAll(false);
        for (int index = 0; index < rows.Count; index++)
        {
            SelectionCandidate row = rows[index];
            // Only the exact source reference owns this ordinal, regardless of ranking.
            if (row is null || !source.Contains(row) || _seenOrdinals[row.Ordinal])
            {
                return false;
            }
            _seenOrdinals[row.Ordinal] = true;
        }
        return true;
    }

    internal bool CanBegin(SelectionPickerOpen expected, SelectionResults results, SelectionCandidate candidate,
        SelectionContext context)
    {
        lock (_sync)
        {
            return ReferenceEquals(_state, expected) && ReferenceEquals(_results, results) &&
            ReferenceEquals(results.Query, expected.Query) && results.Status == SelectionResultStatus.Complete &&
            results.Contains(candidate) && expected.Source.Retains(context.Panes, context.Settings, context.Ownership) &&
            expected.Source.Available(candidate, context.Panes, context.Settings);
        }
    }
    internal PendingSelectionAction? Begin(SelectionPickerOpen expected, SelectionResults results, SelectionCandidate candidate,
        SelectionContext context)
    {
        lock (_sync)
        {
            if (!CanBegin(expected, results, candidate, context))
            {
                return null;
            }

            PendingSelectionAction pending = PendingSelectionAction.Create(expected, results, candidate);
            _results = null;
            _state = pending;
            return pending;
        }
    }
    internal SelectionCandidate? Consume(PendingSelectionAction expected, SelectionContext context)
    {
        lock (_sync)
        {
            if (_state is SelectionCancelling cancelling && ReferenceEquals(cancelling.Pending, expected))
            {
                _state = expected.Open.Source.Retains(context.Panes, context.Settings, context.Ownership)
                    ? SelectionState.CloseFocusing(expected.Open.Source.Side) : SelectionState.Closed;
                return null;
            }
            if (!ReferenceEquals(_state, expected))
            {
                return null;
            }

            _state = SelectionState.Closed;
            return expected.Open.Source.Retains(context.Panes, context.Settings, context.Ownership) &&
                expected.Open.Source.Available(expected.Candidate, context.Panes, context.Settings) ? expected.Candidate : null;
        }
    }
    internal void CancelSelection(SelectionState expected)
    {
        lock (_sync)
        {
            if (!ReferenceEquals(_state, expected))
            {
                return;
            }

            _results = null;
            _state = expected switch
            {
                PendingSelectionAction pending => SelectionCancelling.Create(pending.Open, pending),
                SelectionPickerOpen open => SelectionCancelling.Create(open),
                _ => _state,
            };
        }
    }
    internal bool CanPreview(SelectionPickerOpen expected, SelectionResults results, SelectionCandidate candidate,
        SelectionContext context)
    {
        lock (_sync)
        {
            return ReferenceEquals(_state, expected) && ReferenceEquals(_results, results) &&
            ReferenceEquals(results.Query, expected.Query) && results.Status == SelectionResultStatus.Complete &&
            results.Contains(candidate) &&
            candidate is PaneSelectionCandidate or DescendantSelectionCandidate { Entry.SupportsPreview: true } &&
            expected.Source.Retains(context.Panes, context.Settings, context.Ownership);
        }
    }
    internal SelectionState Reconcile(SelectionContext context)
    {
        lock (_sync)
        {
            if (_state is SelectionPickerOpen open && !open.Source.Retains(context.Panes, context.Settings, context.Ownership))
            {
                CancelSelection(open);
            }

            return _state;
        }
    }
    internal void CompleteCancellation(SelectionCancelling expected, SelectionContext context)
    {
        lock (_sync)
        {
            if (!ReferenceEquals(_state, expected))
            {
                return;
            }

            _state = expected.Open.Source.Retains(context.Panes, context.Settings, context.Ownership)
                ? SelectionState.CloseFocusing(expected.Open.Source.Side) : SelectionState.Closed;
        }
    }
    internal void StopSelection()
    {
        lock (_sync)
        {
            _results = null;
            _state = SelectionStopped.Create();
        }
    }

}
