using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.App.Views;

internal sealed class AddressResultsView
{
    private readonly StackPanel _panel;
    private readonly ScrollViewer _scroll;
    private readonly TextBox _input;
    private readonly TextBlock _ghost;
    private readonly TextBlock _summary;
    private readonly ItemsControl _hints;
    private readonly TextBlock _error;
    private readonly ViewTextResources _resources;
    private readonly Action<AddressCandidate> _accept;
    private AddressCandidate? _preview;
    private string _draft = string.Empty;

    internal AddressResultsView(Grid overlay, ViewTextResources resources, Action<AddressCandidate> accept)
    {
        _panel = (StackPanel)overlay.FindName("AddressCandidates");
        _scroll = (ScrollViewer)overlay.FindName("AddressResults");
        _input = (TextBox)overlay.FindName("AddressEditorInput");
        _ghost = (TextBlock)overlay.FindName("AddressGhost");
        _hints = (ItemsControl)overlay.FindName("AddressEditorKeyHints");
        _summary = (TextBlock)overlay.FindName("AddressSummary");
        _error = (TextBlock)overlay.FindName("AddressEditorStatus");
        _resources = resources;
        _accept = accept;
        _input.SizeChanged += (_, _) => UpdateGhost();
    }

    private static T Token<T>(string key)
    {
        return (T)Microsoft.UI.Xaml.Application.Current.Resources[key];
    }

    internal void Clear()
    {
        _preview = null;
        _draft = string.Empty;
        _panel.Children.Clear();
        _ghost.Text = string.Empty;
        _summary.Text = string.Empty;
        AutomationProperties.SetHelpText(_input, string.Empty);
    }

    internal void ShowRoots(AddressRoots? roots, int selected)
    {
        Show(roots?.Rows ?? [], selected, Visibility.Collapsed, roots is null ? "LocationsLoading" : "LocationsEmpty");
        if (roots is { Notice.Length: > 0 })
        {
            _summary.Text = roots.Rows.Count == 0 ? roots.Notice : _summary.Text + "  " + roots.Notice;
            AutomationProperties.SetHelpText(_input, _summary.Text + "  " + _preview?.Completion);
        }
    }

    internal void Show(IReadOnlyList<AddressCandidate> rows, int selected, Visibility error, string? message)
    {
        _error.Visibility = error;
        _summary.Visibility = error == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
        _panel.Children.Clear();
        _draft = _input.Text;
        int current = Math.Max(0, selected);
        _preview = rows.Count == 0 ? null : rows[current];
        for (int i = 0; i < rows.Count; i++)
        {
            _panel.Children.Add(Row(rows[i], i == current ? selected + 1 : -1));
        }
        _hints.ItemsSource = KeyHintPresenter.AddressHints(selected, _preview);
        _summary.Text = Summary(rows, selected, message);
        AutomationProperties.SetHelpText(_input, _summary.Text + "  " + _preview?.Completion);
        if (selected < 0)
        {
            _ = _scroll.ChangeView(null, 0d, null, true);
        }
        else
        {
            Reveal(selected);
        }
        UpdateGhost();
        _ = _input.DispatcherQueue.TryEnqueue(UpdateGhost);
    }

    private void Reveal(int selected)
    {
        Button row = (Button)_panel.Children[selected];
        _scroll.UpdateLayout();
        if (selected >= _panel.Children.Count || !ReferenceEquals(row, _panel.Children[selected]))
        {
            return;
        }
        double top = row.TransformToVisual(_panel).TransformPoint(default).Y;
        double bottom = top + row.ActualHeight;
        double viewport = _scroll.ViewportHeight;
        double target = Math.Clamp(_scroll.VerticalOffset, Math.Min(top, bottom - viewport), top);
        _ = _scroll.ChangeView(null, Math.Clamp(target, 0d, _scroll.ScrollableHeight), null, true);
    }

