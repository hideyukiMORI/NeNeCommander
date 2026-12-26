namespace NeNeCommander.Application.Search;

internal abstract record SelectionCalculationState
{
    private SelectionCalculationState()
    {
    }

    internal static SelectionCalculationState Pending { get; } = new PendingCase();
    internal static SelectionCalculationState Complete { get; } = new CompleteCase();
    internal static SelectionCalculationState Cancelled { get; } = new CancelledCase();
    internal static SelectionCalculationState WorkLimitReached { get; } = new WorkLimitReachedCase();
    internal static SelectionCalculationState SourceCountLimit { get; } = new SourceCountLimitCase();
    internal static SelectionCalculationState LabelLengthLimit { get; } = new LabelLengthLimitCase();
    internal static SelectionCalculationState TotalTextLimit { get; } = new TotalTextLimitCase();
    internal static SelectionCalculationState QueryLengthLimit { get; } = new QueryLengthLimitCase();

    private sealed record PendingCase : SelectionCalculationState;
    private sealed record CompleteCase : SelectionCalculationState;
    private sealed record CancelledCase : SelectionCalculationState;
    private sealed record WorkLimitReachedCase : SelectionCalculationState;
    private sealed record SourceCountLimitCase : SelectionCalculationState;
    private sealed record LabelLengthLimitCase : SelectionCalculationState;
    private sealed record TotalTextLimitCase : SelectionCalculationState;
    private sealed record QueryLengthLimitCase : SelectionCalculationState;
}
