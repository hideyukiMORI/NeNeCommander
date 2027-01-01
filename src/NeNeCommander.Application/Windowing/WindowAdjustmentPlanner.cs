using System;
using System.Linq;

namespace NeNeCommander.Application.Windowing;

/// <summary>
/// Turns one freshly read placement and one action into a plan. It is pure, deterministic, and has
/// no operating-system dependency: all arithmetic is whole physical pixels, and the only boundary
/// rule is the caption rule, which keeps a pointer-reachable run of the window's caption on the
/// desktop across display seams.
/// </summary>
public static class WindowAdjustmentPlanner
{
    /// <summary>
    /// The one adjustment step in device-independent pixels. It lives here because the distance a
    /// key moves or resizes the window is behavior, not a visual token.
    /// </summary>
    private const double WindowAdjustmentStep = 32d;

    /// <summary>Plans one adjustment of the window described by a placement read a moment ago.</summary>
    /// <param name="placement">Placement the host read immediately before this decision.</param>
    /// <param name="action">Closed action the mode requested.</param>
    /// <param name="transfer">Closed transfer-only facts; ordinary adjustments use NotRequested.</param>
    /// <returns>The plan the host applies exactly once, or a refusal it only renders.</returns>
    public static WindowAdjustmentPlan Plan(
        WindowPlacement placement,
        WindowAdjustmentAction action,
        WindowTransferInput transfer)
    {
        ArgumentNullException.ThrowIfNull(placement);
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(transfer);
        WindowAdjustmentRefusal? blocked = BlockingRefusal(placement.PresenterState, action);
        return blocked is null
            ? PlanAdmittedAction(placement, action, transfer)
            : new WindowRefusedPlan(blocked);
    }

    /// <summary>
    /// Returns the refusal the presenter state imposes on one action, or absence when the state
    /// admits it. <c>m</c> and <c>r</c> are idempotent commands, so each is refused exactly in the
    /// state it would not change; only an explicit layout may restore a maximized window before placing it.
    /// </summary>
    private static WindowAdjustmentRefusal? BlockingRefusal(
        WindowPresenterState state,
        WindowAdjustmentAction action)
    {
        return state == WindowPresenterState.Unavailable
            ? WindowAdjustmentRefusal.PlacementUnavailable
            : state == WindowPresenterState.NotOverlapped
                ? WindowAdjustmentRefusal.PresenterIsNotOverlapped
                : ActionRefusal(state, action);
    }

    private static WindowAdjustmentRefusal? ActionRefusal(
        WindowPresenterState state,
        WindowAdjustmentAction action)
    {
        return action.Zone is not null && state == WindowPresenterState.Maximized
            ? null
            : action == WindowAdjustmentAction.Maximize
            ? MaximizeRefusal(state)
            : action == WindowAdjustmentAction.Restore
                ? RestoreRefusal(state)
                : BlockingGeometryRefusal(state);
    }

    private static WindowAdjustmentRefusal? MaximizeRefusal(WindowPresenterState state)
    {
        return state == WindowPresenterState.Maximized
            ? WindowAdjustmentRefusal.WindowIsMaximized
            : null;
    }

    private static WindowAdjustmentRefusal? RestoreRefusal(WindowPresenterState state)
    {
        return state == WindowPresenterState.Restored
            ? WindowAdjustmentRefusal.WindowIsRestored
            : null;
    }

    private static WindowAdjustmentRefusal? BlockingGeometryRefusal(WindowPresenterState state)
    {
        return state == WindowPresenterState.Maximized
            ? WindowAdjustmentRefusal.WindowIsMaximized
            : state == WindowPresenterState.Minimized
                ? WindowAdjustmentRefusal.WindowIsMinimized
                : null;
    }

    private static WindowAdjustmentPlan PlanAdmittedAction(
        WindowPlacement placement,
        WindowAdjustmentAction action,
        WindowTransferInput transfer)
    {
        return action.ChangesDisplay
            ? WindowTransferPlanner.Plan(placement, action, transfer)
            : action == WindowAdjustmentAction.Maximize
            ? WindowAdjustmentPlan.Maximize
            : action == WindowAdjustmentAction.Restore
                ? WindowAdjustmentPlan.Restore
                : PlanGeometry(placement, action);
    }

