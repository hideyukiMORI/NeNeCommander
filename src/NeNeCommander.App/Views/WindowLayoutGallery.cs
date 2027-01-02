using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using NeNeCommander.Application.Windowing;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Windowing;

namespace NeNeCommander.App.Views;

/// <summary>Interactive diagrams backed by the same regions that the planner consumes.</summary>
internal sealed class WindowLayoutGallery
{
    private readonly ViewTextResources _resources;
    private readonly TextBlock _guide;
    private readonly Action<WindowLayoutZone> _place;
    private readonly WindowLayoutSelection _selection = new();
    private readonly List<List<Button>> _buttons = [];
    private readonly List<string> _numbers = [];
    private Button? _marked;

    internal WindowLayoutGallery(ViewTextResources resources, Grid panel, TextBlock guide, Action<WindowLayoutZone> place)
    {
        _resources = resources;
        _guide = guide;
        _place = place;
        for (int index = 0; index < 3; index++)
        {
            panel.ColumnDefinitions.Add(new ColumnDefinition());
            panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        }
        foreach (WindowAdjustmentKeyBinding binding in KeyboardIntentMapper.WindowAdjustmentBindings)
        {
            if (binding.Action is WindowAdjustmentKeyAction.ChooseLayout choice)
            {
                string number = resources.GetString(binding.KeyLabelResourceKey);
                _numbers.Add(number);
                Grid tile = Build(choice.Index, number);
                Grid.SetColumn(tile, choice.Index % panel.ColumnDefinitions.Count);
                Grid.SetRow(tile, choice.Index / panel.ColumnDefinitions.Count);
                panel.Children.Add(tile);
            }
        }
        resources.Changed += (_, _) => RefreshLabels();
        AutomationProperties.SetLiveSetting(guide, AutomationLiveSetting.Polite);
        Clear();
    }

    private static T Token<T>(string name)
    {
        return (T)Microsoft.UI.Xaml.Application.Current.Resources[name];
    }

    private void RefreshLabels()
    {
        for (int layout = 0; layout < _buttons.Count; layout++)
        {
            for (int index = 0; index < _buttons[layout].Count; index++)
            {
                string caption = Caption(_numbers[layout], WindowLayoutZone.Layouts[layout][index]);
                Button button = _buttons[layout][index];
                ToolTipService.SetToolTip(button, caption);
                AutomationProperties.SetName(button, caption);
            }
        }
        Clear();
    }

    private Grid Build(int layout, string number)
    {
        double unit = Token<double>("DensityCaptionBarHeight");
        Grid diagram = new() { Height = unit * 2 };
        for (int i = 0; i < WindowLayoutZone.Divisions; i++)
        {
            diagram.ColumnDefinitions.Add(new ColumnDefinition());
            diagram.RowDefinitions.Add(new RowDefinition());
        }
        List<Button> buttons = [];
        _buttons.Add(buttons);
        foreach (WindowLayoutZone zone in WindowLayoutZone.Layouts[layout])
        {
            Button cell = Region(zone, number);
            buttons.Add(cell);
            diagram.Children.Add(cell);
        }
        TextBlock label = new()
        {
            Text = number,
            Foreground = Token<Brush>("TextKeyHintBrush"),
            VerticalAlignment = VerticalAlignment.Center,
        };
        Grid tile = new() { ColumnSpacing = Token<double>("SpacingKeyHintGap") };
        tile.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        tile.ColumnDefinitions.Add(new ColumnDefinition());
        Grid.SetColumn(diagram, 1);
        tile.Children.Add(label);
        tile.Children.Add(diagram);
        return tile;
    }

    private Button Region(WindowLayoutZone zone, string number)
    {
        Button cell = new()
        {
            AllowFocusOnInteraction = false,
            IsTabStop = false,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch,
            Padding = Token<Thickness>("SpacingNone"),
            Margin = Token<Thickness>("BorderKeyCapThickness"),
            CornerRadius = Token<CornerRadius>("RadiusNameEntry"),
            MinWidth = 0,
            MinHeight = 0,
        };
        cell.Resources["ButtonBackground"] = Token<Brush>("SurfaceWindowBrush");
        cell.Resources["ButtonBorderBrush"] = Token<Brush>("TextKeyHintBrush");
        cell.Resources["ButtonBackgroundPointerOver"] = Token<Brush>("FocusRingBrush");
        cell.Resources["ButtonBackgroundPressed"] = Token<Brush>("FocusSurfaceBrush");
        string name = Caption(number, zone);
        AutomationProperties.SetName(cell, name);
        ToolTipService.SetToolTip(cell, name);
        Grid.SetColumn(cell, zone.Left);
        Grid.SetColumnSpan(cell, zone.Right - zone.Left);
        Grid.SetRow(cell, zone.Top);
        Grid.SetRowSpan(cell, zone.Bottom - zone.Top);
        cell.Click += (_, _) => _place(zone);
        return cell;
    }

    private string Caption(string number, WindowLayoutZone zone)
    {
        string key = zone.Top > 0 ? "Bottom" : zone.Bottom < WindowLayoutZone.Divisions ? "Top" : string.Empty;
        key += zone.Left == 0 && zone.Right == WindowLayoutZone.Divisions ? string.Empty
            : zone.Left == 0 ? "Left" : zone.Right == WindowLayoutZone.Divisions ? "Right" : "Middle";
        return number + "  " + _resources.GetString("WindowZone" + key);
    }

    internal bool Handle(WindowAdjustmentKeyAction action)
    {
        if (action == WindowAdjustmentKeyAction.ApplyLayout)
        {
            if (_selection.Current is WindowLayoutZone target)
            {
                _place(target);
                return true;
            }
            return false;
        }
        if (!_selection.Navigate(action))
        {
            return false;
        }
        Unmark();
        Button active = _buttons[_selection.Layout][_selection.Position];
        _marked = active;
        active.Background = Token<Brush>("FocusRingBrush");
        active.Foreground = Token<Brush>("SurfacePaneBrush");
        active.Content = "✓";
        active.StartBringIntoView();
        string movement = string.Concat(KeyboardIntentMapper.WindowAdjustmentBindings
            .Where(binding => binding.HintGroup == WindowAdjustmentHintGroup.Move)
            .Select(binding => _resources.GetString(binding.KeyLabelResourceKey)));
        _guide.Text = AutomationProperties.GetName(active) + "    " + movement + " " + _resources.GetString("WindowLayoutPick") +
            "    " + Key(WindowAdjustmentKeyAction.ApplyLayout) + " " + _resources.GetString("WindowLayoutApply");
        FrameworkElementAutomationPeer.FromElement(_guide)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        return true;
    }

    internal void Clear()
    {
        Unmark();
        _selection.Clear();
        _guide.Text = _numbers[0] + "–" + _numbers[^1] + "  " + _resources.GetString("WindowLayoutChoose") +
            "    " + Key(WindowAdjustmentKeyAction.NextLayout) + "  " + _resources.GetString("WindowLayoutNext") +
            "    " + Key(WindowAdjustmentKeyAction.ApplyLayout) + "  " + _resources.GetString("WindowLayoutFinish");
    }

    private void Unmark()
    {
        if (_marked is Button previous)
        {
            previous.ClearValue(Control.BackgroundProperty);
            previous.ClearValue(Control.ForegroundProperty);
            previous.Content = null;
            _marked = null;
        }
    }

    private string Key(WindowAdjustmentKeyAction action)
    {
        return _resources.GetString(KeyboardIntentMapper.WindowAdjustmentBindings.First(b => b.Action == action).KeyLabelResourceKey);
    }
}
