namespace NeNeCommander.Application.Windowing;

/// <summary>
/// Represents the closed set of reasons the planner refuses one window adjustment. A refusal is a
/// decided outcome that the helper shows; it is never an exception.
/// </summary>
public abstract record WindowAdjustmentRefusal
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    /// <summary>Gets the refusal of a move that would leave no reachable run of caption on the desktop.</summary>
    public static WindowAdjustmentRefusal CaptionWouldLeaveDesktop { get; } = new CaptionLeavesDesktop();

    /// <summary>Gets the refusal of an enlarge on a window already as wide and as tall as its work area.</summary>
    public static WindowAdjustmentRefusal AtMaximumSize { get; } = new MaximumSizeReached();

    /// <summary>Gets the refusal of a shrink that would fall below an effective minimum dimension.</summary>
    public static WindowAdjustmentRefusal AtMinimumSize { get; } = new MinimumSizeReached();

    /// <summary>Gets the refusal of an action that a maximized window does not accept.</summary>
    public static WindowAdjustmentRefusal WindowIsMaximized { get; } = new AlreadyMaximized();

    /// <summary>Gets the refusal of an action that a minimized window does not accept.</summary>
    public static WindowAdjustmentRefusal WindowIsMinimized { get; } = new AlreadyMinimized();

    /// <summary>Gets the refusal of a restore on a window that is already at its normal placement.</summary>
    public static WindowAdjustmentRefusal WindowIsRestored { get; } = new AlreadyRestored();

    /// <summary>Gets the refusal of every action while the window has no overlapped presenter.</summary>
    public static WindowAdjustmentRefusal PresenterIsNotOverlapped { get; } = new PresenterNotOverlapped();

    /// <summary>Gets the refusal of every action while the placement could not be read.</summary>
    public static WindowAdjustmentRefusal PlacementUnavailable { get; } = new PlacementNotAvailable();

    /// <summary>Gets refusal when no other distinct work area is available.</summary>
    public static WindowAdjustmentRefusal NoOtherDisplay { get; } = new NoOtherDisplayCase();

    /// <summary>Gets refusal when complete transfer display facts are unavailable.</summary>
    public static WindowAdjustmentRefusal DisplayInformationUnavailable { get; } = new DisplayInformationUnavailableCase();

    /// <summary>Gets refusal when transfer would act on a hidden window.</summary>
    public static WindowAdjustmentRefusal WindowIsHidden { get; } = new WindowIsHiddenCase();

    /// <summary>Gets refusal when both transfer rectangles cannot respect minimum and coordinate limits.</summary>
    public static WindowAdjustmentRefusal TargetCannotFit { get; } = new TargetCannotFitCase();

    /// <summary>Gets refusal when the current work area cannot hold the unchanged window.</summary>
    public static WindowAdjustmentRefusal CenterDoesNotFit { get; } = new CenterDoesNotFitCase();

    private WindowAdjustmentRefusal()
    {
    }

    private sealed record CaptionLeavesDesktop : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record MaximumSizeReached : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record MinimumSizeReached : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record AlreadyMaximized : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record AlreadyMinimized : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record AlreadyRestored : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record PresenterNotOverlapped : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record PlacementNotAvailable : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record NoOtherDisplayCase : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record DisplayInformationUnavailableCase : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record WindowIsHiddenCase : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record TargetCannotFitCase : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record CenterDoesNotFitCase : WindowAdjustmentRefusal
    {
        private protected override void RestrictDerivation()
        {
        }
    }
}