    private static WindowAdjustmentPlan PlanGeometry(
        WindowPlacement placement,
        WindowAdjustmentAction action)
    {
        if (action == WindowAdjustmentAction.Center)
        {
            return PlanCenter(placement);
        }
        int step = StepOf(placement.SizeConstraint);
        return ChangesWidth(action) || action == WindowAdjustmentAction.Shorten || action == WindowAdjustmentAction.Heighten
            ? PlanAxis(placement, action, step)
            : PlanRemainingGeometry(placement, action, step);
    }

    private static WindowAdjustmentPlan PlanRemainingGeometry(WindowPlacement placement, WindowAdjustmentAction action, int step)
    {
        return action.Zone is WindowLayoutZone zone
            ? zone.Plan(placement, step)
            : action == WindowAdjustmentAction.Enlarge
                ? PlanEnlarge(placement, step)
            : action == WindowAdjustmentAction.Shrink
                ? PlanShrink(placement, step)
                : PlanMove(placement, action, step);
    }

    private static WindowAdjustmentPlan PlanCenter(WindowPlacement placement)
    {
        WindowBounds area = placement.WorkAreas.Current;
        WindowBounds bounds = placement.Bounds;
        int horizontal = area.Width - bounds.Width;
        int vertical = area.Height - bounds.Height;
        return horizontal < 0 || vertical < 0 ||
            (long)area.Left + area.Width > int.MaxValue || (long)area.Top + area.Height > int.MaxValue
            ? new WindowRefusedPlan(WindowAdjustmentRefusal.CenterDoesNotFit)
            : new WindowMovePlan(WindowBounds.Create(
                area.Left + (horizontal / 2),
                area.Top + (vertical / 2),
                bounds.Width,
                bounds.Height));
    }

    /// <summary>
    /// Converts the device-independent step into whole physical pixels for the scale the placement
    /// reports, rounding half away from zero. Crossing onto a display with another scale therefore
    /// changes the step on the next keystroke, which is the documented consequence of reading fresh.
    /// </summary>
    private static int StepOf(WindowSizeConstraint constraint)
    {
        return (int)Math.Round(
            WindowAdjustmentStep * constraint.RasterizationScale,
            MidpointRounding.AwayFromZero);
    }

    private static WindowAdjustmentPlan PlanMove(
        WindowPlacement placement,
        WindowAdjustmentAction action,
        int step)
    {
        WindowBounds bounds = placement.Bounds;
        WindowBounds target = WindowBounds.Create(
            bounds.Left + HorizontalStep(action, step),
            bounds.Top + VerticalStep(action, step),
            bounds.Width,
            bounds.Height);
        return CaptionStaysReachable(target, placement.WorkAreas, step)
            ? new WindowMovePlan(target)
            : new WindowRefusedPlan(WindowAdjustmentRefusal.CaptionWouldLeaveDesktop);
    }

    private static int HorizontalStep(WindowAdjustmentAction action, int step)
    {
        return action == WindowAdjustmentAction.MoveLeft
            ? -step
            : action == WindowAdjustmentAction.MoveRight ? step : 0;
    }

    private static int VerticalStep(WindowAdjustmentAction action, int step)
    {
        return action == WindowAdjustmentAction.MoveUp
            ? -step
            : action == WindowAdjustmentAction.MoveDown ? step : 0;
    }

    /// <summary>
    /// Applies the caption rule to a requested rectangle. The rule holds when some attached work
    /// area contains a run of the window's top edge row at least one step long, and the desktop
    /// stays continuous for at least one step of caption height, either inside that work area alone
    /// or across a horizontal seam into one work area whose top edge is that work area's bottom edge
    /// and which covers its own segment of the run at least one step long. Neighbours are judged one
    /// at a time and never combined.
    /// </summary>
    private static bool CaptionStaysReachable(
        WindowBounds target,
        WindowWorkAreas workAreas,
        int step)
    {
        int requiredWidth = Math.Min(step, target.Width);
        int requiredBottom = target.Top + Math.Min(step, target.Height);
        foreach (WindowBounds area in workAreas.Attached)
        {
            int runLeft = Math.Max(area.Left, target.Left);
            int runRight = Math.Min(area.Right, target.Right);
            if (area.Top <= target.Top && target.Top < area.Bottom &&
                runRight - runLeft >= requiredWidth &&
                (area.Bottom >= requiredBottom ||
                    workAreas.Attached.Any(neighbour =>
                        neighbour.Top == area.Bottom &&
                        Math.Min(neighbour.Right, runRight) - Math.Max(neighbour.Left, runLeft) >= requiredWidth &&
                        neighbour.Bottom >= requiredBottom)))
            {
                return true;
            }
        }
        return false;
    }

