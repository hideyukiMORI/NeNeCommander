using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.DataTransfer;
using NeNeCommander.Infrastructure.Windows.Launching;

namespace NeNeCommander.App.Views;

internal sealed class ShortcutImportView
{
    private readonly ShortcutEditor _editor;
    private readonly ComboBox _picker = new() { HorizontalAlignment = HorizontalAlignment.Stretch, Visibility = Visibility.Collapsed };
    private IReadOnlyList<InstalledDesktopApp> _choices = [];

    internal ShortcutImportView(ShortcutEditor editor)
    {
        _editor = editor;
        _picker.PlaceholderText = editor.Label("ShortcutStore");
        _picker.SelectionChanged += (_, _) => Pick();
    }

    internal StackPanel Build()
    {
        Button store = new() { Content = _editor.Label("ShortcutStore"), HorizontalAlignment = HorizontalAlignment.Stretch };
        store.Click += (_, _) => _ = _editor.Begin(ChooseAsync);
        return new StackPanel { Spacing = ShortcutEditor.Gap, Children = { store, _picker } };
    }

    internal bool IsOpen => _picker.IsDropDownOpen;

    internal bool Dismiss()
    {
        if (!_picker.IsDropDownOpen)
        {
            return false;
        }
        _picker.IsDropDownOpen = false;
        return true;
    }

    internal void Reset()
    {
        _picker.IsDropDownOpen = false;
        _picker.Visibility = Visibility.Collapsed;
        _picker.SelectedIndex = -1;
    }

    internal Border DropZone()
    {
        Border zone = new()
        {
            AllowDrop = true,
            Background = ShortcutEditor.BrushFor("SurfaceFieldBrush"),
            BorderBrush = ShortcutEditor.BrushFor("FocusRingBrush"),
            BorderThickness = (Thickness)Microsoft.UI.Xaml.Application.Current.Resources["BorderKeyCapThickness"],
            Padding = new Thickness(ShortcutEditor.Gap),
            Child = new TextBlock { Text = _editor.Label("ShortcutDrop"), TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center },
        };
        zone.DragOver += Over;
        zone.Drop += Drop;
        return zone;
    }

    private static void Over(object sender, DragEventArgs args)
    {
        args.Handled = true;
        args.AcceptedOperation = args.DataView.Contains(StandardDataFormats.StorageItems)
            ? DataPackageOperation.Copy : DataPackageOperation.None;
    }

    private void Drop(object sender, DragEventArgs args)
    {
        args.Handled = true;
        args.AcceptedOperation = DataPackageOperation.None;
        DragOperationDeferral deferral = args.GetDeferral();
        if (!_editor.Begin(async token =>
        {
            try
            {
                string? path = await _editor.Sources.DropAsync(args.DataView, token);
                token.ThrowIfCancellationRequested();
                _editor.Import(path);
                args.AcceptedOperation = path is null ? DataPackageOperation.None : DataPackageOperation.Copy;
            }
            finally
            {
                deferral.Complete();
            }
        }))
        {
            deferral.Complete();
        }
    }

    private async Task ChooseAsync(CancellationToken token)
    {
        _choices = await _editor.Sources.InstalledAsync(token);
        token.ThrowIfCancellationRequested();
        _picker.Items.Clear();
        foreach (InstalledDesktopApp app in _choices)
        {
            _picker.Items.Add(app.Name + "   " + ShortcutEditor.FileName(app.Executable));
        }
        _picker.Visibility = _choices.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
        if (_choices.Count == 0)
        {
            _editor.Report("ShortcutNoStore");
        }
        else
        {
            _ = _picker.DispatcherQueue.TryEnqueue(() =>
            {
                if (_picker.IsLoaded && _picker.Visibility == Visibility.Visible && _editor.IsEditingApp)
                {
                    _ = _picker.Focus(FocusState.Keyboard);
                    _picker.IsDropDownOpen = true;
                }
            });
        }
    }

    private void Pick()
    {
        if (_picker.SelectedIndex >= 0)
        {
            _editor.Import(_choices[_picker.SelectedIndex].Executable);
            _picker.SelectedIndex = -1;
            _picker.Visibility = Visibility.Collapsed;
        }
    }
}
