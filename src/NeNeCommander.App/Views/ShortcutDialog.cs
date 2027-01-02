using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;

namespace NeNeCommander.App.Views;

internal sealed class ShortcutDialog
{
    private readonly ShortcutEditor _editor;
    private readonly TextBlock _status = new() { TextWrapping = TextWrapping.Wrap };
    private readonly ScrollViewer _form = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, IsTabStop = false };
    private readonly ContentControl _content = new() { IsTabStop = false, HorizontalContentAlignment = HorizontalAlignment.Stretch };
    private Action? _focus;
    private bool _closing;
    private bool _conflict;
    private FrameworkElement? _busyPage;
    private Control? _previous;

    internal ShortcutDialog(ShortcutEditor editor, XamlRoot root)
    {
        _editor = editor;
        _content.Margin = new Thickness(0, 0, ShortcutEditor.Gap, 0);
        _form.Content = _content;
        Dialog = new ContentDialog
        {
            XamlRoot = root,
            TabFocusNavigation = Microsoft.UI.Xaml.Input.KeyboardNavigationMode.Cycle,
            Background = ShortcutEditor.BrushFor("SurfacePaneBrush"),
            PrimaryButtonStyle = (Style)Microsoft.UI.Xaml.Application.Current.Resources["AccentButtonStyle"],
            Content = Build(),
        };
        Dialog.Resources["AccentButtonBackground"] = ShortcutEditor.BrushFor("FocusRingBrush");
        Dialog.Resources["AccentButtonForeground"] = ShortcutEditor.BrushFor("SurfacePaneBrush");
        foreach (string state in new[] { string.Empty, "PointerOver", "Pressed" })
        {
            Dialog.Resources["CheckBoxCheckBackgroundFillChecked" + state] = ShortcutEditor.BrushFor("FocusRingBrush");
            Dialog.Resources["CheckBoxCheckBackgroundStrokeChecked" + state] = ShortcutEditor.BrushFor("FocusRingBrush");
            Dialog.Resources["CheckBoxCheckGlyphForegroundChecked" + state] = ShortcutEditor.BrushFor("SurfacePaneBrush");
        }
        _form.Loaded += (_, _) => Refocus();
        Dialog.PrimaryButtonClick += (_, args) =>
        {
            args.Cancel = true;
            editor.Save();
        };
        Dialog.Closing += (_, args) =>
        {
            if (!_closing && !editor.CanClose)
            {
                args.Cancel = true;
                editor.Back();
            }
        };
    }

    internal ContentDialog Dialog { get; }

    internal bool BusyNow => _busyPage is not null;

    internal TextBlock Guide { get; } = new() { TextWrapping = TextWrapping.Wrap };

    internal TextBlock Destination { get; } = new() { TextTrimming = TextTrimming.CharacterEllipsis };

    internal FrameworkElement Page => (FrameworkElement)_content.Content;

    internal string Message
    {
        get => _status.Text;
        set
        {
            _status.ClearValue(TextBlock.ForegroundProperty);
            _status.Text = value;
            _status.Visibility = value.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        }
    }

    internal void SetKeyConflict(string result)
    {
        _conflict = result == "ShortcutConflict";
        Dialog.IsPrimaryButtonEnabled = !_conflict && _busyPage is null;
    }

    internal void Warn(string message)
    {
        Message = message;
        _status.Foreground = ShortcutEditor.BrushFor("StatusWarningBrush");
    }

    private Grid Build()
    {
        Grid body = new();
        _status.Margin = new Thickness(0, ShortcutEditor.Gap, 0, 0);
        body.Children.Add(new Border
        {
            Width = (double)Microsoft.UI.Xaml.Application.Current.Resources["DensitySettingsModalMaxWidth"],
            Height = 0,
        });
        AutomationProperties.SetLiveSetting(_status, AutomationLiveSetting.Polite);
        body.RowDefinitions.Add(new RowDefinition());
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(_status, 1);
        Grid hints = new() { ColumnSpacing = ShortcutEditor.Gap, Margin = new Thickness(0, ShortcutEditor.Gap, 0, 0) };
        hints.ColumnDefinitions.Add(new ColumnDefinition());
        hints.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Guide.Foreground = ShortcutEditor.BrushFor("TextKeyHintBrush");
        Destination.Foreground = ShortcutEditor.BrushFor("FocusRingBrush");
        Destination.MaxWidth = (double)Microsoft.UI.Xaml.Application.Current.Resources["DensityPaneMinimumWidth"];
        Grid.SetRow(hints, 2);
        Grid.SetColumn(Destination, 1);
        hints.Children.Add(Guide);
        hints.Children.Add(Destination);
        body.Children.Add(hints);
        body.Children.Add(_form);
        body.Children.Add(_status);
        return body;
    }

    internal void Show(string title, FrameworkElement page, string submit, Action focus)
    {
        _focus = focus;
        _conflict = false;
        Dialog.IsPrimaryButtonEnabled = _busyPage is null;
        Guide.Text = string.Empty;
        Destination.Text = string.Empty;
        Message = string.Empty;
        Dialog.Title = _editor.Label(title);
        Dialog.PrimaryButtonText = submit.Length == 0 ? string.Empty : _editor.Label(submit);
        string close = _editor.CloseLabel(page);
        Dialog.CloseButtonText = close.Length == 0 ? string.Empty : _editor.Label(close);
        if (_form.IsLoaded && _form.IsEnabled)
        {
            HoldFocus();
        }
        _content.Content = page;
        if (_form.IsLoaded)
        {
            Refocus();
        }
    }

    private void Refocus()
    {
        _ = Dialog.DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Low, () =>
        {
            if (!_closing && _form.XamlRoot is not null)
            {
                _form.UpdateLayout();
                _ = _form.ChangeView(null, 0, null, true);
                _focus?.Invoke();
                _form.IsTabStop = false;
            }
        });
    }

    private void HoldFocus()
    {
        _form.IsTabStop = true;
        _ = _form.Focus(FocusState.Keyboard);
    }

    internal void Busy()
    {
        _previous = Microsoft.UI.Xaml.Input.FocusManager.GetFocusedElement(Dialog.XamlRoot) as Control;
        _busyPage = Page;
        HoldFocus();
        Dialog.IsPrimaryButtonEnabled = false;
        _content.IsEnabled = false;
    }

    internal void Ready()
    {
        _content.IsEnabled = true;
        Dialog.IsPrimaryButtonEnabled = !_conflict;
        if (_busyPage == Page && !_closing)
        {
            _ = _previous?.Focus(FocusState.Keyboard);
            _form.IsTabStop = false;
        }
        _busyPage = null;
        _previous = null;
    }

    internal void Close()
    {
        _closing = true;
        Dialog.Hide();
    }
}
