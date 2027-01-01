using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using NeNeCommander.Application.Settings;
using NeNeCommander.Infrastructure.Windows.Launching;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.App.Views;

internal sealed class ShortcutEditor
{
    private readonly ViewTextResources _text;
    private readonly ShortcutRecorder _toggle;
    private readonly ListView _items = new() { MaxHeight = Gap * 14 };
    private readonly TextBlock _empty = new() { TextWrapping = TextWrapping.Wrap };
    private readonly Button _remove = new();
    private readonly ScrollViewer _form = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Visible, IsTabStop = false };
    private readonly Grid _body = new() { RowSpacing = Gap };
    private Func<ShortcutCatalog, CancellationToken, Task<string?>> _save = null!;
    private bool _saving;
    private bool _closing;
    private readonly TextBlock _mode = new() { TextWrapping = TextWrapping.Wrap };
    private readonly TextBox _path = new();
    private readonly ShortcutRecorder _key;
    private readonly CheckBox _reuse = new();
    private readonly CheckBox _onStart = new();
    private readonly CheckBox _onReuse = new();
    private readonly ShortcutPlacementView _position;
    private readonly TextBlock _status = new() { TextWrapping = TextWrapping.Wrap };
    private IReadOnlyList<RegisteredApp> _saved;
    private readonly ContentDialog _dialog;
    private readonly AsyncWorkOwner _capture;

    internal ShortcutEditor(ViewTextResources text, ShortcutCatalog current, XamlRoot root, Action<Exception> defect)
    {
        _text = text;
        _position = new ShortcutPlacementView(text);
        _toggle = new ShortcutRecorder(this, "ShortcutToggle");
        _key = new ShortcutRecorder(this, "ShortcutKey");
        _capture = new AsyncWorkOwner(defect);
        _saved = current.Apps;
        _toggle.Text = current.Toggle?.Label ?? string.Empty;
        _dialog = new ContentDialog
        {
            XamlRoot = root,
            Title = Label("ShortcutEditor"),
            Background = BrushFor("SurfacePaneBrush"),
            PrimaryButtonStyle = (Style)Microsoft.UI.Xaml.Application.Current.Resources["AccentButtonStyle"],
            PrimaryButtonText = Label("ShortcutSave"),
            CloseButtonText = Label("ShortcutCancel"),
            Content = _body,
        };
        Build();
        _dialog.Closing += (_, args) => args.Cancel = _saving && !_closing;
        _items.SelectionChanged += (_, _) => Load();
        _dialog.PrimaryButtonClick += (sender, args) =>
        {
            args.Cancel = true;
            _ = Begin(SaveAsync);
        };
        Reload(-1);
    }

    internal WindowsShortcutSources Sources { get; private set; } = null!;

    internal string Label(string key)
    {
        return _text.GetString(key);
    }

    internal static double Gap => (double)Microsoft.UI.Xaml.Application.Current.Resources["SpacingOperationBarGap"];

    internal static string FileName(string path)
    {
        return path[(path.LastIndexOf('\\') + 1)..];
    }

    internal void Report(string key)
    {
        _status.Text = Label(key);
    }

    internal bool Begin(Func<CancellationToken, Task> action)
    {
        return _capture.TryStart(action);
    }

    internal static Brush BrushFor(string name)
    {
        return (Brush)Microsoft.UI.Xaml.Application.Current.Resources[name];
    }

    private void Build()
    {
        _dialog.Resources["AccentButtonBackground"] = BrushFor("FocusRingBrush");
        _dialog.Resources["AccentButtonForeground"] = BrushFor("SurfacePaneBrush");
        _items.Header = Label("ShortcutList");
        AutomationProperties.SetName(_items, Label("ShortcutList"));
        AutomationProperties.SetLiveSetting(_status, AutomationLiveSetting.Polite);
        _mode.Foreground = BrushFor("FocusRingBrush");
        _empty.Text = Label("ShortcutEmpty");
        Button add = new() { Content = Label("ShortcutAdd") };
        add.Click += (_, _) => Select(-1);
        Button confirm = new() { Content = Label("ShortcutConfirm") };
        Flyout flyout = new() { Content = confirm };
        confirm.Click += (_, _) =>
        {
            flyout.Hide();
            _ = Begin(RemoveAsync);
        };
        _remove.Content = Label("ShortcutRemove");
        _remove.Flyout = flyout;
        StackPanel actions = new() { Orientation = Orientation.Horizontal, Spacing = Gap, Children = { add, _remove } };
        _form.Content = new StackPanel
        {
            Spacing = Gap,
            Padding = (Thickness)Microsoft.UI.Xaml.Application.Current.Resources["SpacingScrollInset"],
            Children =
            {
                new TextBlock { Text = Label("ShortcutManualSave"), TextWrapping = TextWrapping.Wrap },
                _toggle.WithClearButton(), _items, _empty, actions, _mode, Form(),
            },
        };
        _body.RowDefinitions.Add(new RowDefinition());
        _body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(_status, 1);
        _body.Children.Add(_form);
        _body.Children.Add(_status);
    }

    private StackPanel Form()
    {
        StackPanel panel = new() { Spacing = Gap };
        _path.Header = Label("ShortcutPath");
        _reuse.Content = Label("ShortcutReuse");
        _onStart.Content = Label("ShortcutNewPlacement");
        _onReuse.Content = Label("ShortcutReusePlacement");
        TextBlock placement = new() { Text = Label("ShortcutPlacement"), Foreground = BrushFor("FocusRingBrush") };
        Button capture = new() { Content = new TextBlock { Text = Label("ShortcutCapture"), TextWrapping = TextWrapping.Wrap } };
        capture.Click += (_, _) => _ = _capture.TryStart(CaptureAsync);
        foreach (UIElement child in new UIElement[] { new ShortcutImportView(this).Build(), _path, _key.Field, _reuse, placement,
            _onStart, _onReuse, capture, _position.Build() })
        {
            panel.Children.Add(child);
        }
        return panel;
    }

    private void Reload(int index)
    {
        _items.Items.Clear();
        _empty.Visibility = _saved.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        foreach (RegisteredApp app in _saved)
        {
            string path = app.Path.CanonicalText;
            TextBlock row = new() { Text = FileName(path) + "     " + app.Shortcut.Label, TextTrimming = TextTrimming.CharacterEllipsis };
            ToolTipService.SetToolTip(row, path);
            _items.Items.Add(row);
        }
        Select(index);
        if (index >= 0)
        {
            _items.ScrollIntoView(_items.Items[index]);
        }
    }

    private void Select(int index)
    {
        _items.SelectedIndex = index;
        Load();
        if (_form.IsLoaded)
        {
            _mode.StartBringIntoView();
        }
    }

    private void Load()
    {
        _remove.IsEnabled = _items.SelectedIndex >= 0;
        RegisteredApp? entry = _items.SelectedIndex >= 0 && _items.SelectedIndex < _saved.Count ? _saved[_items.SelectedIndex] : null;
        _mode.Text = entry is null ? Label("ShortcutNewApp") : Label("ShortcutEditApp") + "  " + FileName(entry.Path.CanonicalText);
        _path.Text = entry?.Path.CanonicalText ?? string.Empty;
        _key.Text = entry?.Shortcut.Label ?? string.Empty;
        _reuse.IsChecked = entry?.Options.Reuse ?? true;
        _onStart.IsChecked = entry?.Options.PlaceNew ?? false;
        _onReuse.IsChecked = entry?.Options.PlaceExisting ?? false;
        _position.Populate(entry?.Placement);
        _status.Text = string.Empty;
    }

    private async Task CaptureAsync(CancellationToken token)
    {
        RegisteredApp? app = RegisteredApp.Create(_path.Text.Trim(), _key.Text, new LaunchOptions(), null);
        if (app is null)
        {
            _status.Text = Label("ShortcutInvalid");
            return;
        }
        int index = _items.SelectedIndex;
        for (int remaining = 3; remaining > 0; remaining--)
        {
            _status.Text = Label("ShortcutSwitch") + " " + remaining.ToString(CultureInfo.InvariantCulture);
            await Task.Delay(1000, token);
        }
        if (!token.IsCancellationRequested && index == _items.SelectedIndex &&
            string.Equals(app.Path.CanonicalText, _path.Text.Trim(), StringComparison.OrdinalIgnoreCase) &&
            WindowsRegisteredApps.Capture(app) is AppPlacement placement)
        {
            _position.Populate(placement);
            _status.Text = Label("ShortcutCaptured");
        }
        else
        {
            _status.Text = Label("ShortcutWrongApp");
        }
    }

    internal bool RecordCurrent(AppShortcut chord)
    {
        return !_saving && (_toggle.RecordCurrent(chord) || _key.RecordCurrent(chord));
    }

    internal void Recorded(ShortcutRecorder source, AppShortcut chord)
    {
        bool toggle = source == _toggle;
        string other = toggle ? _key.Text : _toggle.Text;
        bool used = _saved.Where((_, index) => toggle || index != _items.SelectedIndex)
            .Any(item => item.Shortcut == chord);
        Report(used || AppShortcut.Parse(other) == chord ? "ShortcutConflict" : "ShortcutRecorded");
    }

    private int Existing(string path)
    {
        for (int index = 0; index < _saved.Count; index++)
        {
            if (string.Equals(_saved[index].Path.CanonicalText, path, StringComparison.OrdinalIgnoreCase))
            {
                return index;
            }
        }
        return -1;
    }

    internal void Import(string? path)
    {
        if (path is null)
        {
            Report("ShortcutBadDrop");
            return;
        }
        int index = Existing(path);
        Select(index);
        if (index >= 0)
        {
            Report("ShortcutExists");
            return;
        }
        _path.Text = path;
        string name = FileName(path);
        foreach (char letter in name[..^4] + "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789")
        {
            AppShortcut? key = AppShortcut.Parse("Ctrl+Alt+" + letter);
            if (key is not null && key != AppShortcut.Parse(_toggle.Text) && !_saved.Any(item => item.Shortcut == key))
            {
                _key.Text = key.Label;
                break;
            }
        }
        Report("ShortcutReview");
    }

    private async Task SaveAsync(CancellationToken token)
    {
        StartSaving();
        try
        {
            List<RegisteredApp> next = [.. _saved];
            int index = _items.SelectedIndex;
            if (index >= 0 || _path.Text.Length > 0 || _key.Text.Length > 0)
            {
                string? path = await Sources.ResolveAsync(_path.Text, token);
                token.ThrowIfCancellationRequested();
                if (path is null)
                {
                    Report("ShortcutBadPath");
                    return;
                }
                _path.Text = path;
                if (!TryApply(next, path, index))
                {
                    return;
                }
                index = index < 0 ? next.Count - 1 : index;
            }
            await PersistAsync(next, index, token);
        }
        finally
        {
            EndSaving();
        }
    }

    private bool TryApply(List<RegisteredApp> next, string path, int index)
    {
        if (AppShortcut.Parse(_key.Text) is not AppShortcut key)
        {
            Report("ShortcutBadKey");
            return false;
        }
        int found = Existing(path);
        if (found >= 0 && found != index)
        {
            Report("ShortcutDuplicate");
            return false;
        }
        LaunchOptions options = new()
        {
            Reuse = _reuse.IsChecked == true,
            PlaceNew = _onStart.IsChecked == true,
            PlaceExisting = _onReuse.IsChecked == true,
        };
        AppPlacement? placement = _position.ReadPlacement();
        RegisteredApp? entry = RegisteredApp.Create(path, key.Label, options, placement);
        if (entry is null || (placement is null && _position.HasInput))
        {
            Report("ShortcutInvalid");
            return false;
        }
        if (index >= 0)
        {
            next[index] = entry;
        }
        else
        {
            next.Add(entry);
        }
        return true;
    }

    private async Task RemoveAsync(CancellationToken token)
    {
        if (_items.SelectedIndex < 0)
        {
            return;
        }
        StartSaving();
        try
        {
            List<RegisteredApp> next = [.. _saved];
            next.RemoveAt(_items.SelectedIndex);
            await PersistAsync(next, -1, token);
        }
        finally
        {
            EndSaving();
        }
    }

    private void StartSaving()
    {
        _saving = true;
        _dialog.IsPrimaryButtonEnabled = false;
        _dialog.IsEnabled = false;
    }

    private void EndSaving()
    {
        _saving = false;
        _dialog.IsPrimaryButtonEnabled = true;
        _dialog.IsEnabled = true;
    }

    private async Task PersistAsync(List<RegisteredApp> next, int index, CancellationToken token)
    {
        ShortcutCatalog? chosen = ShortcutCatalog.Create(_toggle.Text.Length == 0 ? null : _toggle.Text, next);
        if (chosen is null)
        {
            Report("ShortcutConflict");
            return;
        }
        if (await _save(chosen, token) is string error)
        {
            Report(error);
            return;
        }
        bool removed = next.Count < _saved.Count;
        _saved = chosen.Apps;
        _toggle.Text = chosen.Toggle?.Label ?? string.Empty;
        Reload(index);
        Report(removed ? "ShortcutRemoved" : index < 0 ? "ShortcutToggleSaved" : "ShortcutSaved");
    }

    internal async Task ShowAsync(WindowsShortcutSources sources, Func<ShortcutCatalog, CancellationToken, Task<string?>> save)
    {
        Sources = sources;
        _save = save;
        _ = await _dialog.ShowAsync();
        _ = await _capture.StopAsync();
    }

    internal void Close()
    {
        _closing = true;
        _dialog.Hide();
    }
}
