using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Application.Settings;
using NeNeCommander.Infrastructure.Windows.Launching;

namespace NeNeCommander.App.Views;

internal sealed class ShortcutAppForm
{
    private readonly ShortcutEditor _editor;
    private readonly ShortcutRecorder _key;
    private readonly CheckBox _reuse = new();
    private readonly CheckBox _onStart = new();
    private readonly CheckBox _onReuse = new();
    private readonly ShortcutPlacementView _position;
    private readonly ShortcutImportView _import;
    private string _original = string.Empty;

    internal ShortcutAppForm(ShortcutEditor editor, ViewTextResources text)
    {
        _editor = editor;
        _position = new ShortcutPlacementView(text);
        _key = new ShortcutRecorder(editor, "ShortcutKey");
        _import = new ShortcutImportView(editor);
        Path.Tag = "LauncherPath";
        _reuse.Tag = "LauncherReuse";
        _onStart.Tag = "LauncherOnStart";
        _onReuse.Tag = "LauncherOnReuse";
        Path.Header = editor.Label("ShortcutPath");
        _onStart.Content = new TextBlock { Text = editor.Label("ShortcutNewPlacement"), TextWrapping = TextWrapping.Wrap };
        _onReuse.Content = new TextBlock { Text = editor.Label("ShortcutReusePlacement"), TextWrapping = TextWrapping.Wrap };
        Placement.HorizontalContentAlignment = HorizontalAlignment.Stretch;
        Placement.Header = editor.Label("ShortcutPlacement");
        Placement.Content = BuildPlacement();
        Placement.SizeChanged += (_, args) =>
        {
            if (Placement.IsExpanded && args.NewSize.Height > args.PreviousSize.Height)
            {
                Placement.StartBringIntoView(new BringIntoViewOptions { VerticalAlignmentRatio = 0 });
            }
        };
        Remove.Content = editor.Label("ShortcutRemove");
        Remove.Click += (_, _) => editor.AskRemove();
        Grid options = Pair(_reuse, Remove);
        _reuse.Content = new TextBlock { Text = editor.Label("ShortcutReuse"), TextWrapping = TextWrapping.Wrap };
        Remove.HorizontalAlignment = HorizontalAlignment.Right;
        Body = new StackPanel
        {
            Spacing = ShortcutEditor.Gap,
            Children = { Text.Attach(Path), _import.Build(), _key.Body, options, Placement },
        };
    }

    internal ShortcutTextEntry Text { get; } = new();

    internal bool PickerOpen => _import.IsOpen;

    internal Expander Placement { get; } = new() { HorizontalAlignment = HorizontalAlignment.Stretch };

    internal StackPanel Body { get; }

    internal TextBox Path { get; } = new();

    internal TextBox Key => _key.Field;

    internal Button Remove { get; } = new();

    internal bool Dirty => _original != Snapshot();

    internal bool DismissPicker()
    {
        return _import.Dismiss();
    }

    internal bool RecordCurrent(AppShortcut chord)
    {
        return _key.RecordCurrent(chord);
    }

    private string Snapshot()
    {
        return string.Join("\0", Path.Text, _key.Text, _reuse.IsChecked, _onStart.IsChecked, _onReuse.IsChecked, _position.Snapshot());
    }

    private static Grid Pair(FrameworkElement left, FrameworkElement right)
    {
        Grid row = new() { ColumnSpacing = ShortcutEditor.Gap };
        row.ColumnDefinitions.Add(new ColumnDefinition());
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(right, 1);
        row.Children.Add(left);
        row.Children.Add(right);
        return row;
    }

    private StackPanel BuildPlacement()
    {
        Button capture = new()
        {
            Content = new TextBlock { Text = _editor.Label("ShortcutCapture"), TextWrapping = TextWrapping.Wrap },
            Tag = "LauncherCapture",
        };
        capture.Click += (_, _) => _ = _editor.Begin(CaptureAsync);
        return new StackPanel
        {
            Spacing = ShortcutEditor.Gap,
            Children = { Pair(_onStart, _onReuse), capture, _position.Build(Text) },
        };
    }

    internal void Load(RegisteredApp? entry)
    {
        _import.Reset();
        Placement.IsExpanded = false;
        Remove.Visibility = entry is null ? Visibility.Collapsed : Visibility.Visible;
        Path.Text = entry?.Path.CanonicalText ?? string.Empty;
        _key.Text = entry?.Shortcut.Label ?? string.Empty;
        _reuse.IsChecked = entry?.Options.Reuse ?? true;
        _onStart.IsChecked = entry?.Options.PlaceNew ?? false;
        _onReuse.IsChecked = entry?.Options.PlaceExisting ?? false;
        _position.Populate(entry?.Placement);
        _original = Snapshot();
    }

    private async Task CaptureAsync(CancellationToken token)
    {
        RegisteredApp? app = RegisteredApp.Create(Path.Text.Trim(), _key.Text, new LaunchOptions(), null);
        if (app is null)
        {
            _editor.Report("ShortcutCaptureNeedsTarget");
            return;
        }
        for (int remaining = 3; remaining > 0; remaining--)
        {
            _editor.Message = _editor.Label("ShortcutSwitch") + " " + remaining.ToString(CultureInfo.InvariantCulture);
            await Task.Delay(1000, token);
        }
        if (!token.IsCancellationRequested && _editor.IsEditingApp &&
            string.Equals(app.Path.CanonicalText, Path.Text.Trim(), StringComparison.OrdinalIgnoreCase) &&
            WindowsRegisteredApps.Capture(app) is AppPlacement placement)
        {
            _position.Populate(placement);
            _editor.Message = _editor.Label("ShortcutCaptured");
        }
        else
        {
            _editor.Report("ShortcutWrongApp");
        }
    }

    internal async Task<RegisteredApp?> ReadAsync(CancellationToken token)
    {
        string? path = await _editor.Sources.ResolveAsync(Path.Text, token);
        token.ThrowIfCancellationRequested();
        if (path is null)
        {
            _editor.Invalid("ShortcutBadPath", Path);
            return null;
        }
        if (AppShortcut.Parse(_key.Text) is not AppShortcut key)
        {
            _editor.Invalid("ShortcutBadKey", Key);
            return null;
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
            Placement.IsExpanded = true;
            _editor.Invalid("ShortcutInvalid", _position.Monitor);
        }
        return _position.HasInput && placement is null ? null : entry;
    }
}
