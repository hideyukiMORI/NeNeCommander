using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Panes;

/// <summary>One live drag, qualified by its exact source pane and selected rows.</summary>
public sealed class PaneDrag
{
    private readonly PaneSnapshot _expected;
    private readonly PaneSide _side;
    private int _retired;

    private PaneDrag(PaneSnapshot expected, PaneSide side, IReadOnlyList<FileSystemPath> sources)
    {
        _expected = expected;
        _side = side;
        Sources = sources;
    }

    /// <summary>Gets the frozen path batch for the native Copy offer.</summary>
    public IReadOnlyList<FileSystemPath> Sources { get; }

    /// <summary>Captures only a visible, selected row of the active idle pane.</summary>
    internal static PaneDrag? Capture(DualPaneSnapshot current, PaneSide side, DirectoryEntry row)
    {
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(row);
        return current.ActiveSide != side || current.Of(side).Content is not PaneContentListed listed ||
            !listed.State.VisibleEntries.Any(item => ReferenceEquals(row, item)) ||
            FileClipboardOffer.Capture(current, OperationKind.Copy) is not FileClipboardOffer batch ||
            !batch.Sources.Contains(row.Path, FileSystemPathIdentityComparer.Instance) ||
            batch.Sources.Any(item => item is not WindowsLocalPath)
                ? null : new PaneDrag(current.Of(side), side, batch.Sources);
    }

    /// <summary>Retires the gesture without taking any action on the source files.</summary>
    public void Retire()
    {
        _ = Interlocked.Exchange(ref _retired, 1);
    }

    /// <summary>Checks the exact owner and generation before allowing a local operation.</summary>
    public bool Matches(DualPaneSnapshot current)
    {
        ArgumentNullException.ThrowIfNull(current);
        return Volatile.Read(ref _retired) == 0 && current.CanInteractWithPanes &&
            current.ActiveSide == _side && ReferenceEquals(current.Of(_side), _expected);
    }

    internal FileCutSnapshot Identity { get; private set; } = FileCutSnapshot.Empty;

    internal async System.Threading.Tasks.Task PrepareAsync(FileOperationGateway gateway, CancellationToken cancellationToken)
    {
        Identity = await gateway.CaptureCutAsync(Sources, cancellationToken);
    }

    internal bool Consume(DualPaneSnapshot current)
    {
        return Matches(current) && Interlocked.Exchange(ref _retired, 1) == 0;
    }
}
