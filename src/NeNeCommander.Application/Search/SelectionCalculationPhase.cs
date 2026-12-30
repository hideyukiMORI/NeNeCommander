namespace NeNeCommander.Application.Search;

internal abstract record SelectionCalculationPhase
{
    private SelectionCalculationPhase()
    {
    }

    internal static SelectionCalculationPhase Start { get; } = new StartCase();
    internal static SelectionCalculationPhase Admission { get; } = new AdmissionCase();
    internal static SelectionCalculationPhase AllocatePrepared { get; } = new AllocatePreparedCase();
    internal static SelectionCalculationPhase AllocateResults { get; } = new AllocateResultsCase();
    internal static SelectionCalculationPhase AllocateScratch { get; } = new AllocateScratchCase();
    internal static SelectionCalculationPhase PrepareLabelStart { get; } = new PrepareLabelStartCase();
    internal static SelectionCalculationPhase PrepareLabelUnit { get; } = new PrepareLabelUnitCase();
    internal static SelectionCalculationPhase ReusePreparation { get; } = new ReusePreparationCase();
    internal static SelectionCalculationPhase PrepareQueryStart { get; } = new PrepareQueryStartCase();
    internal static SelectionCalculationPhase PrepareQueryUnit { get; } = new PrepareQueryUnitCase();
    internal static SelectionCalculationPhase BuildQueryStart { get; } = new BuildQueryStartCase();
    internal static SelectionCalculationPhase BuildQuery { get; } = new BuildQueryCase();
    internal static SelectionCalculationPhase RankStart { get; } = new RankStartCase();
    internal static SelectionCalculationPhase RankCandidate { get; } = new RankCandidateCase();
    internal static SelectionCalculationPhase SortStart { get; } = new SortStartCase();
    internal static SelectionCalculationPhase SortRun { get; } = new SortRunCase();
    internal static SelectionCalculationPhase SortMerge { get; } = new SortMergeCase();
    internal static SelectionCalculationPhase Publish { get; } = new PublishCase();

    private sealed record StartCase : SelectionCalculationPhase;
    private sealed record AdmissionCase : SelectionCalculationPhase;
    private sealed record AllocatePreparedCase : SelectionCalculationPhase;
    private sealed record AllocateResultsCase : SelectionCalculationPhase;
    private sealed record AllocateScratchCase : SelectionCalculationPhase;
    private sealed record PrepareLabelStartCase : SelectionCalculationPhase;
    private sealed record PrepareLabelUnitCase : SelectionCalculationPhase;
    private sealed record ReusePreparationCase : SelectionCalculationPhase;
    private sealed record PrepareQueryStartCase : SelectionCalculationPhase;
    private sealed record PrepareQueryUnitCase : SelectionCalculationPhase;
    private sealed record BuildQueryStartCase : SelectionCalculationPhase;
    private sealed record BuildQueryCase : SelectionCalculationPhase;
    private sealed record RankStartCase : SelectionCalculationPhase;
    private sealed record RankCandidateCase : SelectionCalculationPhase;
    private sealed record SortStartCase : SelectionCalculationPhase;
    private sealed record SortRunCase : SelectionCalculationPhase;
    private sealed record SortMergeCase : SelectionCalculationPhase;
    private sealed record PublishCase : SelectionCalculationPhase;
}
