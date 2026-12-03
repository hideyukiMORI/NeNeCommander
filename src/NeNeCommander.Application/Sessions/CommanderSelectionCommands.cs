using System;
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
        SelectionResults captured = SelectionResults.Create(query, rows, status);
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

    /// <summary>Checks whether a pane candidate belongs to the exact current complete result and retained source.</summary>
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
