using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Application.Settings;
using NeNeCommander.Application.Windowing;
using NeNeCommander.Infrastructure.Windows.Launching;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.App.Views;

internal sealed class ShortcutEditor
{
    private readonly ViewTextResources _text;
    private readonly TextBox _toggle = new();
    private readonly ComboBox _items = new() { HorizontalAlignment = HorizontalAlignment.Stretch };
    private readonly TextBox _path = new();
    private readonly TextBox _key = new();
    private readonly CheckBox _reuse = new();
    private readonly CheckBox _onStart = new();
    private readonly CheckBox _onReuse = new();
    private readonly TextBox _monitor = new();
    private readonly TextBox[] _bounds = [new(), new(), new(), new()];
    private readonly TextBlock _status = new() { TextWrapping = TextWrapping.Wrap };
    private readonly List<RegisteredApp> _draft;
    private readonly ContentDialog _dialog;
    private readonly AsyncWorkOwner _capture;

    internal ShortcutEditor(ViewTextResources text, ShortcutCatalog current, XamlRoot root, Action<Exception> defect)
    {
        _text = text;
        _capture = new AsyncWorkOwner(defect);
        _draft = [.. current.Apps];
        _toggle.Text = current.Toggle?.Label ?? string.Empty;
        _dialog = new ContentDialog
        {
            XamlRoot = root,
            Title = Label("ShortcutEditor"),
            PrimaryButtonText = Label("ShortcutSave"),
            CloseButtonText = Label("ShortcutCancel"),
            Content = new ScrollViewer { Content = Build(), VerticalScrollBarVisibility = ScrollBarVisibility.Auto },
        };
        _items.SelectionChanged += (_, _) => Load();
        _dialog.PrimaryButtonClick += Save;
        Reload();
    }

    internal ShortcutCatalog? Result { get; private set; }

    private string Label(string key)
    {
        return _text.GetString(key);
    }

    private static double Gap => (double)Microsoft.UI.Xaml.Application.Current.Resources["SpacingOperationBarGap"];

    private StackPanel Build()
    {
        StackPanel panel = new() { Spacing = Gap };
        _toggle.Header = Label("ShortcutToggle");
        _toggle.PlaceholderText = "Ctrl+Alt+C";
        _items.Header = Label("ShortcutList");
        _path.Header = Label("ShortcutPath");
        _key.Header = Label("ShortcutKey");
        _key.PlaceholderText = "Ctrl+Alt+N";
        _reuse.Content = Label("ShortcutReuse");
        _onStart.Content = Label("ShortcutNewPlacement");
        _onReuse.Content = Label("ShortcutReusePlacement");
        _monitor.Header = Label("ShortcutMonitor");
        _monitor.PlaceholderText = @"\\.\DISPLAY1";
        Button capture = new() { Content = Label("ShortcutCapture") };
        capture.Click += (_, _) => _ = _capture.TryStart(CaptureAsync);
        Button update = new() { Content = Label("ShortcutApply") };
        update.Click += (_, _) => _ = Apply();
        Button remove = new() { Content = Label("ShortcutRemove") };
        remove.Click += (_, _) => Remove();
        StackPanel actions = new() { Orientation = Orientation.Horizontal, Spacing = Gap, Children = { update, remove } };
        foreach (UIElement child in new UIElement[] { _toggle, _items, _path, _key, _reuse, _onStart, _onReuse,
            capture, _monitor, BoundsGrid(), actions, _status })
        {
            panel.Children.Add(child);
        }
        return panel;
    }

    private Grid BoundsGrid()
    {
        Grid grid = new() { ColumnSpacing = Gap };
        string[] labels = ["X", "Y", Label("ShortcutWidth"), Label("ShortcutHeight")];
        for (int index = 0; index < _bounds.Length; index++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            TextBox box = _bounds[index];
            box.Header = labels[index];
            Grid.SetColumn(box, index);
            grid.Children.Add(box);
        }
        return grid;
    }

    private void Reload()
    {
        _items.Items.Clear();
        _items.Items.Add(Label("ShortcutAdd"));
        foreach (RegisteredApp app in _draft)
        {
            _items.Items.Add(app.Shortcut.Label + "   " + app.Path.CanonicalText);
        }
        _items.SelectedIndex = 0;
        Load();
    }

