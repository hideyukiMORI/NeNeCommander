namespace NeNeCommander.Application.Search;

internal abstract record SelectionRankTier
{
    private SelectionRankTier()
    {
    }

    internal abstract int SortOrder { get; }
    internal static SelectionRankTier Exact { get; } = new ExactCase();

    private sealed record ExactCase : SelectionRankTier
    {
        internal override int SortOrder => 0;
    }

    internal static SelectionRankTier Prefix { get; } = new PrefixCase();

    private sealed record PrefixCase : SelectionRankTier
    {
        internal override int SortOrder => 1;
    }

    internal static SelectionRankTier Substring { get; } = new SubstringCase();

    private sealed record SubstringCase : SelectionRankTier
    {
        internal override int SortOrder => 2;
    }

    internal static SelectionRankTier Subsequence { get; } = new SubsequenceCase();

    private sealed record SubsequenceCase : SelectionRankTier
    {
        internal override int SortOrder => 3;
    }
}
