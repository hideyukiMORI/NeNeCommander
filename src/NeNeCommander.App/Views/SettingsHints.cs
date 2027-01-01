using System;
using System.Linq;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using NeNeCommander.Presentation.WinUI.Input;

namespace NeNeCommander.App.Views;

internal sealed class SettingsHints
{
    private readonly Func<string, string> _label;

    internal SettingsHints(Func<string, string> label)
    {
        _label = label;
    }

    internal string DescribeTab(TextBlock destination, string next, string previous)
    {
        string tab = Key(KeyboardKey.Tab) + " → " + next;
        string reverse = _label("LauncherReverseTab") + " → " + previous;
        destination.Text = tab;
        ToolTipService.SetToolTip(destination, tab + "\n" + reverse);
        return tab + "   " + reverse;
    }

    internal string Guide(Control current)
    {
        string vertical = Key(KeyboardKey.J) + Key(KeyboardKey.K) + " " + Key(KeyboardKey.Down) + Key(KeyboardKey.Up);
        string groups = Key(KeyboardKey.H) + Key(KeyboardKey.L) + " " + Key(KeyboardKey.Left) + Key(KeyboardKey.Right);
        string action = current switch
        {
            Button { Name: "SettingsClose" } => "SettingsCloseShort",
            Button { Name: "SettingsApplications" or "SettingsChooseScheme" } => "SettingsOpenShort",
            ListView => "LauncherEdit",
            TextBox field when field.Header is not null => "LauncherInput",
            TextBox => "LauncherNext",
            CheckBox => "LauncherSwitch",
            RadioButton => "LauncherActivate",
            ToggleButton => "LauncherSwitch",
            _ => "LauncherActivate",
        };
        return vertical + "  " + _label(current is ListView ? "LauncherRow" : "LauncherMove") + "    " + groups + "  " +
            _label("LauncherGroup") + "    " + Key(KeyboardKey.Enter) + " " + _label(action);
    }

    internal string Key(KeyboardKey key)
    {
        KeyBinding binding = KeyboardIntentMapper.LauncherBindings.First(item =>
            item.Key == key && item.Modifier == KeyboardModifier.None);
        return _label(binding.KeyLabelResourceKey);
    }
}
