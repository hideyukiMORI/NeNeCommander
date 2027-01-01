using System;
using System.Linq;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Presentation.WinUI.Input;

/// <summary>Chooses one allowed effect. A null origin is always an external source.</summary>
public static class PaneDragMapper
{
    /// <summary>Applies the supported drag modifiers without downgrading a requested Move.</summary>
    public static OperationKind? Resolve(PaneDrag? origin, PaneDropTarget target, PanePointerModifier modifier)
    {
        ArgumentNullException.ThrowIfNull(target);
        return modifier switch
        {
            _ when modifier == PanePointerModifier.Control => OperationKind.Copy,
            _ when modifier == PanePointerModifier.Shift => origin is null ? null : OperationKind.Move,
            _ when modifier != PanePointerModifier.None => null,
            _ when origin is not null && origin.Sources.All(source => source is WindowsLocalPath path &&
                string.Equals(path.Drive, target.Directory.Drive, StringComparison.OrdinalIgnoreCase)) => OperationKind.Move,
            _ => OperationKind.Copy,
        };
    }
}
