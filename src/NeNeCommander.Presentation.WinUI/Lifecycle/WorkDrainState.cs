using System;

namespace NeNeCommander.Presentation.WinUI.Lifecycle;

/// <summary>Reports observed task defects after owned cleanup, without repeating their notification.</summary>
public abstract record WorkDrainState
{
    /// <summary>Restricts the concrete states to the declared cases.</summary>
    private protected abstract void RestrictDerivation();

    /// <summary>Gets a drain with no observed worker defect; it does not assert business success.</summary>
    public static WorkDrainState NoObservedTaskDefect { get; } = new WithoutTaskDefect();

    /// <summary>Gets a drain retaining an observed worker defect, without promising notification delivery.</summary>
    public static WorkDrainState TaskDefectObserved { get; } = new WithTaskDefect();

    /// <summary>Combines two completed drains without republishing their observed task defects.</summary>
    /// <param name="first">The first completed drain.</param>
    /// <param name="second">The second completed drain.</param>
    /// <returns>A task-defect state if either drain observed a task defect.</returns>
    public static WorkDrainState Combine(WorkDrainState first, WorkDrainState second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return first == NoObservedTaskDefect && second == NoObservedTaskDefect
            ? NoObservedTaskDefect : TaskDefectObserved;
    }

    private WorkDrainState()
    {
    }

    private sealed record WithoutTaskDefect : WorkDrainState
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record WithTaskDefect : WorkDrainState
    {
        private protected override void RestrictDerivation()
        {
        }
    }
}
