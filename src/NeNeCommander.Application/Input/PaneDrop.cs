using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Input;

/// <summary>An admitted drag cannot be replayed or redirected by subsequent pane navigation.</summary>
public sealed record PaneDrop : UserIntent
{
    private readonly PaneDrag? _origin;
    private readonly PaneDropTarget _target;
    private readonly FileOperationRequestAccepted _request;
    private readonly Claim _claim = new();

    private PaneDrop(PaneDrag? origin, PaneDropTarget target, OperationKind kind, FileOperationRequestAccepted request)
    {
        _origin = origin;
        _target = target;
        Kind = kind;
        _request = request;
    }

    private protected override void RestrictDerivation()
    {
    }

    /// <summary>Gets the action shown for this drop.</summary>
    public OperationKind Kind { get; }

    /// <summary>Creates a local transfer from a private live drag.</summary>
    public static PaneDrop? Local(PaneDrag drag, PaneDropTarget target, OperationKind kind)
    {
        ArgumentNullException.ThrowIfNull(drag);
        ArgumentNullException.ThrowIfNull(target);
        FileOperationRequestCreation creation = kind == OperationKind.Move
            ? MoveRequest.Create(drag.Sources, target.Directory)
            : CopyRequest.Create(drag.Sources, target.Directory);
        if (creation is FileOperationRequestAccepted { Request: MoveRequest move })
        {
            creation = move.BindCut(drag.Identity);
        }
        return (kind == OperationKind.Move || kind == OperationKind.Copy) &&
            creation is FileOperationRequestAccepted accepted && Safe(accepted.Request, target.Directory)
                ? new PaneDrop(drag, target, kind, accepted) : null;
    }

    /// <summary>Native names are never a Move authority.</summary>
    public static PaneDrop? External(IReadOnlyList<string> names, PaneDropTarget target)
    {
        ArgumentNullException.ThrowIfNull(target);
        return FilePasteRequest.Create(names, OperationKind.Copy, target.Directory) is FileOperationRequestAccepted accepted &&
            Safe(accepted.Request, target.Directory)
                ? new PaneDrop(null, target, OperationKind.Copy, accepted) : null;
    }

    private static bool Safe(FileOperationRequest request, WindowsLocalPath destination)
    {
        FileSystemPathIdentityComparer comparer = FileSystemPathIdentityComparer.Instance;
        return request.Sources.All(source => source is WindowsLocalPath &&
            !comparer.Equals(source.Parent, destination) &&
            !destination.CanonicalText.StartsWith(source.CanonicalText + "\\", StringComparison.OrdinalIgnoreCase));
    }

    internal FileOperationRequestAccepted? Take(DualPaneSnapshot current)
    {
        return _claim.Take() && _target.Matches(current) && (_origin is null || _origin.Consume(current))
            ? _request : null;
    }

    private sealed class Claim
    {
        private int _used;

        internal bool Take()
        {
            return Interlocked.Exchange(ref _used, 1) == 0;
        }
    }
}
