using System;
using NeNeCommander.Application.Input;

namespace NeNeCommander.Presentation.WinUI.Input;

internal static class LauncherKeyboard
{
    internal static bool Route(KeyboardIntentMapper mapper, KeyboardInput input, Action back)
    {
        KeyboardInput native = KeyboardInput.Create(input.Key, input.Modifier, input.RepeatState, KeyboardContext.TextEntry);
        KeyboardMappingOutcome outcome = mapper.Map(native);
        mapper.ObserveNativeInput(native);
        if (input.RepeatState == KeyRepeatState.Repeated &&
            (input.Key == KeyboardKey.Escape || input.Key == KeyboardKey.Enter || input.Key == KeyboardKey.Space))
        {
            return true;
        }
        if (outcome is MappedKeyboardIntent mapped && mapped.Intent == UserIntent.Escape)
        {
            back();
            return true;
        }
        return outcome is KeyboardConsumed;
    }
}
