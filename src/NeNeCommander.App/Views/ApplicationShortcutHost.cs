using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Infrastructure.Windows.Launching;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.App.Views;

internal sealed class ApplicationShortcutHost
{
    private readonly CommanderWindow _window;
    private readonly CommanderSession _session;
    private readonly WindowsShortcutSources _sources;
    private readonly WindowsRegisteredApps _apps;
    private readonly WindowsForegroundToggle _toggle;
    private readonly Action<Exception> _defect;
    private readonly AsyncWorkOwner _work;
    private readonly ViewTextResources _text;
    private readonly Button _button;
    private readonly TextBlock _status;
    private readonly LiveStatusText _notice;
    private readonly FooterDeadline _deadline;
    private ShortcutCatalog _current;
    private bool _stopped;

    internal ApplicationShortcutHost(CommanderWindow window, CommanderSession session,
        WindowsShellFileLauncher launcher, Action<Exception> defect)
    {
        _window = window;
        _session = session;
        _sources = launcher.Shortcuts;
        _apps = new WindowsRegisteredApps(launcher);
        _defect = defect;
        _work = new AsyncWorkOwner(defect);
        _current = session.Current.Settings.Settings.Shortcuts;
        FrameworkElement root = (FrameworkElement)window.Content;
        _text = (ViewTextResources)root.Resources["ViewTextResources"];
        _button = (Button)root.FindName("SettingsApplications");
        _status = (TextBlock)root.FindName("ApplicationNotice");
        _notice = new LiveStatusText(_status);
        _deadline = new FooterDeadline(_status.DispatcherQueue, ClearNotice);
        _button.Click += Open;
        _toggle = new WindowsForegroundToggle(WinRT.Interop.WindowNative.GetWindowHandle(window),
            Notify, chord => Editor?.RecordCurrent(chord) == true);
        if (_toggle.Reserve(_current.Toggle))
        {
            _toggle.Commit(_current.Toggle);
        }
        else
        {
            Notify("ShortcutUnavailable");
        }
        window.Activated += Activated;
    }

    internal ShortcutEditor? Editor { get; private set; }

    private void Activated(object sender, WindowActivatedEventArgs args)
    {
        if (args.WindowActivationState == WindowActivationState.Deactivated)
        {
            _toggle.ClearReturn();
        }
    }

    private void Open(object sender, RoutedEventArgs args)
    {
        _ = _work.TryStart(EditAsync);
    }

    private async Task EditAsync(CancellationToken token)
    {
        Editor = new ShortcutEditor(_text, _current, _button.XamlRoot, _defect);
        try
        {
            token.ThrowIfCancellationRequested();
            Editor.Dialog.PreviewKeyDown += _window.KeyboardRoute.LauncherKey;
            Editor.Dialog.CharacterReceived += _window.KeyboardRoute.LauncherCharacter;
            await Editor.ShowAsync(_sources, SaveAsync);
        }
        finally
        {
            Editor.Dialog.PreviewKeyDown -= _window.KeyboardRoute.LauncherKey;
            Editor.Dialog.CharacterReceived -= _window.KeyboardRoute.LauncherCharacter;
            Editor = null;
            if (!_stopped && _button.IsLoaded)
            {
                _ = _button.Focus(FocusState.Keyboard);
            }
        }
    }

    private async Task<string?> SaveAsync(ShortcutCatalog chosen, CancellationToken token)
    {
        if (_stopped || !_toggle.Reserve(chosen.Toggle))
        {
            return "ShortcutUnavailable";
        }
        try
        {
            CommanderSnapshot after = await _session.HandleAsync(new ShortcutSelection(chosen), _window, token);
            if (!ReferenceEquals(after.Settings.Settings.Shortcuts, chosen) ||
                after.Settings.Persistence != SettingsPersistenceState.Succeeded)
            {
                return "ShortcutWriteFailed";
            }
            _current = chosen;
            _toggle.Commit(chosen.Toggle);
            return null;
        }
        finally
        {
            _toggle.Rollback();
        }
    }

    internal bool TryInvoke(KeyboardInput input, AppShortcut? key)
    {
        RegisteredApp? app = KeyboardIntentMapper.MapApplication(input, key, _current);
        if (app is null || _stopped)
        {
            return false;
        }
        if (input.RepeatState == KeyRepeatState.Initial && !_work.TryStart(token => ActivateAsync(app, token)))
        {
            Notify("AppBusy");
        }
        return true;
    }

    private async Task ActivateAsync(RegisteredApp app, CancellationToken token)
    {
        Notify("AppStarting");
        string? refusal = await _apps.InvokeAsync(app, token);
        if (_stopped)
        {
            return;
        }
        if (refusal is null)
        {
            string key = WindowsRegisteredApps.ActivationNotice(app, WinRT.Interop.WindowNative.GetWindowHandle(_window));
            Notify(key, ShortcutEditor.FileName(app.Path.CanonicalText));
        }
        else
        {
            Notify(refusal);
        }
    }

    private void Notify(string key)
    {
        Notify(key, null);
    }

    private void Notify(string key, string? application)
    {
        if (!_stopped)
        {
            _status.Visibility = Visibility.Visible;
            string message = _text.GetString(key);
            _notice.RenderNewResult(application is null ? message : application + "   " + message);
            _deadline.Start();
        }
    }

    private void ClearNotice()
    {
        _deadline.Cancel();
        _notice.RenderSilently(string.Empty);
        _status.Visibility = Visibility.Collapsed;
    }

    internal Task<WorkDrainState> StopAsync()
    {
        _stopped = true;
        ClearNotice();
        _window.Activated -= Activated;
        _button.Click -= Open;
        _toggle.Stop();
        Editor?.Close();
        return _work.StopAsync();
    }
}
