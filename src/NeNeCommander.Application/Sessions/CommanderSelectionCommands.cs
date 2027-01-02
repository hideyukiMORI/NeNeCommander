using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Search;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Settings;

namespace NeNeCommander.Application.Sessions;

/// <summary>Qualifies selection observations and transitions over the existing owners; action dispatch stays in CommanderSession.</summary>
public sealed class CommanderSelectionCommands
{
    private readonly CommanderSession _commander;
    private readonly DualPaneSession _panes;
    private readonly SettingsSession _settings;
    private readonly SelectionSession _selection;
    private readonly TransientScopeOwners _scopes;

    internal CommanderSelectionCommands(CommanderSession commander, DualPaneSession panes,
        SettingsSession settings, TransientScopeOwners scopes)
    {
        _commander = commander;
        _panes = panes;
        _settings = settings;
        _selection = scopes.Selection;
        _scopes = scopes;
    }

    /// <summary>Gets whether ordinary pane preview may observe input without taking a transient scope.</summary>
    public bool PanePreviewContextAvailable =>
        _selection.Current is SelectionClosed &&
        SelectionOwnership(_panes.Current) == InteractionOwnership.ScopeOwnsInput;

    /// <summary>Gets the current published selection result, or absence while work is pending or invalidated.</summary>
    public SelectionResults? CurrentSelectionResults => _selection.CurrentResults;

    /// <summary>Streams bounded ranked windows for the current descendant picker and returns its final source.</summary>
    public async Task<SelectionRankingSource?> CaptureDescendantsAsync(SelectionSource source, CancellationToken cancellationToken,
        Func<Task>? notify = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (cancellationToken.IsCancellationRequested ||
            _selection.BeginDescendantCapture(source, CaptureContext(_panes.Current)) is not PaneState state)
        {
            return null;
        }
        try
        {
            return await CaptureCurrentAsync(source, state, notify, cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return null;
        }
    }

    private async Task<SelectionRankingSource?> CaptureCurrentAsync(SelectionSource source, PaneState state,
        Func<Task>? notify, CancellationToken token)
    {
        FileSystemPath root = state.Location;
        if (root is not (WindowsLocalPath or WslPath) || _selection.Descendants is not IDescendantSearchPort port)
        {
            return FinishCapture(source, DescendantListing.Refused(SelectionResultStatus.TraversalUnsupported), null);
        }
        DescendantStream stream;
        DescendantListing listing;
        do
        {
            token.ThrowIfCancellationRequested();
            stream = new DescendantStream(_selection, source, root);
            listing = await stream.ReadAsync(port, state.HiddenItemVisibility, ReportAsync, token);
        } while (stream.NeedsReplay && _selection.Current is SelectionPickerOpen current && ReferenceEquals(current.Source, source));

        return token.IsCancellationRequested ? null : FinishCapture(source, listing, stream.Final);

        Task ReportAsync(DescendantWindow window)
        {
            return _selection.PublishWindow(window, CaptureContext(_panes.Current)) && notify is not null
                ? notify() : Task.CompletedTask;
        }
    }

    private SelectionRankingSource? FinishCapture(SelectionSource source, DescendantListing listing, DescendantWindow? final)
    {
        PaneState state = ((PaneContentListed)(source.Side == PaneSide.Left ? source.Left : source.Right).Content).State;
        if (listing.Candidates.Count > 0 && ((DescendantSelectionCandidate)listing.Candidates[0]).Entry.Root != state.Location)
        {
            listing = DescendantListing.Refused(SelectionResultStatus.TraversalFailed);
        }
        return _selection.AcceptListing(source, listing, CaptureContext(_panes.Current), final)
            ? SelectionRankingSource.Create(source, static row => ((DescendantSelectionCandidate)row).Entry.Name) : null;
    }

    internal async Task<PaneNavigationAction.Reveal?> ValidatePendingAsync(PendingSelectionAction expected, CancellationToken token)
    {
        if (token.IsCancellationRequested)
        {
            _selection.CancelSelection(expected);
            return null;
        }
        if (expected.Candidate is not DescendantSelectionCandidate selected ||
            !ReferenceEquals(_selection.Current, expected))
        {
            return null;
        }
        if (_selection.Descendants is not IDescendantSearchPort port ||
            !await DescendantReadCompletion.AwaitAsync(port.IsCurrentAsync(selected.Entry, token)) || token.IsCancellationRequested)
        {
            _selection.CancelSelection(expected);
            return null;
        }
        return new PaneNavigationAction.Reveal(selected.Entry, port);
    }

    internal bool HandleOwnedIntent(UserIntent intent)
    {
        if (_selection.Current is SelectionStopped)
        {
            return true;
        }
        if (_selection.Current is not (SelectionPickerOpen or PendingSelectionAction or SelectionCancelling))
        {
            return false;
        }
        if (intent == UserIntent.Escape)
        {
            _selection.CancelSelection(_selection.Current);
        }
        return true;
    }

    internal CommandPaletteValidation ValidatePalette(UserIntent intent)
    {
        DualPaneSnapshot panes = _panes.Current;
        return _selection.Validate(intent, panes, _commander.PaletteOwnership(panes));
    }

    internal SelectionContext CaptureContext(DualPaneSnapshot panes)
    {
        return SelectionContext.Create(panes, _settings.Current.Settings, SelectionOwnership(panes));
    }

    /// <summary>Captures the exact focused entry when ordinary pane preview is admitted; otherwise returns absence.</summary>
    public PanePreviewReceipt? CapturePanePreview()
    {
        DualPaneSnapshot panes = _panes.Current;
        if (!PanePreviewContextAvailable || panes.Of(panes.ActiveSide).Content is not PaneContentListed listed)
        {
            return null;
        }

        foreach (DirectoryEntry entry in listed.State.VisibleEntries)
        {
            if (ReferenceEquals(entry.Path, listed.State.FocusItem))
            {
                return new PanePreviewReceipt(_commander, panes, entry);
            }
        }

        return null;
    }

    /// <summary>Revalidates the receipt against this owner, current panes and current input ownership.</summary>
    public bool CanPreviewPane(PanePreviewReceipt receipt)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        return PanePreviewContextAvailable && receipt.Retains(_commander, _panes.Current);
    }

