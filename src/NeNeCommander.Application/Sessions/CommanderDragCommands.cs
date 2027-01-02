using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Application.Sessions;

/// <summary>Qualifies file drags against the current pane and modal input owners.</summary>
public sealed class CommanderDragCommands
{
    private readonly DualPaneSession _panes;
    private readonly Func<bool> _anotherScopeOwnsInput;

    internal CommanderDragCommands(DualPaneSession panes, Func<bool> anotherScopeOwnsInput)
    {
        _panes = panes;
        _anotherScopeOwnsInput = anotherScopeOwnsInput;
    }

    /// <summary>Gets the live pane state only while file gestures are permitted.</summary>
    public DualPaneSnapshot? Current => CanDragFiles ? _panes.Current : null;

    /// <summary>Gets whether panes can currently own a file gesture.</summary>
    public bool CanDragFiles => !_anotherScopeOwnsInput() && _panes.Current.CanInteractWithPanes;

    /// <summary>Captures the live batch and its identity before offering it to a drop target.</summary>
    public async Task<PaneDrag?> PrepareDragAsync(PaneSide side, NeNeCommander.Application.Directories.DirectoryEntry row,
        CancellationToken cancellationToken)
    {
        if (!CanDragFiles || PaneDrag.Capture(_panes.Current, side, row) is not PaneDrag drag)
        {
            return null;
        }
        await _panes.PrepareDragAsync(drag, cancellationToken);
        return !cancellationToken.IsCancellationRequested && CanDragFiles && drag.Matches(_panes.Current)
            ? drag : null;
    }
}
