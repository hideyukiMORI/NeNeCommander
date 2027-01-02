using System;

namespace NeNeCommander.Application.Windowing;

/// <summary>Asks the host to size the window to exactly these physical-pixel bounds.</summary>
public sealed record WindowResizePlan : WindowAdjustmentPlan
{
    private protected override void RestrictDerivation()
    {
    }

    /// <summary>Gets the state from which placement was planned.</summary>
    public WindowPresenterState InitialState { get; }

    internal WindowResizePlan(WindowBounds bounds)
        : this(bounds, WindowPresenterState.Restored)
    {
    }

    internal WindowResizePlan(WindowBounds bounds, WindowPresenterState initialState)
    {
        InitialState = initialState;
        ArgumentNullException.ThrowIfNull(bounds);
        Bounds = bounds;
    }

    /// <summary>Gets the requested window rectangle in physical pixels.</summary>
    public WindowBounds Bounds { get; }
}
