using System;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.ExceptionServices;
using Microsoft.UI.Xaml;
using NeNeCommander.App.Themes;
using NeNeCommander.App.Views;
using NeNeCommander.App.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;
using NeNeCommander.App.Windowing;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Identifiers;
using NeNeCommander.Application.Launching;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Settings;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Directories;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.FileOperations;
using NeNeCommander.Infrastructure.Windows.Identifiers;
using NeNeCommander.Infrastructure.Windows.Launching;
using NeNeCommander.Infrastructure.Windows.Settings;
using NeNeCommander.Infrastructure.Windows.Time;
using NeNeCommander.Infrastructure.Windows.Wsl;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander;

/// <summary>Owns the sole application composition root, the WinUI window lifetime, and the gateway it composes.</summary>
public sealed partial class CommanderApplication : Microsoft.UI.Xaml.Application, IDisposable
{
    /// <summary>
    /// Initial pane locations until drive discovery and persisted locations exist.
    /// They are parsed once here so no other layer interprets path text.
    /// </summary>
    private const string InitialLeftLocationText = "C:\\";

    private const string InitialRightLocationText = "C:\\Users";

    /// <summary>
    /// Visible rows assumed for half-page movement until the pane measures its own height.
    /// </summary>
    private const int AssumedVisibleRows = 20;

    private FileOperationGateway? _gateway;
    private WindowsFileClipboardPort? _clipboard;
    private ResourceDictionary? _schemeDictionary;
    private readonly WindowShutdownOwner _shutdownWork;
    private readonly AsyncWorkOwner _startupWork;
    private AppWindowCloseAdapter? _closeAdapter;
    private CommanderWindow? _window;
    private ApplicationShortcutHost? _applications;

    /// <summary>Initializes lifecycle owners; explicit XAML initialization waits for the startup settings.</summary>
    public CommanderApplication()
    {
        _startupWork = new AsyncWorkOwner(ReportDefect);
        _shutdownWork = new WindowShutdownOwner(ShutdownAsync, QueueFinalWindowClose, ReportDefect);
    }

