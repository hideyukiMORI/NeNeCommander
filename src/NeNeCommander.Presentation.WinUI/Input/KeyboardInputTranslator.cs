using NeNeCommander.Application.Settings;
using Windows.System;
using Windows.UI.Core;

namespace NeNeCommander.Presentation.WinUI.Input;

internal static class KeyboardInputTranslator
{
    internal static AppShortcut? TranslateShortcut(VirtualKey key, VirtualKeyModifiers modifiers)
    {
        string? prefix = modifiers switch
        {
            VirtualKeyModifiers.None or VirtualKeyModifiers.Control or VirtualKeyModifiers.Menu or
                VirtualKeyModifiers.Shift or VirtualKeyModifiers.Windows => null,
            VirtualKeyModifiers.Control | VirtualKeyModifiers.Menu => "Ctrl+Alt",
            VirtualKeyModifiers.Control | VirtualKeyModifiers.Shift => "Ctrl+Shift",
            VirtualKeyModifiers.Control | VirtualKeyModifiers.Menu | VirtualKeyModifiers.Shift => "Ctrl+Alt+Shift",
            _ => null,
        };
        return AppShortcut.FromKey(prefix, (int)key);
    }

    internal static KeyboardInput TranslateKeyData(
        int virtualKey,
        KeyRepeatState repeatState,
        KeyboardContext context,
        KeyboardModifier modifier)
    {
        KeyboardKey key = virtualKey switch
        {
            (int)VirtualKey.Down => KeyboardKey.Down,
            (int)VirtualKey.Up => KeyboardKey.Up,
            (int)VirtualKey.Left => KeyboardKey.Left,
            (int)VirtualKey.Right => KeyboardKey.Right,
            (int)VirtualKey.Back => KeyboardKey.Backspace,
            (int)VirtualKey.Enter => KeyboardKey.Enter,
            (int)VirtualKey.PageDown => KeyboardKey.PageDown,
            (int)VirtualKey.PageUp => KeyboardKey.PageUp,
            (int)VirtualKey.Home => KeyboardKey.Home,
            (int)VirtualKey.End => KeyboardKey.End,
            (int)VirtualKey.Tab => KeyboardKey.Tab,
            (int)VirtualKey.Space => KeyboardKey.Space,
            (int)VirtualKey.Escape => KeyboardKey.Escape,
            (int)VirtualKey.F1 => KeyboardKey.F1,
            (int)VirtualKey.F2 => KeyboardKey.F2,
            (int)VirtualKey.F3 => KeyboardKey.F3,
            (int)VirtualKey.F4 => KeyboardKey.F4,
            (int)VirtualKey.F5 => KeyboardKey.F5,
            (int)VirtualKey.F6 => KeyboardKey.F6,
            (int)VirtualKey.F7 => KeyboardKey.F7,
            (int)VirtualKey.F8 => KeyboardKey.F8,
            (int)VirtualKey.F10 => KeyboardKey.F10,
            (int)VirtualKey.Application => KeyboardKey.Apps,
            _ => modifier == KeyboardModifier.Control ? TranslateControlKey(virtualKey) : KeyboardKey.Other,
        };
        return KeyboardInput.Create(key, modifier, repeatState, context);
    }

    private static KeyboardKey TranslateControlKey(int virtualKey)
    {
        return virtualKey switch
        {
            (int)VirtualKey.B => KeyboardKey.B,
            (int)VirtualKey.W => KeyboardKey.W,
            (int)VirtualKey.G => KeyboardKey.LowerG,
            (int)VirtualKey.Number1 => KeyboardKey.One,
            (int)VirtualKey.Number2 => KeyboardKey.Two,
            (int)VirtualKey.Number3 => KeyboardKey.Three,
            (int)VirtualKey.Number4 => KeyboardKey.Four,
            (int)VirtualKey.Number5 => KeyboardKey.Five,
            (int)VirtualKey.Number6 => KeyboardKey.Six,
            (int)VirtualKey.Number7 => KeyboardKey.Seven,
            (int)VirtualKey.Number8 => KeyboardKey.Eight,
            (int)VirtualKey.Number9 => KeyboardKey.Nine,
            188 => KeyboardKey.Comma,
            _ => KeyboardKey.Other,
        };
    }

