using NeNeCommander.Application.Panes;

namespace NeNeCommander.Application.Sessions;

/// <summary>Represents a closed selection scope and its optional one-time file-list focus request.</summary>
public sealed record SelectionClosed : SelectionState
{
    private protected override void RestrictDerivation()
    {
    }

    internal SelectionClosed(PaneSide? fileListFocusSide)
    {
        FileListFocusSide = fileListFocusSide;
    }

    /// <summary>Gets the file list focused after valid cancellation, or absence after execution.</summary>
    public PaneSide? FileListFocusSide { get; }
}
