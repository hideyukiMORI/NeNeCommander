namespace NeNeCommander.Application.Search;
/// <summary>An observed cancellation of this ranking calculation; it supplies no publishable result.</summary>
public sealed record SelectionRankingCancelled : SelectionRankingOutcome
{
    private SelectionRankingCancelled()
    {
    }

    internal static SelectionRankingCancelled Instance { get; } = new();

    private protected override void RestrictDerivation()
    {
    }
}
