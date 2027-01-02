using System;
using System.Collections.Generic;
using System.Linq;
using NeNeCommander.Application.Input;
using NeNeCommander.Presentation.WinUI.Settings;

namespace NeNeCommander.Presentation.WinUI.Input;

/// <summary>Settings movement and activation with the launcher Tab cycle.</summary>
internal static class LauncherKeyboard
{
    internal static IReadOnlyList<KeyBinding> SettingsBindings { get; } = Array.AsReadOnly<KeyBinding>(
    [
        new(KeyboardContext.Settings, KeyboardKey.H, KeyboardModifier.None, UserIntent.MovePrevious),
        new(KeyboardContext.Settings, KeyboardKey.Left, KeyboardModifier.None, UserIntent.MovePrevious),
        new(KeyboardContext.Settings, KeyboardKey.L, KeyboardModifier.None, UserIntent.MoveNext),
        new(KeyboardContext.Settings, KeyboardKey.Right, KeyboardModifier.None, UserIntent.MoveNext),
        new(KeyboardContext.Settings, KeyboardKey.J, KeyboardModifier.None, UserIntent.MoveNext),
        new(KeyboardContext.Settings, KeyboardKey.Down, KeyboardModifier.None, UserIntent.MoveNext),
        new(KeyboardContext.Settings, KeyboardKey.K, KeyboardModifier.None, UserIntent.MovePrevious),
        new(KeyboardContext.Settings, KeyboardKey.Up, KeyboardModifier.None, UserIntent.MovePrevious),
        new(KeyboardContext.Settings, KeyboardKey.Space, KeyboardModifier.None, UserIntent.Confirm),
        new(KeyboardContext.Settings, KeyboardKey.Enter, KeyboardModifier.None, UserIntent.Confirm),
        new(KeyboardContext.Settings, KeyboardKey.Escape, KeyboardModifier.None, UserIntent.Escape),
    ]);

    internal static IReadOnlyList<KeyBinding> Bindings { get; } = Array.AsReadOnly<KeyBinding>(
    [
        .. SettingsBindings,
        new(KeyboardContext.Settings, KeyboardKey.Tab, KeyboardModifier.None, UserIntent.MoveNext),
        new(KeyboardContext.Settings, KeyboardKey.Tab, KeyboardModifier.Shift, UserIntent.MovePrevious),
    ]);

    internal static KeyboardMappingOutcome ForSettings(KeyboardInput input, KeyboardMappingOutcome declared)
    {
        return declared is MappedKeyboardIntent mapped &&
            mapped.Intent == UserIntent.Confirm &&
            input.RepeatState == KeyRepeatState.Repeated
                ? new KeyboardConsumed()
                : declared;
    }

    internal static KeyboardMappingOutcome Map(KeyboardIntentMapper mapper, KeyboardInput input)
    {
        KeyboardMappingOutcome outcome = mapper.Map(input);
        mapper.ObserveNativeInput(input);
        if (input.Context == KeyboardContext.Settings && input.RepeatState == KeyRepeatState.Repeated &&
            (input.Key == KeyboardKey.Escape || input.Key == KeyboardKey.Enter || input.Key == KeyboardKey.Space))
        {
            return new KeyboardConsumed();
        }
        if (outcome is not KeyboardPassThrough || (input.Context != KeyboardContext.Settings && input.Key != KeyboardKey.Tab))
        {
            return outcome;
        }
        KeyBinding? binding = Bindings.FirstOrDefault(item => item.Key == input.Key && item.Modifier == input.Modifier);
        return binding is null ? outcome : new MappedKeyboardIntent(binding.Intent);
    }

    internal static bool MovesRow(KeyboardKey key)
    {
        return key == KeyboardKey.J || key == KeyboardKey.K || key == KeyboardKey.Up || key == KeyboardKey.Down;
    }

    internal static int Destination(int current, int count, KeyboardKey key, UserIntent intent)
    {
        int next = SettingsFocusOrder.Move(current, count, intent);
        return key != KeyboardKey.Tab || next != current || count == 0
            ? next : intent == UserIntent.MovePrevious ? count - 1 : 0;
    }
}
