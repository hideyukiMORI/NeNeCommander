using System.Collections.Generic;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using NeNeCommander.Application.Input;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Settings;

namespace NeNeCommander.App.Views;

// One tab stop for the list. The current item is resolved only when the list is entered.
internal sealed class ShortcutStops
{
    private readonly List<Control> _items = [];
    private readonly object? _focused;
    private readonly int _index;

    internal ShortcutStops(ShortcutDialog shell)
    {
        _focused = FocusManager.GetFocusedElement(shell.Dialog.XamlRoot);
        Collect(shell.Page);
        foreach (string name in new[] { "PrimaryButton", "CloseButton" })
        {
            string caption = name == "PrimaryButton" ? shell.Dialog.PrimaryButtonText : shell.Dialog.CloseButtonText;
            if (!string.IsNullOrEmpty(caption) && FindButton(shell.Dialog, name) is Button button && button.IsEnabled && button.Visibility == Visibility.Visible)
            {
                _items.Add(button);
            }
        }
        _index = _items.FindIndex(OwnsFocus);
    }

    internal Control? Current => _index < 0 ? null : _items[_index];

    private bool OwnsFocus(Control control)
    {
        return ReferenceEquals(_focused, control) ||
            (control is ListView list && _focused is ListViewItem row && list.IndexFromContainer(row) >= 0);
    }

    internal Control? Destination(KeyboardKey key, UserIntent intent)
    {
        int next = LauncherKeyboard.Destination(_index, _items.Count, key, intent);
        return next < 0 ? null : _items[next];
    }

    internal void Move(KeyboardKey key, UserIntent intent)
    {
        if (Current is ListView rows && LauncherKeyboard.MovesRow(key))
        {
            int index = _focused is ListViewItem row ? rows.IndexFromContainer(row) : rows.SelectedIndex;
            int next = SettingsFocusOrder.Move(index, rows.Items.Count, intent);
            if (next != index && next >= 0)
            {
                rows.SelectedIndex = next;
                FocusList(rows);
            }
            return;
        }
        Control? target = Destination(key, intent);
        if (target is ListView list)
        {
            FocusList(list);
        }
        else if (target is not null && target.Focus(FocusState.Keyboard))
        {
            target.StartBringIntoView();
        }
    }

    internal static void FocusList(ListView list)
    {
        _ = list.Focus(FocusState.Keyboard);
        if (list.SelectedItem is not null)
        {
            list.ScrollIntoView(list.SelectedItem);
            list.UpdateLayout();
            if (list.ContainerFromIndex(list.SelectedIndex) is Control row)
            {
                _ = row.Focus(FocusState.Keyboard);
                row.StartBringIntoView();
            }
        }
    }

    private void Collect(UIElement? element)
    {
        if (element is null || element.Visibility != Visibility.Visible || element is Control { IsEnabled: false })
        {
            return;
        }
        switch (element)
        {
            case Panel panel:
                foreach (UIElement child in panel.Children)
                {
                    Collect(child);
                }
                break;
            case Border border:
                Collect(border.Child);
                break;
            case Expander expander:
                if (FocusManager.FindFirstFocusableElement(expander) is Control header)
                {
                    _items.Add(header);
                }
                if (expander.IsExpanded)
                {
                    Collect(expander.Content as UIElement);
                }
                break;
            case ListView list:
                _items.Add(list);
                break;
            case Control { IsTabStop: true } control:
                _items.Add(control);
                break;
            default:
                break;
        }
    }

    private static Button? FindButton(DependencyObject parent, string name)
    {
        if (parent is Button button && button.Name == name)
        {
            return button;
        }
        int count = VisualTreeHelper.GetChildrenCount(parent);
        for (int index = 0; index < count; index++)
        {
            if (FindButton(VisualTreeHelper.GetChild(parent, index), name) is Button found)
            {
                return found;
            }
        }
        return null;
    }
}
