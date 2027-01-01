using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using NeNeCommander.App.Input;
using NeNeCommander.Application.Settings;
using NeNeCommander.Presentation.WinUI.Input;
using Windows.System;

namespace NeNeCommander.App.Views;

internal sealed class ShortcutRecorder
{
    private readonly ShortcutEditor _editor;

    internal ShortcutRecorder(ShortcutEditor editor, string header)
    {
        _editor = editor;
        Field.Tag = header == "ShortcutToggle" ? "LauncherGlobal" : "LauncherKey";
        string label = editor.Label(header);
        AutomationProperties.SetName(Field, label);
        Border ring = new()
        {
            Child = Field,
            BorderThickness = (Thickness)Microsoft.UI.Xaml.Application.Current.Resources["BorderNameEntryThickness"],
            CornerRadius = (CornerRadius)Microsoft.UI.Xaml.Application.Current.Resources["RadiusNameEntry"],
        };
        Body = new StackPanel
        {
            Spacing = ShortcutEditor.Gap,
            Children = { new TextBlock { Text = label, TextWrapping = TextWrapping.Wrap }, ring },
        };
        Field.PlaceholderText = editor.Label(header == "ShortcutToggle" ? "ShortcutTogglePress" : "ShortcutPress");
        Field.GotFocus += (_, _) =>
        {
            if (editor.Message.Length == 0)
            {
                editor.Report("ShortcutListening");
            }
        };
        Field.PreviewKeyDown += OnKey;
    }

    internal StackPanel Body { get; }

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
        row.Children.Add(Body);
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
        AppShortcut? chord = WinUiKeyboardInputTranslator.ApplicationKey(args);
        if (chord is null && PassCharacter(args))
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
        Record(chord);
    }

    private static bool PassCharacter(KeyRoutedEventArgs args)
    {
        return args.Key is not (VirtualKey.Back or VirtualKey.Delete) && !IsModifier(args.Key) &&
            WinUiKeyboardInputTranslator.TranslateKey(args, KeyboardContext.Settings).Modifier == KeyboardModifier.None;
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
