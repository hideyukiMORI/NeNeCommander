using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Exercises the single divider state shared by pointer and file-list keyboard input.</summary>
[TestClass]
public sealed class PaneWidthTests
{
    /// <summary>Both directions clamp at the usable edge without changing the other side's minimum.</summary>
    [TestMethod]
    [DataRow(-100, 0.24)]
    [DataRow(240, 0.24)]
    [DataRow(333, 0.333)]
    [DataRow(760, 0.76)]
    [DataRow(1500, 0.76)]
    public void DragWhenPointerMovesWithinOrOutsideTheGridClampsPosition(int x, double expected)
    {
        PaneWidth width = new();
        Assert.AreEqual(0.5, width.LeftFraction(1000, 240));
        width.Drag(x, 1000, 240);
        Assert.AreEqual(expected, width.LeftFraction(1000, 240), 0.0001);
    }

    /// <summary>Transient layout widths, invalid positions and a narrow window preserve the requested ratio.</summary>
    [TestMethod]
    public void LeftFractionWhenTheGridShrinksAndGrowsRestoresThePreferredSplit()
    {
        PaneWidth width = new();
        width.Drag(700, 1000, 240);
        Assert.AreEqual(0.6, width.LeftFraction(600, 240), 0.0001);
        Assert.AreEqual(0.5, width.LeftFraction(480, 240));
        Assert.AreEqual(0.5, width.LeftFraction(0, 240));
        width.Drag(0, 400, 240);
        width.Drag(double.NaN, 1000, 240);
        Assert.IsFalse(width.Forward(UserIntent.OpenFocused, 1000, 240));
        Assert.AreEqual(0.7, width.LeftFraction(1500, 240), 0.0001);
    }

    /// <summary>Key changes start at the visible divider, including after resizing or dragging.</summary>
    [TestMethod]
    public void ForwardWhenMovingAndResettingUsesTheSameRatioAsDrag()
    {
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        PaneWidth width = new();
        width.Drag(700, 1000, 240);
        Assert.IsTrue(width.Forward(Map(mapper, KeyboardKey.Left), 600, 240));
        Assert.AreEqual(0.55, width.LeftFraction(600, 240), 0.0001);
        Assert.IsTrue(width.Forward(Map(mapper, KeyboardKey.Right), 600, 240));
        Assert.AreEqual(0.6, width.LeftFraction(600, 240), 0.0001);
        Assert.IsTrue(width.Forward(Map(mapper, KeyboardKey.Home), 600, 240));
        Assert.AreEqual(0.5, width.LeftFraction(1200, 240));
    }

    private static UserIntent Map(KeyboardIntentMapper mapper, KeyboardKey key)
    {
        KeyboardInput input = KeyboardMappingTestContext.Input(key, KeyboardModifier.Control);
        return Assert.IsInstanceOfType<MappedKeyboardIntent>(mapper.Map(input)).Intent;
    }
}
