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
    private readonly InfoBar _status;
    private ShortcutEditor? _editor;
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
        _status = (InfoBar)root.FindName("ApplicationNotice");
        _button.Click += Open;
        _toggle = new WindowsForegroundToggle(WinRT.Interop.WindowNative.GetWindowHandle(window),
            () => Notify("AppFocusDenied"), chord => _editor?.RecordCurrent(chord) == true);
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
        _editor = new ShortcutEditor(_text, _current, _button.XamlRoot, _defect);
        try
        {
            token.ThrowIfCancellationRequested();
            await _editor.ShowAsync(_sources, SaveAsync);
        }
        finally
        {
            _editor = null;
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
        if (input.RepeatState == KeyRepeatState.Initial)
        {
            _ = _work.TryStart(token => ActivateAsync(app, token));
        }
        return true;
    }

    private async Task ActivateAsync(RegisteredApp app, CancellationToken token)
    {
        string? refusal = await _apps.InvokeAsync(app, token);
        if (refusal is not null)
        {
            Notify(refusal);
        }
    }

    private void Notify(string key)
    {
        if (!_stopped)
        {
            _status.Message = _text.GetString(key);
            _status.IsOpen = true;
        }
    }

    internal Task<WorkDrainState> StopAsync()
    {
        _stopped = true;
        _window.Activated -= Activated;
        _button.Click -= Open;
        _toggle.Stop();
        _editor?.Close();
        return _work.StopAsync();
    }
}