    /// <summary>Composes the initial window from concrete boundary implementations.</summary>
    /// <param name="args">Framework launch details.</param>
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _ = _startupWork.TryStart(StartAsync);
    }

    /// <summary>Releases the composed gateway after admitted work has stopped.</summary>
    public void Dispose()
    {
        _gateway?.Dispose();
        _gateway = null;
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Reads settings and checks cancellation before explicit XAML, scheme and view
    /// initialization. This orders host-owned calls, not all framework resource evaluation.
    /// The lifecycle owner observes the task because a framework launch handler cannot await.
    /// </summary>
    private async Task StartAsync(CancellationToken cancellationToken)
    {
        WindowsLocalIoExecutionBoundary ioExecutionBoundary = new();
        WindowsIdentifierSource identifiers = new();
        WindowsLocalSettingsStore settingsStore = new(
            WindowsLocalSettingsLocation.Resolve(),
            ioExecutionBoundary,
            identifiers);
        SettingsReadOutcome settingsOutcome = await settingsStore.ReadAsync(cancellationToken).ConfigureAwait(true);
        cancellationToken.ThrowIfCancellationRequested();
        UserSettings settings = settingsOutcome is SettingsRead read ? read.Settings : UserSettings.Default;
        InitializeComponent();
        ApplyColorScheme(settings.Display.ColorScheme);
        SettingsSession settingsSession = new(settingsStore, settingsOutcome, ReportDefect);
        _window = CreateWindow(settings, ioExecutionBoundary, settingsSession, identifiers);
        _window.ColorSchemeChanged += OnColorSchemeChanged;
        ApplyElementTheme(_window, settings.Display.ColorScheme.Appearance);
        _closeAdapter = new AppWindowCloseAdapter(_window, OnWindowCloseRequested);
        _window.Activate();
    }

    /// <summary>
    /// Applies the selected closed scheme. The first call merges the one composition-root scheme
    /// dictionary before any view resolves a <c>StaticResource</c>. A later selection keeps that
    /// dictionary and its brush instances and copies the selected scheme's colors into them, because
    /// every element already holds a reference to those brushes; replacing the dictionary would leave
    /// the visible elements on the previous scheme (Issue #366).
    /// </summary>
    private void ApplyColorScheme(ColorScheme scheme)
    {
        ResourceDictionary selected = new()
        {
            Source = ColorSchemeResources.ResolveDictionaryAddress(scheme),
        };
        if (_schemeDictionary is null)
        {
            _schemeDictionary = selected;
            Resources.MergedDictionaries.Add(_schemeDictionary);
            return;
        }
        ColorSchemeResources.CopySchemeInPlace(selected, _schemeDictionary);
    }

    private static void ApplyElementTheme(Window window, ColorSchemeAppearance appearance)
    {
        ((FrameworkElement)window.Content).RequestedTheme = ColorSchemeResources.ResolveElementTheme(appearance);
    }

    /// <summary>
    /// Composes the window over the concrete boundary implementations. The persisted hidden-item
    /// visibility is passed to each pane session because it is part of pane state, not an observer:
    /// the pane needs it before its first read, and after that the state itself owns it.
    /// </summary>
    /// <param name="settings">Complete preferences composed into the two initial pane configurations.</param>
    /// <param name="ioExecutionBoundary">Shared scheduler for synchronous Windows filesystem work.</param>
    /// <param name="settingsSession">Sole settings state and write owner.</param>
    /// <param name="identifiers">Shared source of untrusted operation candidate identifiers.</param>
    private CommanderWindow CreateWindow(
        UserSettings settings,
        WindowsLocalIoExecutionBoundary ioExecutionBoundary,
        SettingsSession settingsSession,
        IIdentifierSource identifiers)
    {
        StopwatchClock clock = new();
        KeyboardIntentMapper keyboardIntentMapper = new(clock);
        ProviderDirectoryReadPort directoryReader = new(ioExecutionBoundary);
        WindowsShellFileLauncher fileLauncher = new(ioExecutionBoundary);
        VisiblePageCapacity capacity = CreateVisiblePageCapacity();
        _gateway = new FileOperationGateway(new ProviderFileOperationPort(ioExecutionBoundary, identifiers));
        DualPaneSession panes = new(
            CreatePaneSession(directoryReader, fileLauncher, PaneSessionConfiguration.Create(
                capacity, DirectoryListing.EntryBoundaryLimit, settings.Display.HiddenItemVisibility, settings.PaneSortOrders.Left)),
            CreatePaneSession(directoryReader, fileLauncher, PaneSessionConfiguration.Create(
                capacity, DirectoryListing.EntryBoundaryLimit, settings.Display.HiddenItemVisibility, settings.PaneSortOrders.Right)),
            _gateway);
        WslDistributionCatalog distributions = new();
        AddressEditorSession address = new(directoryReader, WindowsDriveCatalog.ForAddress(ioExecutionBoundary), distributions, WslDistributionCatalog.Running());
        LocationsSession locations = new(new WindowsDriveCatalog(ioExecutionBoundary), distributions);
        TransientScopeOwners scopes = new(new PaneScopeOwners(address, locations, new PaneFilterSession()), new SelectionSession(new WindowsDescendantSearchPort(ioExecutionBoundary)), new WindowAdjustmentSession(), new KeyboardHelpSession());
        CommanderSession session = new(panes, settingsSession, scopes, new CommanderBookmarkCommands(panes, settingsSession));
        CommanderWindowDependencies dependencies = CommanderWindowDependencies.Create(
            keyboardIntentMapper,
            CommanderWindowServices.Create(session, new WindowsContentPreviewPort(), ContentPreviewDefaults.Create()),
            ReportDefect, TimeZoneInfo.Local);
        CommanderWindow window = new(
            dependencies,
            ParseInitialLocation(InitialLeftLocationText),
            ParseInitialLocation(InitialRightLocationText),
            () => _clipboard ??= new WindowsFileClipboardPort());
        _applications = new ApplicationShortcutHost(window, session, fileLauncher, ReportDefect);
        window.KeyboardRoute.Applications = _applications;
        return window;
    }

    private void OnColorSchemeChanged(object? _, ColorSchemeChangedEventArgs args)
    {
        ApplyColorScheme(args.Scheme);
        if (_window is not null)
        {
            ApplyElementTheme(_window, args.Scheme.Appearance);
        }
    }

    private static PaneSession CreatePaneSession(
        IDirectoryReadPort directoryReader,
        IFileLauncher fileLauncher,
        PaneSessionConfiguration configuration)
    {
        return new PaneSession(directoryReader,
            fileLauncher,
            configuration);
    }

    private void OnWindowCloseRequested()
    {
        _ = _shutdownWork.RequestClose();
    }

    private void QueueFinalWindowClose()
    {
        CommanderWindow window = _window ?? throw new InvalidOperationException("The closing window is unavailable.");
        if (!window.DispatcherQueue.TryEnqueue(() =>
            {
                _closeAdapter?.Detach();
                _closeAdapter = null;
                window.Close();
            }))
        {
            throw new InvalidOperationException("The closing window dispatcher refused the final close.");
        }
    }

    private async Task<WorkDrainState> ShutdownAsync()
    {
        WorkDrainState window = WorkDrainState.NoObservedTaskDefect;
        WorkDrainState startup = WorkDrainState.NoObservedTaskDefect;
        try
        {
            if (_window is not null)
            {
                _window.ColorSchemeChanged -= OnColorSchemeChanged;
                WorkDrainState shortcuts = _applications is null ? WorkDrainState.NoObservedTaskDefect :
                    await _applications.StopAsync().ConfigureAwait(true);
                window = WorkDrainState.Combine(shortcuts, await _window.StopAsync().ConfigureAwait(true));
            }
        }
        finally
        {
            try
            {
                startup = await _startupWork.StopAsync().ConfigureAwait(true);
            }
            finally
            {
                await ReleaseServicesAsync().ConfigureAwait(true);
            }
        }
        return WorkDrainState.Combine(window, startup);
    }

    private async Task ReleaseServicesAsync()
    {
        try
        {
            if (_clipboard is not null)
            {
                await _clipboard.DisposeAsync().ConfigureAwait(true);
            }
        }
        finally
        {
            Dispose();
        }
    }

    private static void ReportDefect(Exception defect)
    {
        ExceptionDispatchInfo.Capture(defect).Throw();
    }

    private static FileSystemPath ParseInitialLocation(string text)
    {
        return FileSystemPath.Parse(text) is PathParseSuccess location
            ? location.Path
            : throw new InvalidOperationException("The composed initial location is not a valid path.");
    }

    private static VisiblePageCapacity CreateVisiblePageCapacity()
    {
        return VisiblePageCapacity.Create(AssumedVisibleRows) is VisiblePageCapacityAccepted accepted
            ? accepted.Capacity
            : throw new InvalidOperationException("The composed visible-row capacity is not valid.");
    }
}
