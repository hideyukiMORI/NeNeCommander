using System;

namespace NeNeCommander.Application.Search;

internal sealed record SelectionWorkPolicy
{
    private SelectionWorkPolicy(SelectionSourceLimits source, int queryUnits, long ticks)
    {
        Source = source;
        MaximumQueryUnits = queryUnits;
        MaximumTicks = ticks;
    }

    internal SelectionSourceLimits Source { get; }
    internal int MaximumCandidates => Source.MaximumCandidates;
    internal int MaximumLabelUnits => Source.MaximumLabelUnits;
    internal long MaximumCandidateUnits => Source.MaximumCandidateUnits;
    internal int MaximumQueryUnits { get; }
    internal long MaximumTicks { get; }
    internal static SelectionWorkPolicy Default { get; } = Create(SelectionSourceLimits.Create(10000, 32767, 4194304), 128, 50000000);

    internal static SelectionWorkPolicy Create(SelectionSourceLimits source, int queryUnits, long ticks)
    {
        ArgumentNullException.ThrowIfNull(source);
        return queryUnits is < 1 or > 128 || ticks < 1 ? throw new ArgumentOutOfRangeException(nameof(queryUnits)) : new SelectionWorkPolicy(source, queryUnits, ticks);
    }

    internal bool RetainsSourceLimits(SelectionWorkPolicy other)
    {
        return Source == other.Source;
    }
}
