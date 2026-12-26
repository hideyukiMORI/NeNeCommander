using System;
using NeNeCommander.Presentation.WinUI.Input;

namespace NeNeCommander.App.Views;

// Existing host facts and forwarding; native input has no independent command owner.
internal sealed class CommanderKeyboardCallbacks
{
    internal CommanderKeyboardCallbacks(Func<KeyboardContext> context, Func<bool> composing,
        Func<KeyboardMappingOutcome, bool> forward, Func<bool> stopped)
    {
        Context = context;
        Composing = composing;
        Forward = forward;
        Stopped = stopped;
    }

    internal Func<KeyboardContext> Context { get; }
    internal Func<bool> Composing { get; }
    internal Func<KeyboardMappingOutcome, bool> Forward { get; }
    internal Func<bool> Stopped { get; }
}