    /// <summary>Captures one selected source only when the shared scope can acquire input.</summary>
    public SelectionState OpenSelection(SelectionSourceKind kind)
    {
        ArgumentNullException.ThrowIfNull(kind);
        DualPaneSnapshot panes = _panes.Current;
        return _selection.OpenPicker(kind, CaptureContext(panes));
    }

    /// <summary>Captures a different source for this exact open picker, retaining only the query text.</summary>
    public SelectionPickerOpen? SwitchSelectionSource(SelectionPickerOpen expected, SelectionSourceKind kind)
    {
        ArgumentNullException.ThrowIfNull(expected);
        ArgumentNullException.ThrowIfNull(kind);
        return _selection.SwitchPicker(expected, kind, CaptureContext(_panes.Current));
    }

    /// <summary>Replaces the exact current query identity without recapturing its source; stale requests have no effect.</summary>
    public SelectionState ChangeSelectionQuery(SelectionPickerOpen expected, string text)
    {
        ArgumentNullException.ThrowIfNull(expected);
        ArgumentNullException.ThrowIfNull(text);
        DualPaneSnapshot panes = _panes.Current;
        return _selection.ChangeQuery(expected, text, CaptureContext(panes));
    }

    /// <summary>Captures candidate references before fresh pane validation; rejects stale, foreign or duplicate publication.</summary>
    public SelectionResults? PublishSelection(SelectionPickerOpen expected, SelectionQuery query,
        System.Collections.Generic.IReadOnlyList<SelectionCandidate> rows, SelectionResultStatus status)
    {
        ArgumentNullException.ThrowIfNull(expected);
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(rows);
        SelectionResults? captured = SelectionResults.TryCapture(query, rows, status);
        if (captured is null)
        {
            return null;
        }
        DualPaneSnapshot panes = _panes.Current;
        return _selection.Publish(expected, captured, CaptureContext(panes));
    }

    /// <summary>Checks exact current source, query, results and candidate authority without executing an action.</summary>
    public bool CanBeginSelection(SelectionPickerOpen expected, SelectionResults results, SelectionCandidate candidate)
    {
        ArgumentNullException.ThrowIfNull(expected);
        ArgumentNullException.ThrowIfNull(results);
        ArgumentNullException.ThrowIfNull(candidate);

        DualPaneSnapshot panes = _panes.Current;
        return _selection.CanBegin(expected, results, candidate, CaptureContext(panes));
    }

    /// <summary>Admits one exact candidate and retains it until the host drains owned work and completes or cancels it.</summary>
    public PendingSelectionAction? BeginSelection(SelectionPickerOpen expected, SelectionResults results, SelectionCandidate candidate)
    {
        ArgumentNullException.ThrowIfNull(expected);
        ArgumentNullException.ThrowIfNull(results);
        ArgumentNullException.ThrowIfNull(candidate);
        DualPaneSnapshot panes = _panes.Current;
        return _selection.Begin(expected, results, candidate, CaptureContext(panes));
    }

    /// <summary>Invalidates the exact current selection while retaining any pending action until drain completes.</summary>
    public void CancelSelection(SelectionState expected)
    {
        ArgumentNullException.ThrowIfNull(expected);
        _selection.CancelSelection(expected);
    }

    /// <summary>Checks whether an eligible file or pane row belongs to the exact current result and retained source.</summary>
    public bool CanPreviewSelection(SelectionPickerOpen expected, SelectionResults results, SelectionCandidate candidate)
    {
        ArgumentNullException.ThrowIfNull(expected);
        ArgumentNullException.ThrowIfNull(results);
        ArgumentNullException.ThrowIfNull(candidate);

        DualPaneSnapshot panes = _panes.Current;
        return _selection.CanPreview(expected, results, candidate, CaptureContext(panes));
    }

    /// <summary>Invalidates an open selection whose captured source no longer retains input authority.</summary>
    public SelectionState ReconcileSelection()
    {
        DualPaneSnapshot panes = _panes.Current;
        return _selection.Reconcile(CaptureContext(panes));
    }

    /// <summary>Closes the exact cancelling state after host drain, restoring focus only for its still-current source.</summary>
    public void CompleteSelectionCancellation(SelectionCancelling expected)
    {
        ArgumentNullException.ThrowIfNull(expected);

        DualPaneSnapshot panes = _panes.Current;
        _selection.CompleteCancellation(expected, CaptureContext(panes));
    }

    /// <summary>Permanently closes selection admission and releases the published result reference.</summary>
    public void StopSelection()
    {
        _selection.StopSelection();
    }
    private InteractionOwnership SelectionOwnership(DualPaneSnapshot panes)
    {
        return _scopes.WindowAdjustment.Current is WindowAdjustmentOpen ||
            _scopes.KeyboardHelp.Current is KeyboardHelpOpen ||
            _scopes.Locations.Current is not LocationsClosed
                ? InteractionOwnership.AnotherScopeOwnsInput : _commander.PaletteOwnership(panes);
    }
}
