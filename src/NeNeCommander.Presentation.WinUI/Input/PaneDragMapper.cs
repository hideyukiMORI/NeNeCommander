using System;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Presentation.WinUI.Input;

/// <summary>Chooses the action for a gesture. External offers can only copy.</summary>
public static class PaneDragMapper
{
    /// <summary>Resolves an external gesture without inspecting the untrusted source paths.</summary>
    public static OperationKind? External(PanePointerModifier modifier)
    {
        ArgumentNullException.ThrowIfNull(modifier);
        return modifier == PanePointerModifier.None || modifier == PanePointerModifier.Control
            ? OperationKind.Copy : null;
    }

    /// <summary>Requires a fresh mounted-volume observation for an implicit local action.</summary>
    public static OperationKind? Local(PanePointerModifier modifier, bool? sharesVolume)
    {
        ArgumentNullException.ThrowIfNull(modifier);
        return modifier switch
        {
            _ when modifier == PanePointerModifier.Control => OperationKind.Copy,
            _ when modifier == PanePointerModifier.Shift => OperationKind.Move,
            _ when modifier != PanePointerModifier.None || sharesVolume is null => null,
            _ => sharesVolume.Value ? OperationKind.Move : OperationKind.Copy,
        };
    }
}
