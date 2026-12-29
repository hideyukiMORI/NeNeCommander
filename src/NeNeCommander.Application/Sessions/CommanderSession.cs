using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Bookmarks;
using NeNeCommander.Application.Commands;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Settings;
using NeNeCommander.Application.Windowing;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Sessions;

/// <summary>
/// Coordinates the existing dual-pane session with the session-owned settings, bookmark, and
/// transient scope interactions. Each owner remains the sole owner of its state; this coordinator
/// chooses which one receives an intent, freezes lower-precedence work, and performs every effect.
/// </summary>
public sealed class CommanderSession
{
    private readonly DualPaneSession _panes;
    private readonly SettingsSession _settings;
    private readonly TransientScopeOwners _scopes;
    private readonly CommanderBookmarkCommands _bookmarks;

    /// <summary>Initializes the application session over its declared state owners.</summary>
    /// <param name="panes">Sole dual-pane coordinator.</param>
    /// <param name="settings">Sole settings interaction owner.</param>
    /// <param name="scopes">Sole owners of the transient scopes.</param>
    /// <param name="bookmarks">Bookmark coordination composed over these exact pane and settings owners.</param>
    public CommanderSession(DualPaneSession panes, SettingsSession settings, TransientScopeOwners scopes, CommanderBookmarkCommands bookmarks)
    {
        ArgumentNullException.ThrowIfNull(panes);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(scopes);
        ArgumentNullException.ThrowIfNull(bookmarks);
        if (!bookmarks.MatchesOwners(panes, settings))
        {
            throw new ArgumentException("Bookmark coordination must share the commander owners.", nameof(bookmarks));
        }
        _bookmarks = bookmarks;
        _panes = panes;
        _settings = settings;
        _scopes = scopes;
    }

    /// <summary>Gets the current complete application-session snapshot.</summary>
    public CommanderSnapshot Current => new(_panes.Current, _settings.Current, _scopes.Capture());

    /// <summary>Checks session ownership before mapping. Native list focus and IME ownership remain with the host.</summary>
    /// <param name="expected">The exact snapshot rendered by the focused file list.</param>
    /// <returns>Whether this list currently owns input. Publication and acquisition recheck it on entry.</returns>
    public bool CanUseFileClipboard(PaneSnapshot expected)
    {
        ArgumentNullException.ThrowIfNull(expected);
        DualPaneSnapshot panes = _panes.Current;
        return !AnotherScopeOwnsInput() && panes.CanInteractWithPanes &&
            ReferenceEquals(panes.Of(panes.ActiveSide), expected) && expected.Content is PaneContentListed;
    }

    /// <summary>Publishes through the sole pane owner after rechecking the displayed list.</summary>
    /// <param name="expected">The exact active listing captured by the input mapper.</param>
    /// <param name="port">The session's clipboard transport.</param>
    /// <param name="preference">Copy or session-local Cut. Neither authorizes source removal.</param>
    /// <param name="cancellationToken">Cancels pending work without undoing a submission.</param>
    /// <returns>The publication outcome, including refusal for a displaced input owner.</returns>
    public Task<FileClipboardPublication> PublishFilesAsync(
        PaneSnapshot expected, IFileClipboardPort port, OperationKind preference, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(port);
        ArgumentNullException.ThrowIfNull(preference);
        return CanUseFileClipboard(expected)
            ? _panes.PublishAsync(port, preference, cancellationToken)
            : Task.FromResult(FileClipboardPublication.Refused);
    }

    /// <summary>Acquires once for the displayed active destination and delegates transfer to the gateway.</summary>
    /// <param name="expected">The exact active listing captured by the input mapper.</param>
    /// <param name="port">The session's clipboard transport.</param>
    /// <param name="observer">Receives progress on the owning session.</param>
    /// <param name="cancellationToken">Cancels pending acquisition or transfer without rolling back effects.</param>
    /// <returns>The pane decision, or the current panes without acquisition if ownership changed.</returns>
    public Task<DualPaneSnapshot> PasteFilesAsync(
        PaneSnapshot expected, IFileClipboardPort port, ICommanderProgressObserver observer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(port);
        ArgumentNullException.ThrowIfNull(observer);
        return CanUseFileClipboard(expected)
            ? _panes.PasteAsync(port, observer, cancellationToken)
            : Task.FromResult(_panes.Current);
    }

