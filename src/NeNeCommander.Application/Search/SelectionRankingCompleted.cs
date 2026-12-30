using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Search;
/// <summary>Carries the exact query result produced by a completed ranking calculation.</summary>
public sealed record SelectionRankingCompleted : SelectionRankingOutcome
{
    private SelectionRankingCompleted(SelectionResults results)
    {
        Results = results;
    }

    /// <summary>Gets the complete result or a closed limit with no partial candidates.</summary>
    public SelectionResults Results { get; }

    internal static SelectionRankingCompleted Create(SelectionResults results)
    {
        return new SelectionRankingCompleted(results);
    }

    private protected override void RestrictDerivation()
    {
    }
}
