namespace NeNeCommander.Application.Search;

internal sealed record SelectionRank
{
    private SelectionRank(SelectionRankTier tier, int gaps, int start, int length)
    {
        Tier = tier;
        Gaps = gaps;
        Start = start;
        Length = length;
    }

    internal SelectionRankTier Tier { get; }
    internal int Gaps { get; }
    internal int Start { get; }
    internal int Length { get; }

    internal static SelectionRank Create(SelectionRankTier tier, int gaps, int start, int length)
    {
        return new SelectionRank(tier, gaps, start, length);
    }
}
