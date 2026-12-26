using System;

namespace NeNeCommander.Application.Search;

internal sealed class SelectionRankedResults
{
    private readonly SelectionRankedCandidate?[] _values;
    internal SelectionRankedResults(SelectionRankingRequest request, SelectionRankedCandidate?[] values, int count)
    {
        Request = request;
        _values = values;
        Count = count;
    }

    internal SelectionRankingRequest Request { get; }
    internal int Count { get; }

    internal SelectionRankedCandidate At(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);
        return _values[index] ?? throw new InvalidOperationException("A completed match is required.");
    }
}
