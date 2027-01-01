using System;
using System.Globalization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Application.Settings;

namespace NeNeCommander.App.Views;

internal sealed class ShortcutCatalogView
{
    private readonly ShortcutEditor _editor;
    private readonly ListView _items = new() { IsItemClickEnabled = true, SelectionMode = ListViewSelectionMode.Single };
    private readonly TextBlock _empty = new() { TextWrapping = TextWrapping.Wrap };
    private readonly TextBlock _heading = new();
    private readonly TextBlock _hint = new() { TextWrapping = TextWrapping.Wrap };

    internal ShortcutCatalogView(ShortcutEditor editor)
    {
        _editor = editor;
        _heading.Foreground = ShortcutEditor.BrushFor("FocusRingBrush");
        _hint.Foreground = ShortcutEditor.BrushFor("TextKeyHintBrush");
        _empty.Text = editor.Label("ShortcutEmpty");
        _items.MaxHeight = ShortcutEditor.Gap * 25;
        _items.ItemClick += (_, args) => editor.Edit(_items.Items.IndexOf(args.ClickedItem));
        AutomationProperties.SetName(_items, editor.Label("ShortcutList"));
        Add.Content = editor.Label("ShortcutAdd");
        Add.Style = (Style)Microsoft.UI.Xaml.Application.Current.Resources["AccentButtonStyle"];
        Add.Click += (_, _) => editor.Edit(-1);
        Toggle.Click += (_, _) => editor.EditToggle();
        Grid header = new() { Children = { _heading, Add } };
        _heading.VerticalAlignment = VerticalAlignment.Center;
        Add.HorizontalAlignment = HorizontalAlignment.Right;
        Body = new StackPanel
        {
            Spacing = ShortcutEditor.Gap,
            Children = { header, _empty, _items, _hint, new ShortcutImportView(editor).DropZone(), Toggle },
        };
    }

    internal StackPanel Body { get; }

    internal Button Add { get; } = new();

    internal Button Toggle { get; } = new() { HorizontalAlignment = HorizontalAlignment.Stretch };

    internal void Populate(ShortcutCatalog catalog, int index)
    {
        int count = catalog.Apps.Count;
        _heading.Text = _editor.Label("ShortcutList") + "  " + count.ToString(CultureInfo.CurrentCulture);
        Toggle.Content = _editor.Label("ShortcutGlobal") + "     " + (catalog.Toggle?.Label ?? _editor.Label("ShortcutNone"));
        _items.Items.Clear();
        _empty.Visibility = count == 0 ? Visibility.Visible : Visibility.Collapsed;
        _items.Visibility = count == 0 ? Visibility.Collapsed : Visibility.Visible;
        _hint.Text = _editor.Label(count == 0 ? "ShortcutFirst" : "ShortcutNavigation");
        foreach (RegisteredApp entry in catalog.Apps)
        {
            _items.Items.Add(Row(entry));
        }
        _items.SelectedIndex = count == 0 ? -1 : Math.Clamp(index, 0, count - 1);
    }

    internal void FocusRow()
    {
        if (_items.SelectedItem is not null)
        {
            _ = _items.Focus(FocusState.Keyboard);
            _items.ScrollIntoView(_items.SelectedItem);
            _items.UpdateLayout();
            Control control = _items.ContainerFromIndex(_items.SelectedIndex) as Control ?? _items;
            _ = control.Focus(FocusState.Keyboard);
            return;
        }
        _ = Add.Focus(FocusState.Keyboard);
    }

    private Grid Row(RegisteredApp app)
    {
        string path = app.Path.CanonicalText;
        string name = ShortcutEditor.FileName(path);
        TextBlock title = new() { Text = name, TextTrimming = TextTrimming.CharacterEllipsis };
        TextBlock location = new()
        {
            TextTrimming = TextTrimming.CharacterEllipsis,
            Foreground = ShortcutEditor.BrushFor("TextKeyHintBrush"),
            FontSize = (double)Microsoft.UI.Xaml.Application.Current.Resources["TypographyMonospaceSize"],
        };
        string folder = path[..Math.Max(3, path.Length - name.Length - 1)];
        if (folder.LastIndexOf('\\') > 2)
        {
            PathCaption.SetFullPath(location, folder);
        }
        else
        {
            location.Text = folder;
        }
        TextBlock key = new()
        {
            Text = app.Shortcut.Label,
            Foreground = ShortcutEditor.BrushFor("FocusRingBrush"),
            VerticalAlignment = VerticalAlignment.Center,
        };
        Grid row = new() { ColumnSpacing = ShortcutEditor.Gap };
        row.ColumnDefinitions.Add(new ColumnDefinition());
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        row.Children.Add(new StackPanel { Children = { title, location } });
        Grid.SetColumn(key, 1);
        row.Children.Add(key);
        ToolTipService.SetToolTip(row, path);
        AutomationProperties.SetName(row, name + ", " + key.Text + ", " + path + ", " + _editor.Label("ShortcutEditApp"));
        return row;
    }
}