    private string Summary(IReadOnlyList<AddressCandidate> rows, int selected, string? message)
    {
        int count = rows.Count;
        if (count == 0)
        {
            return _resources.GetString(message ?? "AddressEmpty");
        }
        string title = _resources.GetString(rows.Any(row => row.Detail is not null) ? "LocationsTitle.Text" : "AddressFolders") + "  ";
        return selected < 0 ? title + count : title + (selected + 1) + " / " + count;
    }

    internal void UpdateGhost()
    {
        _ghost.Text = string.Empty;
        if (_preview is null || _draft.Length == 0 || _input.Text != _draft || _input.SelectionLength != 0 ||
            _input.SelectionStart != _draft.Length || !_input.IsLoaded)
        {
            return;
        }
        string suffix = _preview.Suffix(_draft);
        if (suffix.Length == 0)
        {
            return;
        }
        Windows.Foundation.Rect edge = _input.GetRectFromCharacterIndex(_draft.Length - 1, true);
        double left = edge.X + _input.Padding.Left + _input.BorderThickness.Left;
        double width = _input.ActualWidth - left - Token<double>("DensityCaptionBarHeight");
        if (edge.Height <= 0 || edge.X < 0 || width <= 0)
        {
            return;
        }
        _ghost.MaxWidth = width;
        Canvas.SetLeft(_ghost, left);
        Canvas.SetTop(_ghost, edge.Y + _input.Padding.Top + _input.BorderThickness.Top);
        _ghost.Text = suffix;
    }

    private Button Row(AddressCandidate item, int mark)
    {
        Button button = new()
        {
            IsTabStop = false,
            AllowFocusOnInteraction = false,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            Background = Token<Brush>(mark <= 0 ? "SurfacePaneBrush" : "FocusSurfaceBrush"),
            BorderThickness = Token<Thickness>("SpacingNone"),
            Padding = Token<Thickness>("SpacingOperationBar"),
            Content = Content(item, mark),
        };
        ToolTipService.SetToolTip(button, item.Completion + "\n" + _resources.GetString("AddressClick"));
        AutomationProperties.SetName(button, item.Completion + "  " + _resources.GetString("AddressComplete"));
        button.Click += (_, _) => _accept(item);
        return button;
    }

    private Grid Content(AddressCandidate item, int mark)
    {
        Grid row = new() { ColumnSpacing = Token<double>("SpacingRowGap") };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Token<double>("SpacingRowGap")) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(3, GridUnitType.Star) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Token<double>("DensityAddressActionWidth")) });
        Add(row, 0, mark <= 0 ? string.Empty : "›", "FocusRingBrush");
        Add(row, 1, item.Name, mark < 0 ? "TextPrimaryBrush" : "FocusRingBrush");
        Add(row, 2, ContextPath(item), "TextSecondaryBrush");
        if (mark >= 0)
        {
            KeyboardKey key = mark == 0 ? KeyboardKey.Tab : KeyboardKey.Enter;
            string hint = _resources.GetString(mark == 0 || item.IsDistributionRoot ? "AddressComplete" : "AddressGo");
            Add(row, 3, _resources.GetString(key.LabelResourceKey) + "  " + hint, "FocusRingBrush");
        }
        return row;
    }

    private string ContextPath(AddressCandidate item)
    {
        if (item.Detail is not null)
        {
            return item.Detail;
        }
        string path = item.Path.CanonicalText;
        string parent = _draft[..(_draft.LastIndexOf('\\') + 1)];
        return path == item.Name || (parent.Length > 0 && path.StartsWith(parent, StringComparison.OrdinalIgnoreCase) &&
            !path.AsSpan(parent.Length).Contains('\\')) ? string.Empty : path;
    }

    private static void Add(Grid row, int column, string text, string brush)
    {
        TextBlock label = new()
        {
            Text = text,
            FontFamily = Token<FontFamily>("TypographyMonospaceFamily"),
            FontSize = Token<double>("TypographyMonospaceSize"),
            Foreground = Token<Brush>(brush),
            TextTrimming = TextTrimming.CharacterEllipsis,
            VerticalAlignment = VerticalAlignment.Center,
        };
        Grid.SetColumn(label, column);
        row.Children.Add(label);
    }
}
