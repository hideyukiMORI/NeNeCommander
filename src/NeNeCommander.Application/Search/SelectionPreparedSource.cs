using System;

namespace NeNeCommander.Application.Search;

internal sealed class SelectionPreparedSource
{
    private readonly SelectionSourcePreparation _preparation;
    private SelectionPreparedSource(SelectionSourcePreparation preparation)
    {
        _preparation = preparation;
    }

    internal SelectionRankingSource Source => _preparation.Source;
    internal SelectionWorkPolicy Policy => _preparation.Policy;
    internal long PreparationTicks => _preparation.Tokens + (2L * _preparation.Count) + 1;

    internal static SelectionPreparedSource Create(SelectionSourcePreparation preparation)
    {
        return preparation.Complete ? new SelectionPreparedSource(preparation) : throw new InvalidOperationException("A complete source preparation is required.");
    }

    internal bool Matches(SelectionRankingSource source, SelectionWorkPolicy policy)
    {
        return ReferenceEquals(Source, source) && Policy.RetainsSourceLimits(policy);
    }

    internal void ResetCursor(SelectionMatchCursor cursor, int index)
    {
        _preparation.ResetCursor(cursor, index);
    }
}
