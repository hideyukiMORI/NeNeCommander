using System;
using System.Collections.Generic;

namespace NeNeCommander.Application.Windowing;

/// <summary>One region of a built-in window arrangement. All edges use the same twelfth grid.</summary>
public sealed record WindowLayoutZone
{
    /// <summary>Common grid for halves, thirds and quarters.</summary>
    public const int Divisions = 12;

    /// <summary>Arrangements in display order, with each region in reading order.</summary>
    public static IReadOnlyList<IReadOnlyList<WindowLayoutZone>> Layouts { get; } =
        Array.AsReadOnly<IReadOnlyList<WindowLayoutZone>>(
        [
            Layout(new(0, 0, 6, 12), new(6, 0, 12, 12)),
            Layout(new(0, 0, 8, 12), new(8, 0, 12, 12)),
            Layout(new(0, 0, 4, 12), new(4, 0, 8, 12), new(8, 0, 12, 12)),
            Layout(new(0, 0, 6, 12), new(6, 0, 12, 6), new(6, 6, 12, 12)),
            Layout(new(0, 0, 6, 6), new(6, 0, 12, 6), new(0, 6, 6, 12), new(6, 6, 12, 12)),
            Layout(new(0, 0, 3, 12), new(3, 0, 9, 12), new(9, 0, 12, 12)),
            Layout(new(0, 0, 4, 12), new(4, 0, 12, 12)),
            Layout(new(0, 0, 6, 6), new(6, 0, 12, 12), new(0, 6, 6, 12)),
            Layout(new(0, 0, 12, 6), new(0, 6, 12, 12)),
        ]);

    private static System.Collections.ObjectModel.ReadOnlyCollection<WindowLayoutZone> Layout(params WindowLayoutZone[] zones)
    {
        return Array.AsReadOnly(zones);
    }

    private WindowLayoutZone(int left, int top, int right, int bottom)
    {
        Left = left;
        Top = top;
        Right = right;
        Bottom = bottom;
    }

    /// <summary>Gets the inclusive horizontal start.</summary>
    public int Left { get; }

    /// <summary>Gets the inclusive vertical start.</summary>
    public int Top { get; }

    /// <summary>Gets the exclusive horizontal end.</summary>
    public int Right { get; }

    /// <summary>Gets the exclusive vertical end.</summary>
    public int Bottom { get; }

    internal WindowAdjustmentPlan Plan(WindowPlacement placement, int step)
    {
        WindowBounds area = placement.WorkAreas.Current;
        if ((long)area.Left + area.Width > int.MaxValue || (long)area.Top + area.Height > int.MaxValue)
        {
            return new WindowRefusedPlan(WindowAdjustmentRefusal.PlacementUnavailable);
        }
        int x = Edge(area.Width, Left);
        int y = Edge(area.Height, Top);
        int width = Edge(area.Width, Right) - x;
        int height = Edge(area.Height, Bottom) - y;
        WindowSizeConstraint limit = placement.SizeConstraint;
        return width < WindowAdjustmentPlanner.EffectiveMinimum(limit.PreferredMinimumWidth, step) ||
            height < WindowAdjustmentPlanner.EffectiveMinimum(limit.PreferredMinimumHeight, step)
            ? new WindowRefusedPlan(WindowAdjustmentRefusal.AtMinimumSize)
            : new WindowResizePlan(WindowBounds.Create(area.Left + x, area.Top + y, width, height), placement.PresenterState);
    }

    private static int Edge(int length, int position)
    {
        return (int)((long)length * position / Divisions);
    }
}
