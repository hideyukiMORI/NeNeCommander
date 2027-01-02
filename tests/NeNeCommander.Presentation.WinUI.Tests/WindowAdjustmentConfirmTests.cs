using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Presentation.WinUI.Input;
using Windows.System;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Verifies the physical input boundary of the adjustment helper.</summary>
[TestClass]
public sealed class WindowAdjustmentConfirmTests
{
    /// <summary>Confirms once and prevents a held key from opening a file on focus return.</summary>
    [TestMethod]
    public void MapWhenEnterIsHeldAcrossConfirmationWaitsForNextPress()
    {
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        KeyboardInput press = KeyboardInput.Create(KeyboardKey.Enter, KeyboardModifier.None, KeyRepeatState.Initial, KeyboardContext.WindowAdjustment);
        Assert.AreSame(WindowAdjustmentKeyAction.ApplyLayout, Assert.IsInstanceOfType<MappedWindowAdjustmentAction>(mapper.Map(press)).Action);
        _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(KeyboardInput.Create(
            KeyboardKey.Enter, KeyboardModifier.None, KeyRepeatState.Repeated, KeyboardContext.FileList)));
        _ = Assert.IsInstanceOfType<MappedKeyboardIntent>(mapper.Map(KeyboardInput.Create(
            KeyboardKey.Enter, KeyboardModifier.None, KeyRepeatState.Initial, KeyboardContext.FileList)));
    }

    /// <summary>Shifted letters and arrows must resize the same dimension in the same direction.</summary>
    [TestMethod]
    public void MapWhenShiftIsHeldPairsVimKeysWithArrows()
    {
        (char Letter, VirtualKey Arrow, WindowAdjustmentKeyAction Expected)[] cases =
        [
            ('H', VirtualKey.Left, WindowAdjustmentKeyAction.Narrow),
            ('L', VirtualKey.Right, WindowAdjustmentKeyAction.Widen),
            ('K', VirtualKey.Up, WindowAdjustmentKeyAction.Shorten),
            ('J', VirtualKey.Down, WindowAdjustmentKeyAction.Heighten),
        ];
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        foreach ((char letter, VirtualKey arrow, WindowAdjustmentKeyAction expected) in cases)
        {
            KeyboardInput character = KeyboardInputTranslator.TranslateCharacterData(
                letter, KeyRepeatState.Initial, KeyboardContext.WindowAdjustment, KeyboardModifier.Shift);
            KeyboardInput direction = KeyboardInputTranslator.TranslateKeyData(
                (int)arrow, KeyRepeatState.Initial, KeyboardContext.WindowAdjustment, KeyboardModifier.Shift);
            Assert.AreSame(expected, Assert.IsInstanceOfType<MappedWindowAdjustmentAction>(mapper.Map(character)).Action);
            Assert.AreSame(expected, Assert.IsInstanceOfType<MappedWindowAdjustmentAction>(mapper.Map(direction)).Action);
        }
    }
}