    private void Load()
    {
        RegisteredApp? entry = _items.SelectedIndex > 0 ? _draft[_items.SelectedIndex - 1] : null;
        _path.Text = entry?.Path.CanonicalText ?? string.Empty;
        _key.Text = entry?.Shortcut.Label ?? string.Empty;
        _reuse.IsChecked = entry?.Options.Reuse ?? true;
        _onStart.IsChecked = entry?.Options.PlaceNew ?? false;
        _onReuse.IsChecked = entry?.Options.PlaceExisting ?? false;
        Populate(entry?.Placement);
        _status.Text = string.Empty;
    }

    private void Populate(AppPlacement? placement)
    {
        _monitor.Text = placement?.Monitor ?? string.Empty;
        WindowBounds? bounds = placement?.Bounds;
        int?[] values = [bounds?.Left, bounds?.Top, bounds?.Width, bounds?.Height];
        for (int index = 0; index < values.Length; index++)
        {
            _bounds[index].Text = values[index]?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        }
    }

    private AppPlacement? ReadPlacement()
    {
        int[] values = new int[4];
        for (int index = 0; index < values.Length; index++)
        {
            if (!int.TryParse(_bounds[index].Text, NumberStyles.None, CultureInfo.InvariantCulture, out values[index]))
            {
                return null;
            }
        }
        return values[2] > 0 && values[3] > 0
            ? AppPlacement.Create(_monitor.Text.Trim(), WindowBounds.Create(values[0], values[1], values[2], values[3])) : null;
    }

    private async Task CaptureAsync(CancellationToken token)
    {
        RegisteredApp? app = RegisteredApp.Create(_path.Text.Trim(), _key.Text.Trim(), new LaunchOptions(), null);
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
            Populate(placement);
            _status.Text = Label("ShortcutCaptured");
        }
        else
        {
            _status.Text = Label("ShortcutWrongApp");
        }
    }

    private void Remove()
    {
        if (_items.SelectedIndex > 0)
        {
            _draft.RemoveAt(_items.SelectedIndex - 1);
        }
        Reload();
    }

    private bool Apply()
    {
        LaunchOptions options = new()
        {
            Reuse = _reuse.IsChecked == true,
            PlaceNew = _onStart.IsChecked == true,
            PlaceExisting = _onReuse.IsChecked == true,
        };
        AppPlacement? placement = ReadPlacement();
        RegisteredApp? entry = RegisteredApp.Create(_path.Text.Trim(), _key.Text.Trim(), options, placement);
        if (entry is null || (placement is null && (_monitor.Text.Length != 0 || _bounds.Any(box => box.Text.Length != 0))))
        {
            _status.Text = Label("ShortcutInvalid");
            return false;
        }
        int index = _items.SelectedIndex - 1;
        List<RegisteredApp> next = [.. _draft];
        if (index >= 0)
        {
            next[index] = entry;
        }
        else
        {
            next.Add(entry);
        }
        if (Catalog(next) is null)
        {
            _status.Text = Label("ShortcutConflict");
            return false;
        }
        _draft.Clear();
        _draft.AddRange(next);
        Reload();
        return true;
    }

    private ShortcutCatalog? Catalog(List<RegisteredApp> entries)
    {
        return ShortcutCatalog.Create(string.IsNullOrWhiteSpace(_toggle.Text) ? null : _toggle.Text.Trim(), entries);
    }

    private void Save(ContentDialog sender, ContentDialogButtonClickEventArgs args)
    {
        if ((_items.SelectedIndex > 0 || _path.Text.Length > 0 || _key.Text.Length > 0) && !Apply())
        {
            args.Cancel = true;
            return;
        }
        Result = Catalog(_draft);
        if (Result is null)
        {
            _status.Text = Label("ShortcutConflict");
            args.Cancel = true;
        }
    }

    internal async Task<ShortcutCatalog?> ShowAsync()
    {
        ContentDialogResult button = await _dialog.ShowAsync();
        _ = await _capture.StopAsync();
        return button == ContentDialogResult.Primary ? Result : null;
    }

    internal void Close()
    {
        _dialog.Hide();
    }
}
