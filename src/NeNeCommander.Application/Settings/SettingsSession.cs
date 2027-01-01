using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Bookmarks;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Windowing;

namespace NeNeCommander.Application.Settings;

/// <summary>
/// Owns the current settings selection, modal editor state, and one ordered write queue. A choice
/// becomes session state before I/O; an older completion never replaces a newer choice.
/// </summary>
public sealed class SettingsSession
{
    private readonly Lock _sync = new();
    private readonly Action<Exception> _defectObserver;
    private readonly BookmarkEditorSession _bookmarkEditor = new();
    private readonly ISettingsStore _store;
    private SettingsEditorState _editor;
    private SettingsPersistenceState _persistence;
    private UserSettings _settings;
    private ShortcutCatalog _savedShortcuts;
    private Task _writeTail;
    private long _revision;
    private bool _stopped;

    /// <summary>Initializes the owner from the one startup read outcome.</summary>
    /// <param name="store">Sole settings boundary.</param>
    /// <param name="initialOutcome">Startup read outcome retained for diagnostics.</param>
    /// <param name="defectObserver">Host callback that observes unexpected queued-write faults.</param>
    public SettingsSession(
        ISettingsStore store,
        SettingsReadOutcome initialOutcome,
        Action<Exception> defectObserver)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(initialOutcome);
        ArgumentNullException.ThrowIfNull(defectObserver);
        _store = store;
        _defectObserver = defectObserver;
        _settings = initialOutcome is SettingsRead read ? read.Settings : UserSettings.Default;
        _savedShortcuts = _settings.Shortcuts;
        _editor = SettingsEditorState.Closed;
        _persistence = initialOutcome is SettingsRejected rejected
            ? SettingsPersistenceState.StartupRejected(rejected.Kind)
            : SettingsPersistenceState.Succeeded;
        _writeTail = Task.CompletedTask;
    }

    /// <summary>Gets the current immutable settings interaction state.</summary>
    public SettingsSnapshot Current
    {
        get
        {
            lock (_sync)
            {
                return Snapshot();
            }
        }
    }

    /// <summary>Opens the settings modal without changing any preference.</summary>
    /// <returns>The current open snapshot.</returns>
    public SettingsSnapshot Open()
    {
        lock (_sync)
        {
            _editor = SettingsEditorState.Open;
            return Snapshot();
        }
    }

    internal void OpenColorSchemes()
    {
        lock (_sync)
        {
            if (_editor == SettingsEditorState.Open || _editor == SettingsEditorState.Closed)
            {
                _editor = new ColorSchemePickerOpen(_editor);
            }
        }
    }

    /// <summary>Opens the bookmark catalog editor without changing metadata.</summary>
    public SettingsSnapshot OpenBookmarks()
    {
        lock (_sync)
        {
            _bookmarkEditor.Open();
            _editor = SettingsEditorState.Bookmarks;
            return Snapshot();
        }
    }

    /// <summary>Closes the settings modal without rolling back save-on-change selections.</summary>
    /// <returns>The current closed snapshot.</returns>
    public SettingsSnapshot Close()
    {
        lock (_sync)
        {
            _bookmarkEditor.Close();
            _editor = SettingsEditorState.Closed;
            return Snapshot();
        }
    }

    internal Task HandleEditorIntentAsync(
        UserIntent intent,
        ISettingsProgressObserver observer,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(intent);
        ArgumentNullException.ThrowIfNull(observer);
        if (Current.Editor is ColorSchemePickerOpen)
        {
            return HandleColorSchemePickerAsync(intent, observer, cancellationToken);
        }
        if (intent == UserIntent.OpenColorSchemes)
        {
            OpenColorSchemes();
            return Task.CompletedTask;
        }
        if (intent == UserIntent.Escape)
        {
            _ = Close();
            return Task.CompletedTask;
        }
        return intent switch
        {
            ShortcutSelection shortcuts => SaveShortcutsAsync(shortcuts.Catalog, observer, cancellationToken),
            ColorSchemeSelection selection =>
                SelectColorSchemeAsync(selection.Scheme, observer, cancellationToken),
            LaunchHiddenItemVisibilitySelection selection =>
                SelectLaunchHiddenItemVisibilityAsync(selection.Visibility, observer, cancellationToken),
            InterfaceLanguageSelection selection =>
                SelectInterfaceLanguageAsync(selection.Language, observer, cancellationToken),
            KeyHintVisibilitySelection selection =>
                SelectKeyHintVisibilityAsync(selection.Visibility, observer, cancellationToken),
            _ => Task.CompletedTask,
        };
    }

    private Task HandleColorSchemePickerAsync(
        UserIntent intent,
        ISettingsProgressObserver observer,
        CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            if (intent is ColorSchemePickerCancellation cancel && ReferenceEquals(_editor, cancel.ExpectedState))
            {
                _editor = cancel.ExpectedState.ReturnTo;
            }
            if (intent is ColorSchemePickerSubmission submit && ReferenceEquals(_editor, submit.ExpectedState))
            {
                _editor = submit.ExpectedState.ReturnTo;
                return submit.Scheme == _settings.Display.ColorScheme
                    ? Task.CompletedTask
                    : SelectColorSchemeAsync(submit.Scheme, observer, cancellationToken);
            }
            return Task.CompletedTask;
        }
    }

    internal Task SavePaneSortOrderAsync(
        PaneSide side,
        PaneSortOrder order,
        ISettingsProgressObserver observer,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(side);
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(observer);
        lock (_sync)
        {
            PaneSortPreferences previous = _settings.PaneSortOrders;
            PaneSortPreferences preferences = side == PaneSide.Left
                ? PaneSortPreferences.Create(order, previous.Right)
                : PaneSortPreferences.Create(previous.Left, order);
            return QueueWrite(
                UserSettings.Create(_settings.Display, _settings.Bookmarks, preferences, _settings.WindowPlacement),
                observer,
                cancellationToken);
        }
    }

    /// <summary>Selects and queues one approved color scheme.</summary>
    /// <param name="scheme">Approved scheme.</param>
    /// <param name="observer">Receives the state current after this write completes.</param>
    /// <param name="cancellationToken">Token observed before this write mutates storage.</param>
    /// <returns>A task completing after this revision's ordered write attempt.</returns>
    /// <exception cref="InvalidOperationException">The session has already stopped.</exception>
    public Task SelectColorSchemeAsync(
        ColorScheme scheme,
        ISettingsProgressObserver observer,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(scheme);
        ArgumentNullException.ThrowIfNull(observer);
        lock (_sync)
        {
            return QueueWrite(
                UserSettings.Create(DisplayPreferences.Create(scheme, _settings.Display.HiddenItemVisibility, _settings.Display.KeyHintVisibility, _settings.Display.InterfaceLanguage), _settings.Bookmarks, _settings.PaneSortOrders, _settings.WindowPlacement),
                observer,
                cancellationToken);
        }
    }

    /// <summary>Selects and queues the next-launch hidden-item default.</summary>
    /// <param name="visibility">Closed launch default.</param>
    /// <param name="observer">Receives the state current after this write completes.</param>
    /// <param name="cancellationToken">Token observed before this write mutates storage.</param>
    /// <returns>A task completing after this revision's ordered write attempt.</returns>
    /// <exception cref="InvalidOperationException">The session has already stopped.</exception>
    public Task SelectLaunchHiddenItemVisibilityAsync(
        HiddenItemVisibility visibility,
        ISettingsProgressObserver observer,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(visibility);
        ArgumentNullException.ThrowIfNull(observer);
        lock (_sync)
        {
            return QueueWrite(
                UserSettings.Create(DisplayPreferences.Create(_settings.Display.ColorScheme, visibility, _settings.Display.KeyHintVisibility, _settings.Display.InterfaceLanguage), _settings.Bookmarks, _settings.PaneSortOrders, _settings.WindowPlacement),
                observer,
                cancellationToken);
        }
    }

    /// <summary>Selects and queues the normal footer hint visibility without rolling back on failure.</summary>
    /// <param name="visibility">Closed footer visibility.</param>
    /// <param name="observer">Receives the state current after this write completes.</param>
    /// <param name="cancellationToken">Token observed before this write mutates storage.</param>
    /// <returns>A task completing after this revision's ordered write attempt.</returns>
    /// <exception cref="InvalidOperationException">The session has already stopped.</exception>
    public Task SelectKeyHintVisibilityAsync(
        KeyHintVisibility visibility,
        ISettingsProgressObserver observer,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(visibility);
        ArgumentNullException.ThrowIfNull(observer);
        lock (_sync)
        {
            DisplayPreferences display = DisplayPreferences.Create(
                _settings.Display.ColorScheme, _settings.Display.HiddenItemVisibility, visibility, _settings.Display.InterfaceLanguage);
            return QueueWrite(
                UserSettings.Create(display, _settings.Bookmarks, _settings.PaneSortOrders, _settings.WindowPlacement),
                observer,
                cancellationToken);
        }
    }

    /// <summary>Selects the interface language immediately and queues its existing complete settings value.</summary>
    /// <param name="language">Shipped language or the platform default.</param>
    /// <param name="observer">Receives the state current after this write completes.</param>
    /// <param name="cancellationToken">Token observed before this write mutates storage.</param>
    /// <returns>A task completing after this revision's ordered write attempt.</returns>
    /// <exception cref="InvalidOperationException">The session has already stopped.</exception>
    public Task SelectInterfaceLanguageAsync(
        InterfaceLanguage language,
        ISettingsProgressObserver observer,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(language);
        ArgumentNullException.ThrowIfNull(observer);
        lock (_sync)
        {
            DisplayPreferences display = DisplayPreferences.Create(
                _settings.Display.ColorScheme, _settings.Display.HiddenItemVisibility,
                _settings.Display.KeyHintVisibility, language);
            return QueueWrite(
                UserSettings.Create(display, _settings.Bookmarks, _settings.PaneSortOrders, _settings.WindowPlacement),
                observer,
                cancellationToken);
        }
    }

    /// <summary>Accepts and queues one complete bookmark catalog while preserving preferences.</summary>
    /// <param name="catalog">Complete validated replacement catalog.</param>
    /// <param name="observer">Receives the state current after this write completes.</param>
    /// <param name="cancellationToken">Token observed before this write mutates storage.</param>
    /// <returns>A task completing after this revision's ordered write attempt.</returns>
    /// <exception cref="InvalidOperationException">The session has already stopped.</exception>
    internal Task SaveBookmarkCatalogAsync(
        BookmarkCatalog catalog,
        ISettingsProgressObserver observer,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(observer);
        lock (_sync)
        {
            return QueueWrite(
                UserSettings.Create(
                    _settings.Display,
                    catalog, _settings.PaneSortOrders, _settings.WindowPlacement),
                observer,
                cancellationToken);
        }
    }

    internal Task ApplyBookmarkEditorAction(
        BookmarkEditorAction action,
        BookmarkRegistrationDefaults defaults,
        ISettingsProgressObserver observer,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(defaults);
        ArgumentNullException.ThrowIfNull(observer);
        lock (_sync)
        {
            if (_stopped)
            {
                throw new InvalidOperationException(
                    "Settings persistence cannot restart after shutdown.");
            }
            BookmarkEditorTransition transition = _bookmarkEditor.Apply(
                action,
                _settings.Bookmarks,
                defaults);
            if (transition is BookmarkEditorTransition.CloseRequested)
            {
                _bookmarkEditor.Close();
                _editor = SettingsEditorState.Closed;
                return Task.CompletedTask;
            }
            return transition is BookmarkEditorTransition.CatalogChanged changed
                ? QueueWrite(
                    UserSettings.Create(
                        _settings.Display,
                        changed.Catalog, _settings.PaneSortOrders, _settings.WindowPlacement),
                    observer,
                    cancellationToken)
                : Task.CompletedTask;
        }
    }

    internal BookmarkNavigationStart BeginBookmarkNavigation(BookmarkSelection selection)
    {
        ArgumentNullException.ThrowIfNull(selection);
        lock (_sync)
        {
            BookmarkSelection? current = _settings.Bookmarks.Select(selection.Key);
            return current is not null && _settings.Bookmarks.Matches(selection) &&
                _bookmarkEditor.BeginNavigation(current, _settings.Bookmarks)
                ? new BookmarkNavigationStart.Accepted(current.Entry)
                : new BookmarkNavigationStart.Rejected();
        }
    }

    internal void FinishBookmarkNavigationSucceeded()
    {
        lock (_sync)
        {
            _bookmarkEditor.FinishNavigationSucceeded();
            _editor = SettingsEditorState.Closed;
        }
    }

    internal void FinishBookmarkNavigationFailed(PaneActivity reason)
    {
        ArgumentNullException.ThrowIfNull(reason);
        lock (_sync)
        {
            _bookmarkEditor.FinishNavigationFailed(reason);
        }
    }

    internal Task SaveWindowPlacementAsync(
        SavedWindowPlacement? placement,
        ISettingsProgressObserver observer,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(observer);
        lock (_sync)
        {
            return placement is null || placement == _settings.WindowPlacement ||
                _persistence is SettingsPersistenceStartupRejected
                ? Task.CompletedTask
                : QueueWrite(
                    UserSettings.Create(_settings.Display, _settings.Bookmarks, _settings.PaneSortOrders, placement),
                    observer,
                    cancellationToken);
        }
    }

    /// <summary>Awaits the ordered queue through linearized shutdown and then closes it.</summary>
    public async Task StopAsync()
    {
        while (true)
        {
            Task tail;
            lock (_sync)
            {
                if (_stopped)
                {
                    return;
                }
                tail = _writeTail;
            }
            await AwaitCompletionAsync(tail).ConfigureAwait(false);
            lock (_sync)
            {
                if (ReferenceEquals(tail, _writeTail))
                {
                    _stopped = true;
                    return;
                }
            }
        }
    }

    internal Task SubmitEditorAsync(UserIntent intent, ISettingsProgressObserver observer)
    {
        Task write = HandleEditorIntentAsync(intent, observer, CancellationToken.None);
        return intent is ShortcutSelection ? write : Task.CompletedTask;
    }

    private Task SaveShortcutsAsync(ShortcutCatalog catalog, ISettingsProgressObserver observer, CancellationToken cancellationToken)
    {
        lock (_sync)
        {
            return _stopped || _editor != SettingsEditorState.Open || _persistence is SettingsPersistenceStartupRejected
                ? Task.CompletedTask
                : QueueWrite(_settings, observer, cancellationToken, catalog);
        }
    }

    private Task QueueWrite(
        UserSettings settings,
        ISettingsProgressObserver observer,
        CancellationToken cancellationToken,
        ShortcutCatalog? shortcuts = null)
    {
        if (_stopped)
        {
            throw new InvalidOperationException("Settings persistence cannot restart after shutdown.");
        }
        _settings = settings.WithShortcuts(shortcuts ?? _settings.Shortcuts);
        _persistence = SettingsPersistenceState.Pending;
        long revision = ++_revision;
        Task predecessor = _writeTail;
        Task write = PersistAfterAsync(
            predecessor,
            new QueuedRevision(_settings, revision),
            observer,
            cancellationToken);
        _writeTail = SettingsWriteCompletion.Observe(write, _defectObserver);
        return write;
    }

    private async Task PersistAfterAsync(
        Task predecessor,
        QueuedRevision queued,
        ISettingsProgressObserver observer,
        CancellationToken cancellationToken)
    {
        // Completion, rather than success, orders revisions. The queue-owned predecessor has
        // synchronously reported any write defect before its completion source releases this revision.
        await AwaitCompletionAsync(predecessor).ConfigureAwait(false);

        SettingsWriteOutcome outcome;
        try
        {
            outcome = await _store.WriteAsync(queued.Settings, cancellationToken).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            CompleteRevision(queued.Revision, SettingsPersistenceState.Cancelled);
            observer.SettingsProgressed(Current);
            throw;
        }

        SettingsPersistenceState persistence = outcome is SettingsWriteRejected rejected
            ? SettingsPersistenceState.Failed(rejected)
            : SettingsPersistenceState.Succeeded;
        CompleteRevision(queued.Revision, persistence);
        observer.SettingsProgressed(Current);
    }

    private void CompleteRevision(long revision, SettingsPersistenceState persistence)
    {
        lock (_sync)
        {
            if (revision == _revision)
            {
                _persistence = persistence;
                if (persistence == SettingsPersistenceState.Succeeded)
                {
                    _savedShortcuts = _settings.Shortcuts;
                }
                else
                {
                    _settings = _settings.WithShortcuts(_savedShortcuts);
                }
            }
        }
    }

    private static async Task AwaitCompletionAsync(Task task)
    {
        _ = await Task.WhenAny(task).ConfigureAwait(false);
        _ = task.Exception;
    }

    private SettingsSnapshot Snapshot()
    {
        return new SettingsSnapshot(_settings, _editor, _bookmarkEditor.Current, _persistence);
    }

    /// <summary>One queued selection and the revision number that may still complete it.</summary>
    private sealed record QueuedRevision
    {
        internal QueuedRevision(UserSettings settings, long revision)
        {
            Settings = settings;
            Revision = revision;
        }

        internal UserSettings Settings { get; }

        internal long Revision { get; }
    }

}
