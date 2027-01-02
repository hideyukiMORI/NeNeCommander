using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Presentation.WinUI.Input;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves the complete adjustment declaration independently of runtime key mapping.</summary>
[TestClass]
public sealed class WindowAdjustmentBindingTests
{
    /// <summary>Proves the dedicated table declares the exact bindings in declaration order.</summary>
    [TestMethod]
    public void WindowAdjustmentBindingsWhenReadDeclareTheExactTable()
    {
        (KeyboardKey Key, KeyboardModifier Modifier, WindowAdjustmentKeyAction Action, WindowAdjustmentHintGroup? Group)[] expected =
        [
            (KeyboardKey.H, KeyboardModifier.None, WindowAdjustmentKeyAction.MoveLeft, WindowAdjustmentHintGroup.Move),
            (KeyboardKey.Left, KeyboardModifier.None, WindowAdjustmentKeyAction.MoveLeft, null),
            (KeyboardKey.J, KeyboardModifier.None, WindowAdjustmentKeyAction.MoveDown, WindowAdjustmentHintGroup.Move),
            (KeyboardKey.Down, KeyboardModifier.None, WindowAdjustmentKeyAction.MoveDown, null),
            (KeyboardKey.K, KeyboardModifier.None, WindowAdjustmentKeyAction.MoveUp, WindowAdjustmentHintGroup.Move),
            (KeyboardKey.Up, KeyboardModifier.None, WindowAdjustmentKeyAction.MoveUp, null),
            (KeyboardKey.L, KeyboardModifier.None, WindowAdjustmentKeyAction.MoveRight, WindowAdjustmentHintGroup.Move),
            (KeyboardKey.Right, KeyboardModifier.None, WindowAdjustmentKeyAction.MoveRight, null),
            (KeyboardKey.P, KeyboardModifier.None, WindowAdjustmentKeyAction.PreviousDisplay, WindowAdjustmentHintGroup.PreviousDisplay),
            (KeyboardKey.Left, KeyboardModifier.Control, WindowAdjustmentKeyAction.PreviousDisplay, WindowAdjustmentHintGroup.PreviousDisplay),
            (KeyboardKey.N, KeyboardModifier.None, WindowAdjustmentKeyAction.NextDisplay, WindowAdjustmentHintGroup.NextDisplay),
            (KeyboardKey.Right, KeyboardModifier.Control, WindowAdjustmentKeyAction.NextDisplay, WindowAdjustmentHintGroup.NextDisplay),
            (KeyboardKey.Plus, KeyboardModifier.None, WindowAdjustmentKeyAction.Enlarge, WindowAdjustmentHintGroup.Enlarge),
            (KeyboardKey.Minus, KeyboardModifier.None, WindowAdjustmentKeyAction.Shrink, WindowAdjustmentHintGroup.Shrink),
            (KeyboardKey.M, KeyboardModifier.None, WindowAdjustmentKeyAction.Maximize, WindowAdjustmentHintGroup.Maximize),
            (KeyboardKey.R, KeyboardModifier.None, WindowAdjustmentKeyAction.Restore, WindowAdjustmentHintGroup.Restore),
            (KeyboardKey.C, KeyboardModifier.None, WindowAdjustmentKeyAction.Center, WindowAdjustmentHintGroup.Center),
            (KeyboardKey.Escape, KeyboardModifier.None, WindowAdjustmentKeyAction.Leave, WindowAdjustmentHintGroup.Leave),
            (KeyboardKey.W, KeyboardModifier.Control, WindowAdjustmentKeyAction.Leave, null),
            (KeyboardKey.PageUp, KeyboardModifier.None, WindowAdjustmentKeyAction.PreviousHelpPage, WindowAdjustmentHintGroup.ScrollHelp),
            (KeyboardKey.PageDown, KeyboardModifier.None, WindowAdjustmentKeyAction.NextHelpPage, WindowAdjustmentHintGroup.ScrollHelp),
            .. AxisBindings(),
        ];
        IReadOnlyList<WindowAdjustmentKeyBinding> bindings = KeyboardIntentMapper.WindowAdjustmentBindings;

        Assert.HasCount(40, bindings);
        for (int index = 0; index < expected.Length; index++)
        {
            Assert.AreSame(expected[index].Key, bindings[index].Key);
            Assert.AreSame(expected[index].Modifier, bindings[index].Modifier);
            Assert.AreSame(expected[index].Action, bindings[index].Action);
            Assert.AreSame(expected[index].Group, bindings[index].HintGroup);
        }
        AssertLayoutBindings(bindings, expected.Length);
    }

    private static (KeyboardKey, KeyboardModifier, WindowAdjustmentKeyAction, WindowAdjustmentHintGroup?)[] AxisBindings()
    {
        return
        [
            (KeyboardKey.H, KeyboardModifier.Shift, WindowAdjustmentKeyAction.Narrow, WindowAdjustmentHintGroup.Width),
            (KeyboardKey.Left, KeyboardModifier.Shift, WindowAdjustmentKeyAction.Narrow, null),
            (KeyboardKey.L, KeyboardModifier.Shift, WindowAdjustmentKeyAction.Widen, WindowAdjustmentHintGroup.Width),
            (KeyboardKey.Right, KeyboardModifier.Shift, WindowAdjustmentKeyAction.Widen, null),
            (KeyboardKey.K, KeyboardModifier.Shift, WindowAdjustmentKeyAction.Shorten, WindowAdjustmentHintGroup.Height),
            (KeyboardKey.Up, KeyboardModifier.Shift, WindowAdjustmentKeyAction.Shorten, null),
            (KeyboardKey.J, KeyboardModifier.Shift, WindowAdjustmentKeyAction.Heighten, WindowAdjustmentHintGroup.Height),
            (KeyboardKey.Down, KeyboardModifier.Shift, WindowAdjustmentKeyAction.Heighten, null),
        ];
    }

    private static void AssertLayoutBindings(IReadOnlyList<WindowAdjustmentKeyBinding> bindings, int offset)
    {
        KeyboardKey[] layouts = [KeyboardKey.One, KeyboardKey.Two, KeyboardKey.Three, KeyboardKey.Four, KeyboardKey.Five, KeyboardKey.Six, KeyboardKey.Seven, KeyboardKey.Eight, KeyboardKey.Nine];
        for (int index = 0; index < layouts.Length; index++)
        {
            WindowAdjustmentKeyBinding binding = bindings[offset + index];
            Assert.AreSame(layouts[index], binding.Key);
            Assert.AreSame(KeyboardModifier.None, binding.Modifier);
            Assert.AreEqual(index, Assert.IsInstanceOfType<WindowAdjustmentKeyAction.ChooseLayout>(binding.Action).Index);
        }
        Assert.AreSame(KeyboardKey.Tab, bindings[^2].Key);
        Assert.AreSame(WindowAdjustmentKeyAction.NextLayout, bindings[^2].Action);
        Assert.AreSame(KeyboardKey.Enter, bindings[^1].Key);
        Assert.AreSame(WindowAdjustmentKeyAction.ApplyLayout, bindings[^1].Action);
        Assert.HasCount(29, bindings.Select(binding => binding.Action).Distinct());
        Assert.HasCount(18, WindowAdjustmentKeyboardTests.AllKeyActions());
        Assert.HasCount(0, KeyboardIntentMapper.BindingsFor(KeyboardContext.WindowAdjustment));
    }

}
