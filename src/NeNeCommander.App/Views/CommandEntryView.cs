using System;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using NeNeCommander.Application.Input;
using NeNeCommander.Presentation.WinUI.Commands;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.App.Views;

/// <summary>Renders the command-entry buttons and forwards their existing typed intents.</summary>
internal sealed class CommandEntryView
{
    private readonly StackPanel _root;
    private readonly ScrollViewer _details;
    private readonly Button[] _buttons;
    private readonly ViewTextResources _resources;
    private readonly Action<UserIntent> _forward;
    private MenuFlyout? _sourceMenu;

    internal bool IsSourceMenuOpen => _sourceMenu?.IsOpen == true;

    internal CommandEntryView(StackPanel root, ScrollViewer details, ViewTextResources resources, Action<UserIntent> forward)
    {
        _root = root;
        _details = details;
        _root.LosingFocus += OnCommandLosingFocus;
        _details.LosingFocus += OnDetailsLosingFocus;
        _resources = resources;
        _forward = forward;
        _buttons = [.. root.Children.OfType<Button>()];
        foreach (Button button in _buttons)
        {
            button.Click += OnClick;
        }
    }

    internal void Render(CommandEntryPresentation presentation)
    {
        for (int index = 0; index < _buttons.Length; index++)
        {
            Button button = _buttons[index];
            CommandEntryButton entry = presentation.Buttons[index];
            button.Tag = entry.Intent;
            button.IsEnabled = presentation.IsEnabled;
            AutomationProperties.SetName(button, _resources.GetString(entry.LabelResourceKey));
            AutomationProperties.SetAcceleratorKey(button, _resources.GetString(entry.ShortcutResourceKey));
            ToolTipService.SetToolTip(button, CommandEntryPresenter.ToolTipFor(entry, _resources.GetString));
            if (entry.Intent is SelectionPickerOpening)
            {
                RenderSourceMenu(button);
            }
        }
    }

    private void RenderSourceMenu(Button button)
    {
        if (button.Flyout is not MenuFlyout menu)
        {
            menu = new MenuFlyout();
            foreach (SelectionPickerOpening opening in SelectionPickerSourceMenu.Entries)
            {
                MenuFlyoutItem item = new() { Tag = opening };
                item.Click += OnSourceClick;
                menu.Items.Add(item);
            }
            button.Flyout = menu;
            _sourceMenu = menu;
        }
        foreach (MenuFlyoutItem item in menu.Items.OfType<MenuFlyoutItem>())
        {
            if (item.Tag is SelectionPickerOpening opening)
            {
                string labelKey = SelectionPickerSourceMenu.LabelFor(opening.Source);
                item.Text = _resources.GetString(labelKey);
                AutomationProperties.SetAutomationId(item, labelKey);
            }
        }
    }

    private void OnSourceClick(object sender, RoutedEventArgs args)
    {
        if (sender is MenuFlyoutItem { IsEnabled: true, Tag: SelectionPickerOpening opening })
        {
            _forward(opening);
        }
    }

    internal bool ContainsFocus(object? focused)
    {
        DependencyObject? current = focused as DependencyObject;
        while (current is not null)
        {
            if (ReferenceEquals(current, _root) || ReferenceEquals(current, _details))
            {
                return true;
            }
            current = VisualTreeHelper.GetParent(current);
        }
        return false;
    }

    internal void FocusFirst()
    {
        _ = _buttons.FirstOrDefault(button => button.IsEnabled)?.Focus(FocusState.Keyboard);
    }

    private void OnCommandLosingFocus(UIElement sender, LosingFocusEventArgs args)
    {
        if (_details.Visibility != Visibility.Visible)
        {
            return;
        }
        bool wraps = args.Direction switch
        {
            FocusNavigationDirection.Next => ReferenceEquals(args.OldFocusedElement, _buttons[^1]) && ReferenceEquals(args.NewFocusedElement, _buttons[0]),
            FocusNavigationDirection.Previous => ReferenceEquals(args.OldFocusedElement, _buttons[0]) && ReferenceEquals(args.NewFocusedElement, _buttons[^1]),
            FocusNavigationDirection.None or FocusNavigationDirection.Up or FocusNavigationDirection.Down or FocusNavigationDirection.Left or FocusNavigationDirection.Right => false,
            _ => false,
        };
        if (wraps)
        {
            _ = args.TrySetNewFocusedElement(_details);
        }
    }

    private void OnDetailsLosingFocus(UIElement sender, LosingFocusEventArgs args)
    {
        Button? target = args.Direction switch
        {
            FocusNavigationDirection.Next => _buttons.FirstOrDefault(button => button.IsEnabled),
            FocusNavigationDirection.Previous => _buttons.LastOrDefault(button => button.IsEnabled),
            FocusNavigationDirection.None or FocusNavigationDirection.Up or FocusNavigationDirection.Down or FocusNavigationDirection.Left or FocusNavigationDirection.Right => null,
            _ => null,
        };
        if (target is not null)
        {
            _ = args.TrySetNewFocusedElement(target);
        }
    }

    private void OnClick(object sender, RoutedEventArgs args)
    {
        if (sender is Button { IsEnabled: true, Flyout: null, Tag: UserIntent intent })
        {
            _forward(intent);
        }
    }
}
