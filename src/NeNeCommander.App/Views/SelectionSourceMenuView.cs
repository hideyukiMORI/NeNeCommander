using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Application.Input;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.App.Views;

// Both entry points expose the same ordered, localized set of explicit choices.
internal static class SelectionSourceMenuView
{
    internal static MenuFlyout Create(RoutedEventHandler choose)
    {
        MenuFlyout menu = new();
        foreach (SelectionPickerOpening opening in SelectionPickerSourceMenu.Entries)
        {
            MenuFlyoutItem item = new() { Tag = opening };
            item.Click += choose;
            menu.Items.Add(item);
        }
        return menu;
    }

    internal static void Localize(MenuFlyout menu, ViewTextResources resources)
    {
        foreach (MenuFlyoutItem item in menu.Items.OfType<MenuFlyoutItem>())
        {
            if (item.Tag is SelectionPickerOpening opening)
            {
                string key = SelectionPickerSourceMenu.LabelFor(opening.Source);
                item.Text = resources.GetString(key);
                AutomationProperties.SetAutomationId(item, key);
            }
        }
    }
}
