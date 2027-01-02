using System;
using System.Linq;
using NeNeCommander.Application.Directories;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Panes;

/// <summary>Directory under the pointer, bound to a particular rendered pane generation.</summary>
public sealed class PaneDropTarget
{
    private readonly PaneSnapshot _expected;
    private readonly PaneSide _side;

    private PaneDropTarget(PaneSnapshot expected, PaneSide side, WindowsLocalPath directory)
    {
        _expected = expected;
        _side = side;
        Directory = directory;
    }

    /// <summary>Gets the captured directory for both feedback and transfer.</summary>
    public WindowsLocalPath Directory { get; }

    /// <summary>Captures the visible folder or the displayed directory for an empty area.</summary>
    public static PaneDropTarget? Capture(DualPaneSnapshot current, PaneSide side, DirectoryEntry? row)
    {
        ArgumentNullException.ThrowIfNull(current);
        return !current.CanInteractWithPanes || current.Of(side).Content is not PaneContentListed pane ||
            (row is not null && (row.Kind != DirectoryEntryKind.Directory ||
                !pane.State.VisibleEntries.Any(item => ReferenceEquals(row, item))))
            ? null : (row?.Path ?? pane.Listing.Location) is WindowsLocalPath directory
            ? new PaneDropTarget(current.Of(side), side, directory)
            : null;
    }

    /// <summary>Matches only the exact destination that was shown before release.</summary>
    public bool SameAs(PaneDropTarget? other)
    {
        return other is not null && other._side == _side && ReferenceEquals(other._expected, _expected) &&
            ReferenceEquals(other.Directory, Directory);
    }

    internal bool Matches(DualPaneSnapshot current)
    {
        return current.CanInteractWithPanes && ReferenceEquals(current.Of(_side), _expected);
    }
}
