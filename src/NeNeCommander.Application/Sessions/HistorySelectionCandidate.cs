using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Sessions;

/// <summary>One history visit; duplicate paths retain distinct visit identities.</summary>
public sealed record HistorySelectionCandidate : SelectionCandidate
{
    private HistorySelectionCandidate(int ordinal, int visitIndex, FileSystemPath path) : base(ordinal)
    {
        Path = path;
        VisitIndex = visitIndex;
    }

    /// <summary>Gets the exact immutable path captured from the owning source.</summary>
    public FileSystemPath Path { get; }

    /// <summary>Gets the index of this visit in the captured chronological history.</summary>
    public int VisitIndex { get; }

    internal static HistorySelectionCandidate Create(int ordinal, int visitIndex, FileSystemPath path)
    {
        return new HistorySelectionCandidate(ordinal, visitIndex, path);
    }

    private protected override void RestrictDerivation()
    {
    }
}