    /// <summary>Reads one pane location unless another interaction owns modal input.</summary>
    public async Task<CommanderSnapshot> NavigateAsync(
        PaneSide side,
        FileSystemPath location,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(side);
        ArgumentNullException.ThrowIfNull(location);
        if (AnotherScopeOwnsInput())
        {
            return Current;
        }
        _ = await _panes.NavigateAsync(side, location, cancellationToken).ConfigureAwait(false);
        return Current;
    }

    private bool AnotherScopeOwnsInput()
    {
        return _bookmarks.IsNavigating ||
            _settings.Current.Editor != SettingsEditorState.Closed ||
            _scopes.AddressEditor.Current is not AddressEditorClosed ||
            _scopes.CommandPalette.Current is CommandPaletteOpen ||
            _scopes.WindowAdjustment.Current is WindowAdjustmentOpen ||
            _scopes.KeyboardHelp.Current is KeyboardHelpOpen ||
            _scopes.Locations.Current is not LocationsClosed ||
            _scopes.NameFilter.Current is not PaneFilterClosed;
    }

    /// <summary>Routes one typed intent to the single interaction owner in effect.</summary>
    public async Task<CommanderSnapshot> HandleAsync(
        UserIntent intent,
        ICommanderProgressObserver observer,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(intent);
        ArgumentNullException.ThrowIfNull(observer);
        if (CommandPaletteSession.IsContextRequest(intent))
        {
            return OpenContextMenu(intent);
        }
        if (_scopes.WindowAdjustment.Current is WindowAdjustmentOpen ||
            _scopes.KeyboardHelp.Current is KeyboardHelpOpen)
        {
            return Current;
        }
        if (_scopes.Locations.Current is not LocationsClosed)
        {
            return await HandleLocationsIntentAsync(intent, cancellationToken).ConfigureAwait(false);
        }
        if (_scopes.CommandPalette.Current is CommandPaletteOpen)
        {
            return await HandlePaletteIntentAsync(intent, observer, cancellationToken)
                .ConfigureAwait(false);
        }
        SettingsEditorState editor = _settings.Current.Editor;
        if (editor == SettingsEditorState.Open || editor is ColorSchemePickerOpen)
        {
            _ = _settings.HandleEditorIntentAsync(intent, observer, CancellationToken.None);
            return Current;
        }
        return editor == SettingsEditorState.Bookmarks
            ? await HandleBookmarksModalIntentAsync(intent, observer, cancellationToken)
                .ConfigureAwait(false)
            : await DispatchEditorOrIdleAsync(intent, observer, cancellationToken).ConfigureAwait(false);
    }

    private Task<CommanderSnapshot> DispatchEditorOrIdleAsync(
        UserIntent intent,
        ICommanderProgressObserver observer,
        CancellationToken cancellationToken)
    {
        return _scopes.AddressEditor.Current is not AddressEditorClosed
            ? HandleAddressIntentAsync(intent, observer, cancellationToken)
            : _scopes.NameFilter.Current is PaneFilterEditing
                ? Task.FromResult(ApplyPaneFilterDecision(_scopes.NameFilter.Validate(
                    intent, _panes.Current, FilterOwnership(_panes.Current))))
                : DispatchIdleIntentAsync(intent, observer, cancellationToken);
    }

    private async Task<CommanderSnapshot> HandleBookmarksModalIntentAsync(
        UserIntent intent,
        ICommanderProgressObserver observer,
        CancellationToken cancellationToken)
    {
        if (intent is BookmarkNavigationSelection managerNavigation)
        {
            await _bookmarks.NavigateManagerAsync(managerNavigation.Selection, observer, cancellationToken)
                .ConfigureAwait(false);
            return Current;
        }
        return HandleBookmarkIntent(intent, observer, cancellationToken);
    }

