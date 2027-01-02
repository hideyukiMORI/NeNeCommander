using System;
using System.Collections.Generic;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Windowing;

namespace NeNeCommander.Presentation.WinUI.Windowing;

/// <summary>
/// Projects the Application-owned open window-adjustment mode into the helper the host renders. It
/// owns no resources, no geometry, and no decision: it names the outcome the mode already decided.
/// </summary>
public static class WindowAdjustmentPresenter
{
    private static readonly Dictionary<WindowAdjustmentAction, string> PlannedLabels = new()
    {
        [WindowAdjustmentAction.MoveLeft] = "WindowAdjustmentPlannedMoveLeft",
        [WindowAdjustmentAction.MoveDown] = "WindowAdjustmentPlannedMoveDown",
        [WindowAdjustmentAction.MoveUp] = "WindowAdjustmentPlannedMoveUp",
        [WindowAdjustmentAction.MoveRight] = "WindowAdjustmentPlannedMoveRight",
        [WindowAdjustmentAction.Narrow] = "WindowAdjustmentPlannedNarrow",
        [WindowAdjustmentAction.Widen] = "WindowAdjustmentPlannedWiden",
        [WindowAdjustmentAction.Shorten] = "WindowAdjustmentPlannedShorten",
        [WindowAdjustmentAction.Heighten] = "WindowAdjustmentPlannedHeighten",
        [WindowAdjustmentAction.Enlarge] = "WindowAdjustmentPlannedEnlarge",
        [WindowAdjustmentAction.Shrink] = "WindowAdjustmentPlannedShrink",
        [WindowAdjustmentAction.Maximize] = "WindowAdjustmentPlannedMaximize",
        [WindowAdjustmentAction.Center] = "WindowAdjustmentPlannedCenter",
        [WindowAdjustmentAction.Restore] = "WindowAdjustmentPlannedRestore",
        [WindowAdjustmentAction.PreviousDisplay] = "WindowAdjustmentPlannedPreviousDisplay",
        [WindowAdjustmentAction.NextDisplay] = "WindowAdjustmentPlannedNextDisplay",
    };

    private static readonly Dictionary<WindowAdjustmentRefusal, string> RefusedLabels = new()
    {
        [WindowAdjustmentRefusal.CaptionWouldLeaveDesktop] = "WindowAdjustmentRefusedCaption",
        [WindowAdjustmentRefusal.CenterDoesNotFit] = "WindowAdjustmentRefusedCenter",
        [WindowAdjustmentRefusal.AtMaximumSize] = "WindowAdjustmentRefusedMaximumSize",
        [WindowAdjustmentRefusal.AtMinimumSize] = "WindowAdjustmentRefusedMinimumSize",
        [WindowAdjustmentRefusal.WindowIsMaximized] = "WindowAdjustmentRefusedMaximized",
        [WindowAdjustmentRefusal.WindowIsMinimized] = "WindowAdjustmentRefusedMinimized",
        [WindowAdjustmentRefusal.WindowIsRestored] = "WindowAdjustmentRefusedRestored",
        [WindowAdjustmentRefusal.PresenterIsNotOverlapped] = "WindowAdjustmentRefusedNotOverlapped",
        [WindowAdjustmentRefusal.PlacementUnavailable] = "WindowAdjustmentRefusedUnavailable",
        [WindowAdjustmentRefusal.NoOtherDisplay] = "WindowAdjustmentRefusedNoOtherDisplay",
        [WindowAdjustmentRefusal.DisplayInformationUnavailable] = "WindowAdjustmentRefusedDisplayInformation",
        [WindowAdjustmentRefusal.WindowIsHidden] = "WindowAdjustmentRefusedHidden",
        [WindowAdjustmentRefusal.TargetCannotFit] = "WindowAdjustmentRefusedTargetCannotFit",
    };

    /// <summary>Creates the helper presentation of one Application-owned open mode.</summary>
    /// <param name="open">Exact open state the host is rendering.</param>
    /// <returns>The complete immutable helper presentation.</returns>
    public static WindowAdjustmentPresentation Present(WindowAdjustmentOpen open)
    {
        ArgumentNullException.ThrowIfNull(open);
        return new WindowAdjustmentPresentation(
            "WindowAdjustmentTitle",
            OutcomeResourceKey(open.Outcome),
            OutcomeBrushResourceKey(open.Outcome),
            WindowAdjustmentKeyHintPresenter.Present());
    }

    private static string OutcomeResourceKey(WindowAdjustmentOutcome outcome)
    {
        return outcome switch
        {
            WindowActionPlanned { Action.Zone: not null } => "WindowLayoutUnconfirmed",
            WindowActionPlanned planned => Declared(PlannedLabels, planned.Action),
            WindowActionRefused refused => Declared(RefusedLabels, refused.Reason),
            WindowTransferReported reported => TransferResourceKey(reported),
            _ => "WindowAdjustmentOutcomeIdle",
        };
    }

    private static string OutcomeBrushResourceKey(WindowAdjustmentOutcome outcome)
    {
        return outcome switch
        {
            WindowActionPlanned { Action.Zone: not null } => "StatusWarningBrush",
            WindowActionPlanned => "TextPrimaryBrush",
            WindowActionRefused => "StatusWarningBrush",
            WindowTransferReported reported => reported.Effect == WindowTransferEffect.Observed ? "TextPrimaryBrush" : "StatusWarningBrush",
            _ => "TextSecondaryBrush",
        };
    }

    private static string TransferResourceKey(WindowTransferReported reported)
    {
        return reported.Effect == WindowTransferEffect.Observed
            ? reported.Action == WindowAdjustmentAction.PreviousDisplay
                ? "WindowAdjustmentMovedPreviousDisplay"
                : "WindowAdjustmentMovedNextDisplay"
            : reported.Effect == WindowTransferEffect.Unconfirmed
                ? "WindowAdjustmentTransferUnconfirmed"
                : "WindowAdjustmentTransferNotApplied";
    }
    private static string Declared<TKey>(Dictionary<TKey, string> labels, TKey key)
        where TKey : notnull
    {
        return labels.TryGetValue(key, out string? label)
            ? label
            : throw new InvalidOperationException("The window adjustment outcome is not supported.");
    }
}
