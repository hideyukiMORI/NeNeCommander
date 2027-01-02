namespace NeNeCommander.Application.Search;

internal sealed record SelectionRankedCandidate
{
    private SelectionRankedCandidate(SelectionRankingCandidate candidate, SelectionRank rank)
    {
        Candidate = candidate;
        Rank = rank;
    }

    internal SelectionRankingCandidate Candidate { get; }
    internal SelectionRank Rank { get; }

    internal static SelectionRankedCandidate Create(SelectionRankingCandidate candidate, SelectionRank rank)
    {
        return new SelectionRankedCandidate(candidate, rank);
    }

    internal static int Compare(SelectionRankedCandidate left, SelectionRankedCandidate right)
    {
        int value = CompareRank(left, right);
        return value != 0 ? value : left.Candidate.Ordinal.CompareTo(right.Candidate.Ordinal);
    }

    internal static int CompareRank(SelectionRankedCandidate left, SelectionRankedCandidate right)
    {
        int value = left.Rank.Tier.SortOrder.CompareTo(right.Rank.Tier.SortOrder);
        if (value == 0)
        {
            value = left.Rank.Gaps.CompareTo(right.Rank.Gaps);
        }

        if (value == 0)
        {
            value = left.Rank.Start.CompareTo(right.Rank.Start);
        }

        if (value == 0)
        {
            value = left.Rank.Length.CompareTo(right.Rank.Length);
        }

        return value;
    }
}
