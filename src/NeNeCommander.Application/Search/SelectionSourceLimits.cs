using System;

namespace NeNeCommander.Application.Search;

internal sealed record SelectionSourceLimits
{
    private SelectionSourceLimits(int candidates, int labelUnits, long totalUnits)
    {
        MaximumCandidates = candidates;
        MaximumLabelUnits = labelUnits;
        MaximumCandidateUnits = totalUnits;
    }

    internal int MaximumCandidates { get; }
    internal int MaximumLabelUnits { get; }
    internal long MaximumCandidateUnits { get; }

    internal static SelectionSourceLimits Create(int candidates, int labelUnits, long totalUnits)
    {
        return candidates is < 1 or > 10000 || labelUnits is < 1 or > 32767 || totalUnits < 0 ? throw new ArgumentOutOfRangeException(nameof(candidates)) : new SelectionSourceLimits(candidates, labelUnits, totalUnits);
    }
}