    internal static KeyboardInput TranslateCharacterData(
        char character,
        KeyRepeatState repeatState,
        KeyboardContext context,
        KeyboardModifier modifier)
    {
        KeyboardKey key = character switch
        {
            'a' => KeyboardKey.A,
            '*' => KeyboardKey.Star,
            'd' or '\u0004' => KeyboardKey.D,
            'e' => KeyboardKey.E,
            '/' => KeyboardKey.Slash,
            'b' or '\u0002' => KeyboardKey.B,
            'G' => KeyboardKey.UpperG,
            'g' or '\u0007' => KeyboardKey.LowerG,
            'h' => KeyboardKey.H,
            'j' => KeyboardKey.J,
            'k' => KeyboardKey.K,
            'c' when context == KeyboardContext.WindowAdjustment && modifier == KeyboardModifier.None => KeyboardKey.C,
            'm' => KeyboardKey.M,
            'n' => KeyboardKey.N,
            'w' or '' => KeyboardKey.W,
            '+' => KeyboardKey.Plus,
            '-' => KeyboardKey.Minus,
            'l' or '\u000c' => KeyboardKey.L,
            'p' or '\u0010' => KeyboardKey.P,
            'r' or '\u0012' => KeyboardKey.R,
            'u' or '\u0015' => KeyboardKey.U,
            ',' => KeyboardKey.Comma,
            '1' => KeyboardKey.One,
            '2' => KeyboardKey.Two,
            '3' => KeyboardKey.Three,
            '4' => KeyboardKey.Four,
            '5' => KeyboardKey.Five,
            '6' => KeyboardKey.Six,
            '7' => KeyboardKey.Seven,
            '8' => KeyboardKey.Eight,
            '9' => KeyboardKey.Nine,
            _ => TranslateModifiedCharacter(character, context, modifier),
        };
        return KeyboardInput.Create(key, modifier, repeatState, context);
    }

    private static KeyboardKey TranslateModifiedCharacter(char character, KeyboardContext context, KeyboardModifier modifier)
    {
        return context == KeyboardContext.WindowAdjustment && modifier == KeyboardModifier.Shift
            ? character switch
            {
                'H' => KeyboardKey.H,
                'J' => KeyboardKey.J,
                'K' => KeyboardKey.K,
                'L' => KeyboardKey.L,
                _ => KeyboardKey.Other,
            }
            : TranslateControlCharacter(character, context, modifier);
    }

    private static KeyboardKey TranslateControlCharacter(char character, KeyboardContext context, KeyboardModifier modifier)
    {
        return modifier != KeyboardModifier.Control ? KeyboardKey.Other : character switch
        {
            '\u0005' => KeyboardKey.E,
            '\u0008' => KeyboardKey.H,
            'A' or '\u0001' when context == KeyboardContext.FileList => KeyboardKey.A,
            'c' or 'C' or '\u0003' when context == KeyboardContext.FileList => KeyboardKey.C,
            'x' or 'X' or '\u0018' when context == KeyboardContext.FileList => KeyboardKey.X,
            'v' or 'V' or '\u0016' when context == KeyboardContext.FileList => KeyboardKey.V,
            _ => KeyboardKey.Other,
        };
    }

    internal static KeyboardModifier TranslateModifierState(
        CoreVirtualKeyStates controlState,
        CoreVirtualKeyStates altState)
    {
        bool controlPressed = IsPressed(controlState);
        bool altPressed = IsPressed(altState);
        return controlPressed && altPressed
            ? KeyboardModifier.Other
            : controlPressed
                ? KeyboardModifier.Control
                : altPressed ? KeyboardModifier.Alt : KeyboardModifier.None;
    }

    private static bool IsPressed(CoreVirtualKeyStates state)
    {
        return (state & CoreVirtualKeyStates.Down) == CoreVirtualKeyStates.Down;
    }

    internal static bool RequiresShiftState(int virtualKey, KeyboardContext context)
    {
        return NeedsAddressShift(virtualKey, context) || (context == KeyboardContext.WindowAdjustment && virtualKey is
            (int)VirtualKey.Left or (int)VirtualKey.Right or (int)VirtualKey.Up or (int)VirtualKey.Down) ||
            (virtualKey == (int)VirtualKey.Tab && (context == KeyboardContext.Settings || context == KeyboardContext.TextEntry)) ||
            virtualKey == (int)VirtualKey.F10 || (context == KeyboardContext.FileList &&
            virtualKey is (int)VirtualKey.F4 or (int)VirtualKey.Up or (int)VirtualKey.Down or (int)VirtualKey.PageUp or
                (int)VirtualKey.PageDown or (int)VirtualKey.Home or (int)VirtualKey.End);
    }

    private static bool NeedsAddressShift(int virtualKey, KeyboardContext context)
    {
        return context == KeyboardContext.AddressEntry && virtualKey is
            (int)VirtualKey.Up or (int)VirtualKey.Down or (int)VirtualKey.Tab;
    }

    internal static bool RequiresCharacterShiftState(char character, KeyboardContext context)
    {
        return (context == KeyboardContext.WindowAdjustment && character is 'H' or 'J' or 'K' or 'L' or 'h' or 'j' or 'k' or 'l') ||
            (context == KeyboardContext.FileList && character is
            'a' or 'A' or '\u0001' or 'c' or 'C' or '\u0003' or
            'x' or 'X' or '\u0018' or
            'v' or 'V' or '\u0016');
    }

    internal static KeyboardModifier TranslateShiftModifierState(
        CoreVirtualKeyStates controlState,
        CoreVirtualKeyStates altState,
        CoreVirtualKeyStates shiftState)
    {
        KeyboardModifier commandModifier = TranslateModifierState(controlState, altState);
        return !IsPressed(shiftState)
            ? commandModifier
            : commandModifier == KeyboardModifier.None ? KeyboardModifier.Shift : KeyboardModifier.Other;
    }
}
