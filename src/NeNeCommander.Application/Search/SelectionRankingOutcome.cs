namespace NeNeCommander.Application.Search;
/// <summary>Distinguishes an owned cancellation from a completed whole-query result, including limits.</summary>
public abstract record SelectionRankingOutcome
{
    private protected SelectionRankingOutcome()
    {
    }

    private protected abstract void RestrictDerivation();
}
