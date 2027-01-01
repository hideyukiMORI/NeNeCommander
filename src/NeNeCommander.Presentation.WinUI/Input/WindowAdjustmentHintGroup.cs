namespace NeNeCommander.Presentation.WinUI.Input;

/// <summary>
/// Names one displayed hint of the window-adjustment helper. Several keys of the mode's table may
/// declare the same group, in which case the helper shows one hint whose caps are those keys in
/// declaration order (KBD-005).
/// </summary>
public abstract record WindowAdjustmentHintGroup
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    /// <summary>Gets the hint that names moving the window.</summary>
    public static WindowAdjustmentHintGroup Move { get; } = new MoveGroup();

    /// <summary>Gets the hint that names enlarging the window.</summary>
    public static WindowAdjustmentHintGroup Enlarge { get; } = new EnlargeGroup();

    /// <summary>Gets the hint that names shrinking the window.</summary>
    public static WindowAdjustmentHintGroup Shrink { get; } = new ShrinkGroup();

    /// <summary>Gets the hint that names maximizing the window.</summary>
    public static WindowAdjustmentHintGroup Maximize { get; } = new MaximizeGroup();

    /// <summary>Gets the hint that names restoring the window.</summary>
    public static WindowAdjustmentHintGroup Restore { get; } = new RestoreGroup();

    /// <summary>Gets the hint that names leaving the mode.</summary>
    public static WindowAdjustmentHintGroup Leave { get; } = new LeaveGroup();

    /// <summary>Gets the previous display action.</summary>
    public static WindowAdjustmentHintGroup PreviousDisplay { get; } = new PreviousDisplayCase();

    /// <summary>Gets the next display action.</summary>
    public static WindowAdjustmentHintGroup NextDisplay { get; } = new NextDisplayCase();

    /// <summary>Gets the hint that names paging through the mode's explanation.</summary>
    public static WindowAdjustmentHintGroup ScrollHelp { get; } = new ScrollHelpCase();

    /// <summary>Gets the group for centering the window.</summary>
    public static WindowAdjustmentHintGroup Center { get; } = new CenterCase();

    /// <summary>Gets the width adjustment hint.</summary>
    public static WindowAdjustmentHintGroup Width { get; } = new WidthCase();

    /// <summary>Gets the height adjustment hint.</summary>
    public static WindowAdjustmentHintGroup Height { get; } = new HeightCase();

    private WindowAdjustmentHintGroup()
    {
    }

    /// <summary>Gets the localization resource key that names what the group's keys do.</summary>
    public abstract string LabelResourceKey { get; }

    private sealed record WidthCase : WindowAdjustmentHintGroup
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "WindowAdjustmentHintWidth";
    }

    private sealed record HeightCase : WindowAdjustmentHintGroup
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "WindowAdjustmentHintHeight";
    }

    private sealed record MoveGroup : WindowAdjustmentHintGroup
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "WindowAdjustmentHintMove";
    }

    private sealed record EnlargeGroup : WindowAdjustmentHintGroup
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "WindowAdjustmentHintEnlarge";
    }

    private sealed record ShrinkGroup : WindowAdjustmentHintGroup
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "WindowAdjustmentHintShrink";
    }

    private sealed record MaximizeGroup : WindowAdjustmentHintGroup
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "WindowAdjustmentHintMaximize";
    }

    private sealed record RestoreGroup : WindowAdjustmentHintGroup
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "WindowAdjustmentHintRestore";
    }

    private sealed record LeaveGroup : WindowAdjustmentHintGroup
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "WindowAdjustmentHintLeave";
    }
    private sealed record PreviousDisplayCase : WindowAdjustmentHintGroup
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "WindowAdjustmentHintPreviousDisplay";
    }

    private sealed record NextDisplayCase : WindowAdjustmentHintGroup
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "WindowAdjustmentHintNextDisplay";
    }

    private sealed record ScrollHelpCase : WindowAdjustmentHintGroup
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "WindowAdjustmentHintScrollHelp";
    }

    private sealed record CenterCase : WindowAdjustmentHintGroup
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "WindowAdjustmentHintCenter";
    }
}
