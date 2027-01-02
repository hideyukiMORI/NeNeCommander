using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using NeNeCommander.Application.Input;

namespace NeNeCommander.Presentation.WinUI.Commands;

/// <summary>Owns the sole Presentation correspondence from canonical intents to localized labels.</summary>
public static class CommandLabelCatalog
{
    private static readonly IReadOnlyList<CommandLabel> DeclaredLabels = new ReadOnlyCollection<CommandLabel>(
    [
        new(UserIntent.OpenFocused, "IntentLabelOpenFocused"),
        new(UserIntent.RevealFocused, "IntentLabelRevealFocused"),
        new(UserIntent.RevealLocation, "IntentLabelRevealLocation"),
        new(UserIntent.OpenContextMenu, "IntentLabelOpenContextMenu"),
        new(UserIntent.MoveDividerLeft, "IntentLabelMoveDividerLeft"),
        new(UserIntent.MoveDividerRight, "IntentLabelMoveDividerRight"),
        new(UserIntent.EqualizePanes, "IntentLabelEqualizePanes"),
        new(UserIntent.NavigateParent, "IntentLabelNavigateParent"),
        new(UserIntent.NavigateBack, "IntentLabelNavigateBack"),
        new(UserIntent.NavigateForward, "IntentLabelNavigateForward"),
        new(UserIntent.Refresh, "IntentLabelRefresh"),
        new(UserIntent.FocusAddress, "IntentLabelFocusAddress"),
        new(UserIntent.Rename, "IntentLabelRename"),
        new(UserIntent.Copy, "IntentLabelCopy"),
        new(UserIntent.Move, "IntentLabelMove"),
        new(UserIntent.CreateDirectory, "IntentLabelCreateDirectory"),
        new(UserIntent.CreateTextFile, "IntentLabelCreateTextFile"),
        new(UserIntent.Delete, "IntentLabelDelete"),
        new(UserIntent.ToggleSelection, "IntentLabelToggleSelection"),
        new(UserIntent.SelectAll, "IntentLabelSelectAll"),
        new(UserIntent.InvertSelection, "IntentLabelInvertSelection"),
        new(UserIntent.ClearSelection, "IntentLabelClearSelection"),
        new(UserIntent.OpenSelectionPicker, "IntentLabelOpenSelectionPicker"),
        new(UserIntent.ToggleFollowingPreview, "IntentLabelToggleFollowingPreview"),
        new(UserIntent.OpenPanePreview, "IntentLabelOpenPanePreview"),
        new(UserIntent.OpenPaneFilter, "IntentLabelOpenPaneFilter"),
        new(UserIntent.ClearPaneFilter, "IntentLabelClearPaneFilter"),
        new(UserIntent.SelectRangeNext, "IntentLabelSelectRangeNext"),
        new(UserIntent.SelectRangePrevious, "IntentLabelSelectRangePrevious"),
        new(UserIntent.SelectRangeHalfPageDown, "IntentLabelSelectRangeHalfPageDown"),
        new(UserIntent.SelectRangeHalfPageUp, "IntentLabelSelectRangeHalfPageUp"),
        new(UserIntent.SelectRangeFirst, "IntentLabelSelectRangeFirst"),
        new(UserIntent.SelectRangeLast, "IntentLabelSelectRangeLast"),
        new(UserIntent.ToggleHiddenItems, "IntentLabelToggleHiddenItems"),
        new(UserIntent.ActivateOtherPane, "IntentLabelActivateOtherPane"),
        new(UserIntent.OpenSettings, "IntentLabelOpenSettings"),
        new(UserIntent.OpenColorSchemes, "IntentLabelOpenColorSchemes"),
        new(UserIntent.SortByName, "IntentLabelSortByName"),
        new(UserIntent.SortByExtension, "IntentLabelSortByExtension"),
        new(UserIntent.OpenLocations, "IntentLabelOpenLocations"),
        new(UserIntent.SortBySize, "IntentLabelSortBySize"),
        new(UserIntent.SortByModified, "IntentLabelSortByModified"),
        new(UserIntent.MoveNext, "IntentLabelMoveNext"),
        new(UserIntent.MovePrevious, "IntentLabelMovePrevious"),
        new(UserIntent.OpenCommandPalette, "IntentLabelOpenCommandPalette"),
        new(UserIntent.OpenBookmarks, "IntentLabelOpenBookmarks"),
        new(UserIntent.OpenWindowAdjustment, "IntentLabelOpenWindowAdjustment"),
        new(UserIntent.Escape, "IntentLabelEscape"),
        new(UserIntent.Confirm, "IntentLabelConfirm"),
        new(UserIntent.OpenHelp, "IntentLabelOpenHelp"),
        new(UserIntent.OpenCurrentLocationInOtherPane, "IntentLabelOpenCurrentLocationInOtherPane"),
        new(UserIntent.FocusFirst, "IntentLabelFocusFirst"),
        new(UserIntent.FocusLast, "IntentLabelFocusLast"),
        new(UserIntent.MoveHalfPageDown, "IntentLabelMoveHalfPageDown"),
        new(UserIntent.MoveHalfPageUp, "IntentLabelMoveHalfPageUp"),
    ]);

    /// <summary>Gets the label declared for an intent.</summary>
    public static CommandLabel LabelFor(UserIntent intent)
    {
        ArgumentNullException.ThrowIfNull(intent);
        return DeclaredLabels.Single(label => label.Intent == intent);
    }
}
