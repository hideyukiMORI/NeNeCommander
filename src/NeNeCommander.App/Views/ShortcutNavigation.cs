using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using NeNeCommander.Application.Input;
using NeNeCommander.Presentation.WinUI.Input;

namespace NeNeCommander.App.Views;

internal sealed class ShortcutNavigation
{
    private readonly ShortcutEditor _editor;
    private readonly ShortcutDialog _shell;
    private readonly ShortcutAppForm _app;
    private readonly ShortcutRecorder _toggle;
    private readonly ShortcutHints _hints;

    internal ShortcutNavigation(ShortcutEditor editor, ShortcutDialog shell, ShortcutAppForm app, ShortcutRecorder toggle)
    {
        _editor = editor;
        _shell = shell;
        _app = app;
        _toggle = toggle;
        _hints = new ShortcutHints(editor, shell);
        _shell.Dialog.GotFocus += (_, _) => Refresh();
        _shell.Dialog.Opened += (_, _) => Refresh();
        _app.Text.ModeChanged += Refresh;
        _app.Placement.Expanding += (_, _) => Refresh();
        _app.Placement.Collapsed += (_, _) => Refresh();
        _ = _shell.Dialog.RegisterPropertyChangedCallback(ContentDialog.IsPrimaryButtonEnabledProperty, (_, _) => Refresh());
    }

    private Control? Focused => FocusManager.GetFocusedElement(_shell.Dialog.XamlRoot) as Control;

    internal void Refresh()
    {
        _ = _shell.Dialog.DispatcherQueue.TryEnqueue(() =>
        {
            if (_shell.Dialog.IsLoaded && !_shell.BusyNow)
            {
                _hints.Render(new ShortcutStops(_shell), _app.Text);
            }
        });
    }

    internal bool Route(KeyboardIntentMapper mapper, KeyboardInput input)
    {
        if (_app.Text.Composing || _app.PickerOpen)
        {
            mapper.ObserveNativeInput(input);
            return false;
        }
        KeyboardContext context = _app.Text.IsEditing && input.Key != KeyboardKey.Enter
            ? KeyboardContext.TextEntry : KeyboardContext.Settings;
        KeyboardInput contextual = KeyboardInput.Create(input.Key, input.Modifier, input.RepeatState, context);
        KeyboardMappingOutcome outcome = mapper.MapLauncher(contextual);
        if (outcome is MappedKeyboardIntent mapped)
        {
            Apply(mapped.Intent, input.Key);
            return true;
        }
        return outcome is KeyboardConsumed;
    }

    private void Apply(UserIntent intent, KeyboardKey key)
    {
        if (_app.Text.IsEditing)
        {
            _app.Text.Finish();
            Refresh();
            if (intent == UserIntent.Escape || intent == UserIntent.Confirm)
            {
                return;
            }
        }
        if (intent == UserIntent.Escape)
        {
            _editor.Back();
        }
        else if (!_shell.BusyNow)
        {
            ShortcutStops stops = new(_shell);
            if (intent == UserIntent.Confirm)
            {
                Activate(stops);
            }
            else
            {
                stops.Move(key, intent);
            }
        }
    }

    private void OpenFocusedRow(ListView list)
    {
        int index = Focused is ListViewItem row ? list.IndexFromContainer(row) : list.SelectedIndex;
        if (index >= 0)
        {
            _editor.Edit(index);
        }
    }

    private void Activate(ShortcutStops stops)
    {
        Control? current = stops.Current;
        if (current is ListView list)
        {
            OpenFocusedRow(list);
        }
        else if (current is TextBox field)
        {
            if (field == _toggle.Field || field == _app.Key)
            {
                stops.Move(KeyboardKey.Tab, UserIntent.MoveNext);
            }
            else
            {
                _app.Text.Start(field);
            }
        }
        else if (current is ToggleButton and not CheckBox)
        {
            _app.Placement.IsExpanded = !_app.Placement.IsExpanded;
        }
        else if (current is ComboBox picker)
        {
            picker.IsDropDownOpen = true;
        }
        else
        {
            SettingsKeyboardView.Activate(current);
        }
    }
}
