using System.Linq;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using NeNeCommander.Application.Input;
using NeNeCommander.Presentation.WinUI.Input;

namespace NeNeCommander.App.Views;

// Labels and Tab movement are resolved against the same displayed controls.
internal sealed class ShortcutHints
{
    private readonly ShortcutEditor _editor;
    private readonly ShortcutDialog _shell;
    private Border? _ring;

    internal ShortcutHints(ShortcutEditor editor, ShortcutDialog shell)
    {
        _editor = editor;
        _shell = shell;
    }

    internal void Render(ShortcutStops stops, ShortcutTextEntry text)
    {
        Control? current = stops.Current;
        _ring?.BorderBrush = null;
        _ring = (current as TextBox)?.Parent as Border;
        _ring?.BorderBrush = ShortcutEditor.BrushFor(text.IsEditing ? "TextPrimaryBrush" : "FocusRingBrush");
        if (current is null)
        {
            return;
        }
        if (_editor.IsEditingApp)
        {
            _shell.Dialog.CloseButtonText = _editor.Label(text.IsEditing ? "LauncherBack" : "ShortcutBack");
        }
        string next = Caption(stops.Destination(KeyboardKey.Tab, UserIntent.MoveNext));
        string previous = Caption(stops.Destination(KeyboardKey.Tab, UserIntent.MovePrevious));
        string tab = Key(KeyboardKey.Tab) + " → " + next;
        string reverse = _editor.Label("LauncherReverseTab") + " → " + previous;
        _shell.Destination.Text = tab;
        ToolTipService.SetToolTip(_shell.Destination, tab + "\n" + reverse);
        _shell.Guide.Text = text.IsEditing ? _editor.Label("LauncherEditing") + "    " + Key(KeyboardKey.Escape) +
            " " + _editor.Label("LauncherFinish") : Guide(current);
        AutomationProperties.SetHelpText(current, _shell.Guide.Text + "   " + tab + "   " + reverse);
    }

    private string Guide(Control current)
    {
        string vertical = Key(KeyboardKey.J) + Key(KeyboardKey.K) + " " + Key(KeyboardKey.Down) + Key(KeyboardKey.Up);
        string groups = Key(KeyboardKey.H) + Key(KeyboardKey.L) + " " + Key(KeyboardKey.Left) + Key(KeyboardKey.Right);
        string action = current switch
        {
            ListView => "LauncherEdit",
            TextBox field when field.Header is not null => "LauncherInput",
            TextBox => "LauncherNext",
            CheckBox => "LauncherSwitch",
            ToggleButton => "LauncherSwitch",
            _ => "LauncherActivate",
        };
        return vertical + "  " + _editor.Label(current is ListView ? "LauncherRow" : "LauncherMove") + "    " + groups + "  " +
            _editor.Label("LauncherGroup") + "    " + Key(KeyboardKey.Enter) + " " + _editor.Label(action);
    }

    private string Key(KeyboardKey key)
    {
        KeyBinding binding = KeyboardIntentMapper.LauncherBindings.First(item =>
            item.Key == key && item.Modifier == KeyboardModifier.None);
        return _editor.Label(binding.KeyLabelResourceKey);
    }

    private string Caption(Control? control)
    {
        return control switch
        {
            { Tag: string label } => _editor.Label(label),
            ListView => _editor.Label("ShortcutList"),
            TextBox field => field.Header as string ?? AutomationProperties.GetName(field),
            CheckBox box => (box.Content as TextBlock)?.Text ?? string.Empty,
            ToggleButton => _editor.Label("LauncherPlacement"),
            ComboBox => _editor.Label("ShortcutStore"),
            Button { Name: "CloseButton" } => _shell.Dialog.CloseButtonText,
            Button { Name: "PrimaryButton" } => _shell.Dialog.PrimaryButtonText,
            Button button => button.Content as string ?? string.Empty,
            _ => string.Empty,
        };
    }
}
