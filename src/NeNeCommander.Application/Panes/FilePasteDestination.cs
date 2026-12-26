using System;
using System.Threading;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Panes;

/// <summary>Freezes the active listing before acquiring a paste offer. The session still owns operation admission.</summary>
internal sealed class FilePasteDestination
{
    private readonly PaneSnapshot _pane;

    private FilePasteDestination(PaneSide side, PaneSnapshot pane, FileSystemPath location)
    {
        Side = side;
        _pane = pane;
        Location = location;
    }

    internal PaneSide Side { get; }
    internal FileSystemPath Location { get; }

    internal static FilePasteDestination? Capture(DualPaneSnapshot before)
    {
        ArgumentNullException.ThrowIfNull(before);
        PaneSnapshot pane = before.Of(before.ActiveSide);
        return before.CanInteractWithPanes && pane.Content is PaneContentListed listed
            ? new FilePasteDestination(before.ActiveSide, pane, listed.Listing.Location)
            : null;
    }

    // A same-path reload also replaces the captured pane. Never retarget a late request.
    internal bool Matches(DualPaneSnapshot current, FileOperationRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(request);
        return !cancellationToken.IsCancellationRequested && !current.HasExternalWork &&
            current.ActiveSide == Side && ReferenceEquals(current.Of(Side), _pane) && TargetsLocation(request);
    }

    private bool TargetsLocation(FileOperationRequest request)
    {
        return request switch
        {
            CopyRequest copy => ReferenceEquals(copy.Destination, Location),
            MoveRequest move => ReferenceEquals(move.Destination, Location),
            _ => false,
        };
    }
}
