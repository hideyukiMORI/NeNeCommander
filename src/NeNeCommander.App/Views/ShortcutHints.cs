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
    private readonly SettingsHints _hints;
    private Border? _ring;

    internal ShortcutHints(ShortcutEditor editor, ShortcutDialog shell)
    {
        _editor = editor;
        _hints = new SettingsHints(editor.Label);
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
        string tab = _hints.DescribeTab(_shell.Destination, next, previous);
        _shell.Guide.Text = text.IsEditing ? _editor.Label("LauncherEditing") + "    " + _hints.Key(KeyboardKey.Escape) +
            " " + _editor.Label("LauncherFinish") : _hints.Guide(current);
        AutomationProperties.SetHelpText(current, _shell.Guide.Text + "   " + tab);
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