    private static bool ChangesWidth(WindowAdjustmentAction action)
    {
        return action == WindowAdjustmentAction.Narrow || action == WindowAdjustmentAction.Widen;
    }

    private static WindowAdjustmentPlan PlanAxis(WindowPlacement placement, WindowAdjustmentAction action, int step)
    {
        bool horizontal = ChangesWidth(action);
        bool grow = action == WindowAdjustmentAction.Widen || action == WindowAdjustmentAction.Heighten;
        WindowBounds bounds = placement.Bounds;
        WindowBounds area = placement.WorkAreas.Current;
        WindowSizeConstraint limit = placement.SizeConstraint;
        int length = horizontal ? bounds.Width : bounds.Height;
        int maximum = horizontal ? area.Width : area.Height;
        int minimum = EffectiveMinimum(horizontal ? limit.PreferredMinimumWidth : limit.PreferredMinimumHeight, step);
        if (grow && length >= maximum)
        {
            return new WindowRefusedPlan(WindowAdjustmentRefusal.AtMaximumSize);
        }
        if (!grow && length <= minimum)
        {
            return new WindowRefusedPlan(WindowAdjustmentRefusal.AtMinimumSize);
        }
        int target = grow ? (int)Math.Min(maximum, (long)length + step) : Math.Max(minimum, length - step);
        return new WindowResizePlan(ResizeAxis(bounds, action, target));
    }

    private static WindowBounds ResizeAxis(WindowBounds bounds, WindowAdjustmentAction action, int target)
    {
        return ChangesWidth(action)
            ? WindowBounds.Create(bounds.Left, bounds.Top, target, bounds.Height)
            : WindowBounds.Create(bounds.Left, bounds.Top, bounds.Width, target);
    }

    /// <summary>
    /// Enlarges by one step in both dimensions with the top-left corner fixed, so the caption never
    /// moves and no boundary check is needed.
    /// </summary>
    private static WindowAdjustmentPlan PlanEnlarge(WindowPlacement placement, int step)
    {
        WindowBounds bounds = placement.Bounds;
        WindowBounds workArea = placement.WorkAreas.Current;
        return bounds.Width >= workArea.Width && bounds.Height >= workArea.Height
            ? new WindowRefusedPlan(WindowAdjustmentRefusal.AtMaximumSize)
            : new WindowResizePlan(WindowBounds.Create(
                bounds.Left,
                bounds.Top,
                bounds.Width + step,
                bounds.Height + step));
    }

    /// <summary>
    /// Shrinks by one step in both dimensions with the top-left corner fixed, refusing before either
    /// dimension would fall below its effective minimum.
    /// </summary>
    private static WindowAdjustmentPlan PlanShrink(WindowPlacement placement, int step)
    {
        WindowBounds bounds = placement.Bounds;
        WindowSizeConstraint constraint = placement.SizeConstraint;
        int width = bounds.Width - step;
        int height = bounds.Height - step;
        return width < EffectiveMinimum(constraint.PreferredMinimumWidth, step) ||
            height < EffectiveMinimum(constraint.PreferredMinimumHeight, step)
                ? new WindowRefusedPlan(WindowAdjustmentRefusal.AtMinimumSize)
                : new WindowResizePlan(WindowBounds.Create(bounds.Left, bounds.Top, width, height));
    }

    /// <summary>
    /// Returns the floor of one dimension: the declared preferred minimum when the presenter
    /// declares one, otherwise one step, so that no dimension can reach zero.
    /// </summary>
    internal static int EffectiveMinimum(int preferredMinimum, int step)
    {
        return preferredMinimum > 0 ? preferredMinimum : step;
    }
}
