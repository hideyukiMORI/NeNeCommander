namespace NeNeCommander.Application.Windowing;

/// <summary>
/// Represents the closed set of window adjustments the mode can request. Leaving the mode is not an
/// action here, because it never reaches the planner and can never be refused.
/// </summary>
public abstract record WindowAdjustmentAction
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    /// <summary>Gets the action that moves the window left by one step.</summary>
    public static WindowAdjustmentAction MoveLeft { get; } = new MoveLeftAction();

    /// <summary>Gets the action that moves the window down by one step.</summary>
    public static WindowAdjustmentAction MoveDown { get; } = new MoveDownAction();

    /// <summary>Gets the action that moves the window up by one step.</summary>
    public static WindowAdjustmentAction MoveUp { get; } = new MoveUpAction();

    /// <summary>Gets the action that moves the window right by one step.</summary>
    public static WindowAdjustmentAction MoveRight { get; } = new MoveRightAction();

    /// <summary>Gets the action that enlarges the window by one step, anchored at its top-left corner.</summary>
    public static WindowAdjustmentAction Enlarge { get; } = new EnlargeAction();

    /// <summary>Gets the action that shrinks the window by one step, anchored at its top-left corner.</summary>
    public static WindowAdjustmentAction Shrink { get; } = new ShrinkAction();

    /// <summary>Gets the action that maximizes the window.</summary>
    public static WindowAdjustmentAction Maximize { get; } = new MaximizeAction();

    /// <summary>Gets the action that restores the window to its normal placement.</summary>
    public static WindowAdjustmentAction Restore { get; } = new RestoreAction();

    /// <summary>Gets one transfer to the previous geometric display slot.</summary>
    public static WindowAdjustmentAction PreviousDisplay { get; } = new PreviousDisplayCase();

    /// <summary>Gets one transfer to the next geometric display slot.</summary>
    public static WindowAdjustmentAction NextDisplay { get; } = new NextDisplayCase();

    /// <summary>Gets whether this action requires fresh transfer-only display facts.</summary>
    public bool ChangesDisplay => this == PreviousDisplay || this == NextDisplay;

    /// <summary>Gets the action that centers the window in its work area without resizing it.</summary>
    public static WindowAdjustmentAction Center { get; } = new CenterCase();

    /// <summary>Gets the requested region for an explicit layout selection.</summary>
    public WindowLayoutZone? Zone => (this as LayoutCase)?.Region;

    /// <summary>Requests placement in one of the built-in regions.</summary>
    public static WindowAdjustmentAction Place(WindowLayoutZone zone)
    {
        System.ArgumentNullException.ThrowIfNull(zone);
        return new LayoutCase(zone);
    }

    private sealed record LayoutCase : WindowAdjustmentAction
    {
        internal LayoutCase(WindowLayoutZone region)
        {
            Region = region;
        }

        internal WindowLayoutZone Region { get; }

        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Gets the reduce width action.</summary>
    public static WindowAdjustmentAction Narrow { get; } = new NarrowCase();

    /// <summary>Gets the increase width action.</summary>
    public static WindowAdjustmentAction Widen { get; } = new WidenCase();

    /// <summary>Gets the reduce height action.</summary>
    public static WindowAdjustmentAction Shorten { get; } = new ShortenCase();

    /// <summary>Gets the increase height action.</summary>
    public static WindowAdjustmentAction Heighten { get; } = new HeightenCase();

    private WindowAdjustmentAction()
    {
    }

    private sealed record NarrowCase : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record WidenCase : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record ShortenCase : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record HeightenCase : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record MoveLeftAction : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record MoveDownAction : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record MoveUpAction : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record MoveRightAction : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record EnlargeAction : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record ShrinkAction : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record MaximizeAction : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record RestoreAction : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record PreviousDisplayCase : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record NextDisplayCase : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record CenterCase : WindowAdjustmentAction
    {
        private protected override void RestrictDerivation()
        {
        }
    }
}
