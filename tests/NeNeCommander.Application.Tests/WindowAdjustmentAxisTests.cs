using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Windowing;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves width and height adjustments are independent.</summary>
[TestClass]
public sealed class WindowAdjustmentAxisTests
{
    /// <summary>Only the selected dimension changes, including the last partial step.</summary>
    [TestMethod]
    public void PlanWhenResizingOneAxisPreservesAnchorAndOtherDimension()
    {
        WindowPlacement initial = WindowAdjustmentPlannerTests.Constrained(800, 600, 300, 200);
        WindowAdjustmentPlannerTests.AssertResizedTo(initial, WindowAdjustmentAction.Narrow, 768, 600);
        WindowAdjustmentPlannerTests.AssertResizedTo(initial, WindowAdjustmentAction.Widen, 832, 600);
        WindowAdjustmentPlannerTests.AssertResizedTo(initial, WindowAdjustmentAction.Shorten, 800, 568);
        WindowAdjustmentPlannerTests.AssertResizedTo(initial, WindowAdjustmentAction.Heighten, 800, 632);
        WindowPlacement small = WindowAdjustmentPlannerTests.Constrained(305, 207, 300, 200);
        WindowAdjustmentPlannerTests.AssertResizedTo(small, WindowAdjustmentAction.Narrow, 300, 207);
        WindowAdjustmentPlannerTests.AssertResizedTo(small, WindowAdjustmentAction.Shorten, 305, 200);
        WindowAdjustmentPlannerTests.AssertResizedTo(WindowAdjustmentPlannerTests.Constrained(1919, 600, 0, 0), WindowAdjustmentAction.Widen, 1920, 600);
        WindowAdjustmentPlannerTests.AssertResizedTo(WindowAdjustmentPlannerTests.Constrained(800, 1039, 0, 0), WindowAdjustmentAction.Heighten, 800, 1040);
    }

    /// <summary>Each axis checks its own limits.</summary>
    [TestMethod]
    public void PlanWhenOneAxisIsAtItsLimitRefusesOnlyThatDirection()
    {
        WindowPlacement wide = WindowAdjustmentPlannerTests.Constrained(1920, 200, 300, 200);
        WindowAdjustmentPlannerTests.AssertRefused(wide, WindowAdjustmentAction.Widen, WindowAdjustmentRefusal.AtMaximumSize);
        WindowAdjustmentPlannerTests.AssertRefused(wide, WindowAdjustmentAction.Shorten, WindowAdjustmentRefusal.AtMinimumSize);
        WindowAdjustmentPlannerTests.AssertResizedTo(wide, WindowAdjustmentAction.Heighten, 1920, 232);
        WindowPlacement tall = WindowAdjustmentPlannerTests.Constrained(300, 1040, 300, 200);
        WindowAdjustmentPlannerTests.AssertRefused(tall, WindowAdjustmentAction.Narrow, WindowAdjustmentRefusal.AtMinimumSize);
        WindowAdjustmentPlannerTests.AssertRefused(tall, WindowAdjustmentAction.Heighten, WindowAdjustmentRefusal.AtMaximumSize);
        WindowAdjustmentPlannerTests.AssertResizedTo(tall, WindowAdjustmentAction.Widen, 332, 1040);
    }
}
