using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Windowing;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Windowing;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Checks selection without any window manipulation.</summary>
[TestClass]
public sealed class WindowLayoutSelectionTests
{
    /// <summary>Checks entry, spatial moves, cycling and the return to ordinary adjustment.</summary>
    [TestMethod]
    public void SelectionOwnsMovementOnlyWhileAPatternIsActive()
    {
        WindowLayoutSelection selection = new();
        Assert.IsFalse(selection.Navigate(WindowAdjustmentKeyAction.MoveLeft));
        Assert.IsTrue(selection.Navigate(new WindowAdjustmentKeyAction.ChooseLayout(4)));
        Assert.IsTrue(selection.Navigate(WindowAdjustmentKeyAction.MoveDown));
        Assert.AreSame(WindowLayoutZone.Layouts[4][2], selection.Current);
        Assert.IsTrue(selection.Navigate(WindowAdjustmentKeyAction.MoveRight));
        Assert.AreSame(WindowLayoutZone.Layouts[4][3], selection.Current);
        Assert.IsTrue(selection.Navigate(WindowAdjustmentKeyAction.MoveUp));
        Assert.AreSame(WindowLayoutZone.Layouts[4][1], selection.Current);
        Assert.IsFalse(selection.Navigate(WindowAdjustmentKeyAction.ApplyLayout));
        Assert.IsTrue(selection.Navigate(new WindowAdjustmentKeyAction.ChooseLayout(8)));
        Assert.IsTrue(selection.Navigate(WindowAdjustmentKeyAction.NextLayout));
        Assert.AreSame(WindowLayoutZone.Layouts[0][0], selection.Current);
        selection.Clear();
        Assert.IsNull(selection.Current);
        Assert.IsFalse(selection.Navigate(WindowAdjustmentKeyAction.MoveDown));
    }
}
