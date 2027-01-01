using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using NeNeCommander.App.Input;
using NeNeCommander.Application.Settings;
using Windows.System;

namespace NeNeCommander.App.Views;

internal sealed class ShortcutRecorder
{
    private readonly ShortcutEditor _editor;

    internal ShortcutRecorder(ShortcutEditor editor, string header)
    {
        _editor = editor;
        Field.Header = editor.Label(header);
        Field.PlaceholderText = editor.Label("ShortcutPress");
        Field.GotFocus += (_, _) =>
        {
            if (editor.Message.Length == 0)
            {
                editor.Report("ShortcutListening");
            }
        };
        Field.PreviewKeyDown += OnKey;
    }

    internal TextBox Field { get; } = new() { IsReadOnly = true, IsTabStop = true };

    internal string Text
    {
        get => Field.Text;
        set => Field.Text = value;
    }

    internal Grid WithClearButton()
    {
        Grid row = new() { ColumnSpacing = ShortcutEditor.Gap };
        row.ColumnDefinitions.Add(new ColumnDefinition());
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Button clear = new() { Content = _editor.Label("ShortcutClear"), VerticalAlignment = VerticalAlignment.Bottom };
        clear.Click += (_, _) => Clear();
        Grid.SetColumn(clear, 1);
        row.Children.Add(Field);
        row.Children.Add(clear);
        return row;
    }

    private void Clear()
    {
        Text = string.Empty;
        _editor.Report("ShortcutCleared");
    }

    internal bool RecordCurrent(AppShortcut chord)
    {
        if (Field.FocusState == FocusState.Unfocused)
        {
            return false;
        }
        Record(chord);
        return true;
    }

    private void OnKey(object sender, KeyRoutedEventArgs args)
    {
        if (args.Key is VirtualKey.Tab or VirtualKey.Escape or VirtualKey.Enter)
        {
            return;
        }
        args.Handled = true;
        if (args.KeyStatus.WasKeyDown || IsModifier(args.Key))
        {
            return;
        }
        if (args.Key is VirtualKey.Back or VirtualKey.Delete)
        {
            Clear();
            return;
        }
        Record(WinUiKeyboardInputTranslator.ApplicationKey(args));
    }

    private static bool IsModifier(VirtualKey key)
    {
        return key is VirtualKey.Control or VirtualKey.LeftControl or VirtualKey.RightControl or
            VirtualKey.Menu or VirtualKey.LeftMenu or VirtualKey.RightMenu or
            VirtualKey.Shift or VirtualKey.LeftShift or VirtualKey.RightShift or
            VirtualKey.LeftWindows or VirtualKey.RightWindows;
    }

    private void Record(AppShortcut? chord)
    {
        if (chord is null)
        {
            _editor.Report("ShortcutBadKey");
            return;
        }
        Text = chord.Label;
        _editor.Recorded(this, chord);
    }
}
