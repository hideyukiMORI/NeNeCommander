using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Search;

internal sealed class SelectionRankingCandidate
{
    private SelectionRankingCandidate(SelectionCandidate target, string label)
    {
        Target = target;
        Label = label;
    }

    internal SelectionCandidate Target { get; }
    internal string Label { get; }
    internal int Ordinal => Target.Ordinal;

    internal static SelectionRankingCandidate Create(SelectionCandidate target, string label)
    {
        return new SelectionRankingCandidate(target, label);
    }
}
