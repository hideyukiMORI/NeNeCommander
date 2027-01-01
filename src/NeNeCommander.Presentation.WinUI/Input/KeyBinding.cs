using System.Collections.Generic;
using NeNeCommander.Application.Input;

namespace NeNeCommander.Presentation.WinUI.Input;

/// <summary>
/// Represents one declared entry of the canonical key map: the context that owns the keystroke,
/// the layout-translated key, its explicit modifier state, and the single intent it emits. The
/// same declarations both drive <see cref="KeyboardIntentMapper.Map"/> and generate every
/// displayed shortcut hint, so no view can hold a private binding (KBD-005).
/// </summary>
public sealed record KeyBinding
{
    private static readonly Dictionary<KeyboardModifier, Dictionary<KeyboardKey, string>> ModifiedKeyLabels =
        new()
        {
            [KeyboardModifier.Control] = new Dictionary<KeyboardKey, string>
            {
                [KeyboardKey.A] = "KeyLabelCtrlA",
                [KeyboardKey.D] = "KeyLabelCtrlD",
                [KeyboardKey.Enter] = "KeyLabelCtrlEnter",
                [KeyboardKey.E] = "KeyLabelCtrlE",
                [KeyboardKey.B] = "KeyLabelCtrlB",
                [KeyboardKey.LowerG] = "KeyLabelCtrlG",
                [KeyboardKey.H] = "KeyLabelCtrlH",
                [KeyboardKey.Comma] = "KeyLabelCtrlComma",
                [KeyboardKey.L] = "KeyLabelCtrlL",
                [KeyboardKey.P] = "KeyLabelCtrlP",
                [KeyboardKey.R] = "KeyLabelCtrlR",
                [KeyboardKey.U] = "KeyLabelCtrlU",
                [KeyboardKey.W] = "KeyLabelCtrlW",
                [KeyboardKey.Left] = "KeyLabelCtrlLeft",
                [KeyboardKey.Right] = "KeyLabelCtrlRight",
                [KeyboardKey.Home] = "KeyLabelCtrlHome",
                [KeyboardKey.F3] = "KeyLabelCtrlF3",
                [KeyboardKey.F4] = "KeyLabelCtrlF4",
                [KeyboardKey.F5] = "KeyLabelCtrlF5",
                [KeyboardKey.F6] = "KeyLabelCtrlF6",
                [KeyboardKey.F7] = "KeyLabelCtrlF7",
                [KeyboardKey.One] = "KeyLabelCtrl1",
                [KeyboardKey.Two] = "KeyLabelCtrl2",
                [KeyboardKey.Three] = "KeyLabelCtrl3",
                [KeyboardKey.Four] = "KeyLabelCtrl4",
                [KeyboardKey.Five] = "KeyLabelCtrl5",
                [KeyboardKey.Six] = "KeyLabelCtrl6",
                [KeyboardKey.Seven] = "KeyLabelCtrl7",
                [KeyboardKey.Eight] = "KeyLabelCtrl8",
                [KeyboardKey.Nine] = "KeyLabelCtrl9",
            },
            [KeyboardModifier.Shift] = new Dictionary<KeyboardKey, string>
            {
                [KeyboardKey.F4] = "KeyLabelShiftF4",
                [KeyboardKey.F10] = "KeyLabelShiftF10",
                [KeyboardKey.Down] = "KeyLabelShiftDown",
                [KeyboardKey.Up] = "KeyLabelShiftUp",
                [KeyboardKey.PageDown] = "KeyLabelShiftPageDown",
                [KeyboardKey.PageUp] = "KeyLabelShiftPageUp",
                [KeyboardKey.Home] = "KeyLabelShiftHome",
                [KeyboardKey.End] = "KeyLabelShiftEnd",
            },
            [KeyboardModifier.Alt] = new Dictionary<KeyboardKey, string>
            {
                [KeyboardKey.Up] = "KeyLabelAltUp",
                [KeyboardKey.Left] = "KeyLabelAltLeft",
                [KeyboardKey.Right] = "KeyLabelAltRight",
            },
        };

    internal KeyBinding(
        KeyboardContext context,
        KeyboardKey key,
        KeyboardModifier modifier,
        UserIntent intent)
    {
        Context = context;
        Key = key;
        Modifier = modifier;
        Intent = intent;
    }

    /// <summary>Gets the focus context in which the binding is declared.</summary>
    public KeyboardContext Context { get; }

    /// <summary>Gets the layout-translated key the binding declares.</summary>
    public KeyboardKey Key { get; }

    /// <summary>Gets the explicit modifier state the binding declares.</summary>
    public KeyboardModifier Modifier { get; }

    /// <summary>Gets the localized key-cap resource for this key and its modifier chord.</summary>
    public string KeyLabelResourceKey => LabelFor(Key, Modifier);

    /// <summary>Gets the sole intent the binding emits.</summary>
    public UserIntent Intent { get; }

    internal static string LabelFor(KeyboardKey key, KeyboardModifier modifier)
    {
        return modifier == KeyboardModifier.None
            ? key.LabelResourceKey
            : ModifiedKeyLabels.TryGetValue(modifier, out Dictionary<KeyboardKey, string>? labels) &&
            labels.TryGetValue(key, out string? label)
            ? label
            : "KeyLabelUnmapped";
    }
}
