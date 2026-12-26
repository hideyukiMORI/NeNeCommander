namespace NeNeCommander.Application.Sessions;

/// <summary>A descendant may reveal its parent, but cannot authorize pane preview or file launch.</summary>
public sealed record DescendantSelectionCandidate : SelectionCandidate
{
    internal DescendantSelectionCandidate(int ordinal, DescendantEntry entry) : base(ordinal)
    {
        Entry = entry;
    }

    /// <summary>Gets the exact entry from the completed search.</summary>
    public DescendantEntry Entry { get; }
    private protected override void RestrictDerivation() { }
}
