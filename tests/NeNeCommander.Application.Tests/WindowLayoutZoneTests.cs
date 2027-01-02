using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Windowing;

namespace NeNeCommander.Application.Tests;

/// <summary>Exercises complete partitions through the canonical adjustment planner.</summary>
[TestClass]
public sealed class WindowLayoutZoneTests
{
    /// <summary>Every layout covers every odd-sized work area pixel once, including negative origins.</summary>
    [TestMethod]
    public void LayoutsPartitionAnOffsetWorkAreaExactly()
    {
        WindowBounds area = WindowBounds.Create(-1921, -1081, 1919, 1041);
        WindowPlacement desktop = Placement(area, WindowPresenterState.Restored);
        Assert.HasCount(9, WindowLayoutZone.Layouts);
        foreach (System.Collections.Generic.IReadOnlyList<WindowLayoutZone> layout in WindowLayoutZone.Layouts)
        {
            long total = 0;
            foreach (WindowLayoutZone zone in layout)
            {
                WindowBounds bounds = Resize(desktop, zone).Bounds;
                Assert.IsTrue(bounds.Left >= area.Left && bounds.Top >= area.Top);
                Assert.IsTrue(bounds.Left + bounds.Width <= -2 && bounds.Top + bounds.Height <= -40);
                total += (long)bounds.Width * bounds.Height;
                AssertNoOverlap(layout, zone, desktop, bounds);
            }
            Assert.AreEqual((long)area.Width * area.Height, total);
        }
    }

    /// <summary>Checks representative locations independently of the grid calculations.</summary>
    [TestMethod]
    public void LayoutWhenMaximizedRequestsRestoreAndUsesTheWorkArea()
    {
        WindowPlacement desktop = Placement(WindowBounds.Create(-1200, 30, 1200, 900), WindowPresenterState.Maximized);
        WindowResizePlan third = Resize(desktop, WindowLayoutZone.Layouts[1][1]);
        Assert.AreSame(WindowPresenterState.Maximized, third.InitialState);
        Assert.AreEqual(WindowBounds.Create(-400, 30, 400, 900), third.Bounds);
        Assert.AreEqual(WindowBounds.Create(-600, 480, 600, 450), Resize(desktop, WindowLayoutZone.Layouts[4][3]).Bounds);
        Assert.AreEqual(WindowBounds.Create(-900, 30, 600, 900), Resize(desktop, WindowLayoutZone.Layouts[5][1]).Bounds);
        Assert.AreEqual(WindowBounds.Create(-1200, 480, 1200, 450), Resize(desktop, WindowLayoutZone.Layouts[8][1]).Bounds);
    }

    /// <summary>Never restores or resizes on invalid, minimized or undersized geometry.</summary>
    [TestMethod]
    public void InvalidLayoutRequestsAreRefused()
    {
        WindowBounds area = WindowBounds.Create(0, 0, 799, 600);
        WindowAdjustmentAction action = WindowAdjustmentAction.Place(WindowLayoutZone.Layouts[0][0]);
        foreach (WindowPlacement state in new[]
        {
            WindowPlacement.Unavailable,
            Placement(area, WindowPresenterState.Minimized),
            Placement(area, WindowPresenterState.Maximized),
            Placement(WindowBounds.Create(int.MaxValue - 1, 0, 900, 600), WindowPresenterState.Restored),
        })
        {
            _ = Assert.IsInstanceOfType<WindowRefusedPlan>(
                WindowAdjustmentPlanner.Plan(state, action, WindowTransferInput.NotRequested));
        }
    }

    private static void AssertNoOverlap(System.Collections.Generic.IReadOnlyList<WindowLayoutZone> layout,
        WindowLayoutZone zone, WindowPlacement desktop, WindowBounds bounds)
    {
        foreach (WindowLayoutZone other in layout)
        {
            if (!ReferenceEquals(other, zone))
            {
                Assert.IsTrue(Disjoint(bounds, Resize(desktop, other).Bounds));
            }
        }
    }

    private static bool Disjoint(WindowBounds first, WindowBounds second)
    {
        return first.Left + first.Width <= second.Left || second.Left + second.Width <= first.Left ||
            first.Top + first.Height <= second.Top || second.Top + second.Height <= first.Top;
    }

    private static WindowPlacement Placement(WindowBounds area, WindowPresenterState state)
    {
        return WindowPlacement.Create(area, state, WindowSizeConstraint.Create(1.25, 400, 240), WindowWorkAreas.Create(area, [area]));
    }

    private static WindowResizePlan Resize(WindowPlacement desktop, WindowLayoutZone zone)
    {
        return Assert.IsInstanceOfType<WindowResizePlan>(WindowAdjustmentPlanner.Plan(
            desktop, WindowAdjustmentAction.Place(zone), WindowTransferInput.NotRequested));
    }
}
