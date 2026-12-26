using NeNeCommander.Application.Directories;

namespace NeNeCommander.Application.Sessions;

/// <summary>One visible entry retained by reference from the captured pane.</summary>
public sealed record PaneSelectionCandidate : SelectionCandidate
{
    private PaneSelectionCandidate(int ordinal, DirectoryEntry entry) : base(ordinal)
    {
        Entry = entry;
    }

    /// <summary>Gets the exact immutable entry captured from the owning source.</summary>
    public DirectoryEntry Entry { get; }


    internal static PaneSelectionCandidate Create(int ordinal, DirectoryEntry entry)
    {
        return new PaneSelectionCandidate(ordinal, entry);
    }

    private protected override void RestrictDerivation()
    {
    }
}
