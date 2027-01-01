using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using NeNeCommander.Application.Input;
using NeNeCommander.Presentation.WinUI.Settings;

namespace NeNeCommander.App.Views;

/// <summary>
/// Applies the settings editor's mapped keys to its native controls (ADR-0077). Movement only moves
/// focus through the items in display order; activation toggles the check box, selects the focused
/// radio option or closes, and every change reaches the session through the existing control handlers.
/// </summary>
internal sealed class SettingsKeyboardView
{
    private readonly Control[] _groups;
    private readonly Func<XamlRoot> _root;

    internal SettingsKeyboardView(Control[] groups, Func<XamlRoot> root)
    {
        ArgumentNullException.ThrowIfNull(groups);
        ArgumentNullException.ThrowIfNull(root);
        _groups = [.. groups];
        _root = root;
    }

    /// <summary>Applies one intent the settings context mapped.</summary>
    /// <param name="intent">Mapped settings intent.</param>
    /// <returns>Whether the intent was a movement or activation this view applied.</returns>
    internal bool Forward(UserIntent intent)
    {
        ArgumentNullException.ThrowIfNull(intent);
        Control[] items = Items();
        int current = IndexOfFocused(items);
        if (intent == UserIntent.MoveNext || intent == UserIntent.MovePrevious)
        {
            int next = SettingsFocusOrder.Move(current, items.Length, intent);
            if (next >= 0)
            {
                _ = items[next].Focus(FocusState.Keyboard);
                items[next].StartBringIntoView();
            }
            return true;
        }
        if (intent == UserIntent.Confirm)
        {
            Activate(current < 0 ? null : items[current]);
            return true;
        }
        return false;
    }

    // Native Tab treats the language choices as one stop. Vim and arrow keys reach every option.
    internal void Describe(SettingsHints hints, TextBlock guide, TextBlock destination, ViewTextResources resources)
    {
        Control[] items = Items();
        int current = IndexOfFocused(items);
        if (current < 0)
        {
            return;
        }
        Control active = items[current];
        int index = Array.FindIndex(_groups, item => item == active || (active is RadioButton && item is ItemsControl));
        if (index < 0)
        {
            return;
        }
        string Caption(int offset)
        {
            Control control = _groups[(index + offset + _groups.Length) % _groups.Length];
            return control.Name switch
            {
                "SettingsClose" => resources.GetString("SettingsCloseShort"),
                "SettingsShowHiddenAtLaunch" => resources.GetString("SettingsHiddenShort"),
                "SettingsShowKeyHints" => resources.GetString("SettingsHintsShort"),
                "SettingsLanguageOptions" => resources.GetString("SettingsLanguageLabel.Text"),
                "SettingsChooseScheme" => resources.GetString("SettingsColorSchemeLabel.Text"),
                _ => (control as Button)?.Content as string ?? string.Empty,
            };
        }
        guide.Text = hints.Guide(active);
        string targets = hints.DescribeTab(destination, Caption(1), Caption(-1));
        Microsoft.UI.Xaml.Automation.AutomationProperties.SetHelpText(destination, targets);
    }

    internal static void Activate(Control? item)
    {
        if (item is RadioButton scheme)
        {
            scheme.IsChecked = true;
        }
        else if (item is CheckBox check)
        {
            check.IsChecked = check.IsChecked is not true;
        }
        else if (item is ButtonBase button &&
            Microsoft.UI.Xaml.Automation.Peers.FrameworkElementAutomationPeer.CreatePeerForElement(button) is
                Microsoft.UI.Xaml.Automation.Provider.IInvokeProvider invoke)
        {
            invoke.Invoke();
        }
    }

    private int IndexOfFocused(Control[] items)
    {
        object? focused = FocusManager.GetFocusedElement(_root());
        for (int index = 0; index < items.Length; index++)
        {
            if (ReferenceEquals(items[index], focused))
            {
                return index;
            }
        }
        return -1;
    }

    private Control[] Items()
    {
        return [.. _groups.SelectMany(Expand)];
    }

    private static IEnumerable<Control> Expand(Control control)
    {
        return control is ItemsControl group ? Descendants(group).OfType<RadioButton>() : [control];
    }

    private static IEnumerable<DependencyObject> Descendants(DependencyObject parent)
    {
        int count = VisualTreeHelper.GetChildrenCount(parent);
        for (int index = 0; index < count; index++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(parent, index);
            yield return child;
            foreach (DependencyObject descendant in Descendants(child))
            {
                yield return descendant;
            }
        }
    }
}