    private async Task<CommanderSnapshot> DispatchIdleIntentAsync(
        UserIntent intent,
        ICommanderProgressObserver observer,
        CancellationToken cancellationToken)
    {
        if (intent is PaneFilterEntryRequest filterEntry)
        {
            return HandlePaneFilterEntry(filterEntry);
        }
        if (intent is BookmarkShortcutSelection shortcut)
        {
            BookmarkEntry? bookmark = _settings.Current.Settings.Bookmarks.Find(shortcut.Slot);
            if (bookmark is not null)
            {
                await _bookmarks.NavigateDirectAsync(bookmark, observer, cancellationToken).ConfigureAwait(false);
            }
            return Current;
        }
        if (_bookmarks.IsNavigating && intent != UserIntent.Escape)
        {
            return Current;
        }
        if (intent == UserIntent.FocusAddress)
        {
            return await BeginAddressEditAsync(_panes.Current.ActiveSide, observer, cancellationToken)
                .ConfigureAwait(false);
        }
        if (intent is AddressFocusSubmission focusedAddress)
        {
            return await BeginAddressEditAsync(focusedAddress.Side, observer, cancellationToken)
                .ConfigureAwait(false);
        }
        if (intent == UserIntent.OpenLocations)
        {
            DualPaneSnapshot panes = _panes.Current;
            _ = await _scopes.Locations.OpenAsync(panes, PaletteOwnership(panes), cancellationToken)
                .ConfigureAwait(false);
            return Current;
        }
        return OpenScope(intent)
            ? Current
            : await DispatchPaneIntentAsync(intent, observer, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Opens the scope an intent names without waiting for anything, and reports whether the intent
    /// named one. A frozen interaction leaves the settings editor and the bookmark manager closed.
    /// </summary>
    private bool OpenScope(UserIntent intent)
    {
        DualPaneSnapshot panes = _panes.Current;
        InteractionOwnership ownership = PaletteOwnership(panes);
        Action? open = intent switch
        {
            _ when intent == UserIntent.OpenPaneFilter => () => _scopes.NameFilter.Open(panes, ownership),
            _ when intent == UserIntent.ClearPaneFilter => () => ApplyPaneFilterDecision(_scopes.NameFilter.Clear(panes, ownership)),
            _ when intent == UserIntent.OpenSettings => OpenSettingsEditor,
            _ when intent == UserIntent.OpenColorSchemes => OpenColorSchemePicker,
            _ when intent == UserIntent.OpenBookmarks => OpenBookmarkManager,
            _ when intent == UserIntent.OpenCommandPalette => () => _scopes.CommandPalette.Open(panes, CommandSurface.Palette, ownership),
            _ when intent == UserIntent.OpenWindowAdjustment => () => _scopes.WindowAdjustment.Open(panes.ActiveSide, ownership),
            _ when intent == UserIntent.OpenHelp => () => _scopes.KeyboardHelp.Open(panes.ActiveSide, ownership),
            _ => null,
        };
        open?.Invoke();
        return open is not null;
    }

    private void OpenSettingsEditor()
    {
        if (!_panes.IsFrozen)
        {
            _ = _settings.Open();
        }
    }

    private void OpenColorSchemePicker()
    {
        if (!_panes.IsFrozen)
        {
            _settings.OpenColorSchemes();
        }
    }

    private void OpenBookmarkManager()
    {
        if (!_bookmarks.IsInteractionFrozen)
        {
            _ = _settings.OpenBookmarks();
        }
    }

    private async Task<CommanderSnapshot> DispatchPaneIntentAsync(
        UserIntent intent,
        ICommanderProgressObserver observer,
        CancellationToken cancellationToken)
    {
        DualPaneSnapshot before = _panes.Current;
        PaneSide side = before.ActiveSide;
        DualPaneSnapshot after = await _panes.HandleAsync(intent, observer, cancellationToken).ConfigureAwait(false);
        if (PaneReducer.SortKeyRequestedBy(intent) is not null &&
            before.Of(side).Content is PaneContentListed previous &&
            after.Of(side).Content is PaneContentListed current &&
            previous.State.SortOrder != current.State.SortOrder)
        {
            _ = _settings.SavePaneSortOrderAsync(side, current.State.SortOrder, observer, CancellationToken.None);
        }
        return Current;
    }

    /// <summary>
    /// Decides one qualified window adjustment and returns the plan the host applies exactly once.
    /// It is the mode's declared synchronous input route: it awaits nothing, allocates no
    /// asynchronous work, and reads and writes only the window-adjustment scope, so it stays
    /// correct on every key-repeat event while a pane read is pending.
    /// </summary>
    /// <param name="request">Action qualified by the expected open state and a fresh placement.</param>
    /// <returns>The decided plan, or nothing to apply for a stale or closed mode.</returns>
    public WindowAdjustmentDecision AdjustWindow(WindowAdjustmentRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return _scopes.WindowAdjustment.Adjust(request);
    }

    /// <summary>Records the effect of one qualified transfer through the existing window scope owner.</summary>
    /// <param name="expected">Exact decided owner returned with the transfer plan.</param>
    /// <param name="effect">Observation made by the sole window adapter.</param>
    /// <returns>The current window-adjustment state; a stale receipt changes nothing.</returns>
    public WindowAdjustmentState ReportWindowTransfer(WindowAdjustmentOpen expected, WindowTransferEffect effect)
    {
        return _scopes.WindowAdjustment.ReportTransfer(expected, effect);
    }
    /// <summary>
    /// Leaves one qualified open window-adjustment mode and requests the one-time focus return. It
    /// reads no placement and cannot be refused, so the mode never traps the user.
    /// </summary>
    /// <param name="expected">Exact open state the caller last rendered.</param>
    /// <returns>The window-adjustment state current after this decision.</returns>
    public WindowAdjustmentState LeaveWindowAdjustment(WindowAdjustmentOpen expected)
    {
        ArgumentNullException.ThrowIfNull(expected);
        return _scopes.WindowAdjustment.Leave(expected);
    }

    /// <summary>
    /// Closes one qualified open keyboard help surface and requests the one-time focus return. It is
    /// the help's declared synchronous route: it awaits nothing and touches only the help scope, so a
    /// close is never refused while a pane read is pending (ADR-0076).
    /// </summary>
    /// <param name="expected">Exact open state the caller last rendered.</param>
    /// <returns>The keyboard help state current after this decision.</returns>
    public KeyboardHelpState CloseKeyboardHelp(KeyboardHelpOpen expected)
    {
        ArgumentNullException.ThrowIfNull(expected);
        return _scopes.KeyboardHelp.Close(expected);
    }

    /// <summary>After pane work drains, retire any suspended paste and always drain final settings.</summary>
    /// <param name="placement">Last normal placement, or absence when none could be captured.</param>
    /// <param name="observer">Receives the existing typed persistence outcome.</param>
    public async Task StopAsync(SavedWindowPlacement? placement, ISettingsProgressObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        try
        {
            await _panes.StopClipboardAsync().ConfigureAwait(true);
        }
        finally
        {
            await StopSettingsAsync(placement, observer).ConfigureAwait(false);
        }
    }

    private async Task StopSettingsAsync(SavedWindowPlacement? placement, ISettingsProgressObserver observer)
    {
        try
        {
            await _settings.SaveWindowPlacementAsync(placement, observer, CancellationToken.None).ConfigureAwait(false);
        }
        finally
        {
            await _settings.StopAsync().ConfigureAwait(false);
        }
    }

    private CommanderSnapshot HandleBookmarkIntent(
        UserIntent intent,
        ICommanderProgressObserver observer,
        CancellationToken cancellationToken)
    {
        if (intent == UserIntent.Escape)
        {
            _ = _settings.ApplyBookmarkEditorAction(
                BookmarkEditorAction.Cancel,
                ActivePaneBookmarkDefaults.From(_panes.Current),
                observer,
                cancellationToken);
            return Current;
        }
        if (intent is BookmarkEditorActionSubmission submission)
        {
            _ = _settings.ApplyBookmarkEditorAction(
                submission.Action,
                ActivePaneBookmarkDefaults.From(_panes.Current),
                observer,
                cancellationToken);
            return Current;
        }
        return Current;
    }

    private CommanderSnapshot OpenContextMenu(UserIntent intent)
    {
        DualPaneSnapshot before = _panes.Current;
        if (!CanAcquireContext(before) || CommandContextRequest.Create(intent, before) is not CommandContextRequest request)
        {
            return Current;
        }
        DualPaneSnapshot after = _panes.ApplyInteraction(request.Interaction);
        if (!ReferenceEquals(before.Of(request.Interaction.Side), after.Of(request.Interaction.Side)))
        {
            _ = _scopes.CommandPalette.Open(after, request.Surface, InteractionOwnership.ScopeOwnsInput);
        }
        return Current;
    }

    private bool CanAcquireContext(DualPaneSnapshot panes)
    {
        InteractionOwnership ownership = PaletteOwnership(panes);
        return ownership == InteractionOwnership.ScopeOwnsInput &&
            !_bookmarks.IsNavigating &&
            _scopes.WindowAdjustment.Current is not WindowAdjustmentOpen &&
            _scopes.KeyboardHelp.Current is not KeyboardHelpOpen &&
            _scopes.Locations.Current is LocationsClosed &&
            _scopes.CommandPalette.CanAcquireContext(panes, ownership);
    }

    /// <summary>
    /// Routes one intent to the open or loading Locations picker and performs the one navigation an
    /// accepted selection names, after the picker has already closed.
    /// </summary>
    private async Task<CommanderSnapshot> HandleLocationsIntentAsync(
        UserIntent intent,
        CancellationToken cancellationToken)
    {
        LocationsValidation validation = _scopes.Locations.Validate(intent, PaletteOwnership(_panes.Current));
        if (validation is LocationTargetAccepted accepted)
        {
            _ = await _panes.NavigateAsync(accepted.Side, accepted.Target, cancellationToken)
                .ConfigureAwait(false);
        }
        return Current;
    }

    private async Task<CommanderSnapshot> HandlePaletteIntentAsync(
        UserIntent intent,
        ICommanderProgressObserver observer,
        CancellationToken cancellationToken)
    {
        DualPaneSnapshot panes = _panes.Current;
        CommandPaletteValidation validation = _scopes.CommandPalette.Validate(
            intent,
            panes,
            PaletteOwnership(panes));
        return validation is CommandPaletteIntentAccepted accepted
            ? await DispatchIdleIntentAsync(accepted.Intent, observer, cancellationToken)
                .ConfigureAwait(false)
            : Current;
    }

    private InteractionOwnership PaletteOwnership(DualPaneSnapshot panes)
    {
        return _scopes.NameFilter.Current is PaneFilterClosed
            ? FilterOwnership(panes)
            : InteractionOwnership.AnotherScopeOwnsInput;
    }

    private InteractionOwnership FilterOwnership(DualPaneSnapshot panes)
    {
        return _settings.Current.Editor == SettingsEditorState.Closed &&
            _scopes.AddressEditor.Current is AddressEditorClosed && !_bookmarks.IsNavigating &&
            panes.CanInteractWithPanes
                ? InteractionOwnership.ScopeOwnsInput
                : InteractionOwnership.AnotherScopeOwnsInput;
    }

    private CommanderSnapshot HandlePaneFilterEntry(PaneFilterEntryRequest request)
    {
        DualPaneSnapshot before = _panes.Current;
        InteractionOwnership ownership = PaletteOwnership(before);
        if (ownership == InteractionOwnership.AnotherScopeOwnsInput)
        {
            return Current;
        }
        DualPaneSnapshot after = _panes.ApplyInteraction(request.Interaction);
        if (ReferenceEquals(before.Of(request.Interaction.Side), after.Of(request.Interaction.Side)))
        {
            return Current;
        }
        if (request.Action == PaneFilterEntryAction.Open)
        {
            _scopes.NameFilter.Open(after, ownership);
            return Current;
        }
        return ApplyPaneFilterDecision(_scopes.NameFilter.Clear(after, ownership));
    }

    private CommanderSnapshot ApplyPaneFilterDecision(PaneFilterValidation validation)
    {
        if (validation is PaneFilterQueryAccepted accepted)
        {
            DualPaneSnapshot after = _panes.ApplyNameFilter(
                accepted.Editor.Side, accepted.Editor.SourcePane, accepted.Query);
            _scopes.NameFilter.Reconcile(accepted, after.Of(accepted.Editor.Side));
        }
        return Current;
    }

    private async Task<CommanderSnapshot> HandleAddressIntentAsync(
        UserIntent intent,
        ICommanderProgressObserver observer,
        CancellationToken cancellationToken)
    {
        if (intent is AddressFocusSubmission focusedAddress)
        {
            return await BeginAddressEditAsync(focusedAddress.Side, observer, cancellationToken)
                .ConfigureAwait(false);
        }
        if (_scopes.AddressEditor.Validate(intent, AddressOwnership()) is not AddressTargetAccepted accepted)
        {
            return Current;
        }
        _ = await _panes.NavigateAsync(accepted.Side, accepted.Target, cancellationToken)
            .ConfigureAwait(false);
        return Current;
    }

    private async Task<CommanderSnapshot> BeginAddressEditAsync(
        PaneSide side,
        ICommanderProgressObserver observer,
        CancellationToken cancellationToken)
    {
        DualPaneSnapshot panes = _panes.Current;
        if (_scopes.AddressEditor.Admit(panes, side, AddressOwnership()) is not AddressEditAdmitted admitted)
        {
            return Current;
        }
        if (panes.ActiveSide != side)
        {
            _ = await _panes.HandleAsync(UserIntent.ActivateOtherPane, observer, cancellationToken)
                .ConfigureAwait(false);
        }
        _ = _scopes.AddressEditor.Open(admitted);
        return Current;
    }

    private InteractionOwnership AddressOwnership()
    {
        return _panes.IsFrozen || _panes.Current.HasReadInProgress
            ? InteractionOwnership.AnotherScopeOwnsInput
            : InteractionOwnership.ScopeOwnsInput;
    }
}
