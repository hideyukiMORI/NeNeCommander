namespace NeNeCommander.Application.Search;

internal abstract record SelectionMatchPhase
{
    private SelectionMatchPhase()
    {
    }

    internal static SelectionMatchPhase Initial { get; } = new InitialCase();
    internal static SelectionMatchPhase Contiguous { get; } = new ContiguousCase();
    internal static SelectionMatchPhase Subsequence { get; } = new SubsequenceCase();
    internal static SelectionMatchPhase Fill { get; } = new FillCase();
    internal static SelectionMatchPhase Dynamic { get; } = new DynamicCase();
    internal static SelectionMatchPhase Done { get; } = new DoneCase();

    private sealed record InitialCase : SelectionMatchPhase;
    private sealed record ContiguousCase : SelectionMatchPhase;
    private sealed record SubsequenceCase : SelectionMatchPhase;
    private sealed record FillCase : SelectionMatchPhase;
    private sealed record DynamicCase : SelectionMatchPhase;
    private sealed record DoneCase : SelectionMatchPhase;
}
