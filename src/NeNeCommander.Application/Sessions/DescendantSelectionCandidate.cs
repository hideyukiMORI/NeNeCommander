namespace NeNeCommander.Application.Sessions;

/// <summary>A descendant can reveal its parent. Files may request identity-bound preview, never launch.</summary>
public sealed record DescendantSelectionCandidate : SelectionCandidate
{
    internal DescendantSelectionCandidate(int ordinal, DescendantEntry entry) : base(ordinal)
    {
        Entry = entry;
    }

    /// <summary>Gets the exact entry from the ranked search window.</summary>
    public DescendantEntry Entry { get; }
    private protected override void RestrictDerivation() { }
}
