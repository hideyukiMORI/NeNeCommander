using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Bookmarks;
using NeNeCommander.Application.Locations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;

namespace NeNeCommander.Application.Input;

/// <summary>
/// Represents the closed set of user intents emitted by presentation input mappers.
/// </summary>
public abstract record UserIntent
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    /// <summary>Gets the intent to focus the next visible item.</summary>
    public static UserIntent MoveNext { get; } = new MoveNextIntent();

    /// <summary>Gets the intent to focus the previous visible item.</summary>
    public static UserIntent MovePrevious { get; } = new MovePreviousIntent();

    /// <summary>Gets the intent to focus the first visible item.</summary>
    public static UserIntent FocusFirst { get; } = new FocusFirstIntent();

    /// <summary>Gets the intent to focus the last visible item.</summary>
    public static UserIntent FocusLast { get; } = new FocusLastIntent();

    /// <summary>Gets the intent to move down by half the visible page.</summary>
    public static UserIntent MoveHalfPageDown { get; } = new MoveHalfPageDownIntent();

    /// <summary>Gets the intent to move up by half the visible page.</summary>
    public static UserIntent MoveHalfPageUp { get; } = new MoveHalfPageUpIntent();

    /// <summary>Gets the intent to navigate to the parent location.</summary>
    public static UserIntent NavigateParent { get; } = new NavigateParentIntent();

    /// <summary>Gets the intent to navigate to the previous successful location.</summary>
    public static UserIntent NavigateBack { get; } = new NavigateBackIntent();

    /// <summary>Gets the intent to navigate to the next successful location.</summary>
    public static UserIntent NavigateForward { get; } = new NavigateForwardIntent();

    /// <summary>Gets the intent to open the focused item.</summary>
    public static UserIntent OpenFocused { get; } = new OpenFocusedIntent();

    /// <summary>Gets selection of the focused entry in its Windows Shell parent.</summary>
    public static UserIntent RevealFocused { get; } = new RevealFocusedIntent();

    /// <summary>Gets selection of the active listed folder in its Windows Shell parent.</summary>
    public static UserIntent RevealLocation { get; } = new RevealLocationIntent();

    /// <summary>Gets the intent to activate the other pane.</summary>
    public static UserIntent ActivateOtherPane { get; } = new ActivateOtherPaneIntent();

    /// <summary>Gets the intent to open the current listed location in the opposite pane without activating it.</summary>
    public static UserIntent OpenCurrentLocationInOtherPane { get; } = new OpenCurrentLocationInOtherPaneIntent();

    /// <summary>Gets the host admission request for the current visible-item search and preview.</summary>
    public static UserIntent OpenSelectionPicker { get; } = OpenSelectionSource(SelectionSourceKind.VisibleItems);

    /// <summary>Requests the existing host to open one explicitly selected candidate source.</summary>
    public static SelectionPickerOpening OpenSelectionSource(SelectionSourceKind source)
    {
        return new SelectionPickerOpening(source);
    }

    /// <summary>Gets the host admission request to preview the exact ordinary focused entry.</summary>
    public static UserIntent OpenPanePreview { get; } = new OpenPanePreviewIntent();

    /// <summary>Toggles a read-only preview that follows the active file list for this window.</summary>
    public static UserIntent ToggleFollowingPreview { get; } = new ToggleFollowingPreviewIntent();

    private sealed record ToggleFollowingPreviewIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record OpenPanePreviewIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Gets the intent to edit the active pane's loaded-name query.</summary>
    public static UserIntent OpenPaneFilter { get; } = new OpenPaneFilterIntent();

    /// <summary>Gets the intent to clear the active pane's loaded-name query.</summary>
    public static UserIntent ClearPaneFilter { get; } = new ClearPaneFilterIntent();

    /// <summary>Qualifies native committed text by the exact rendered filter editor.</summary>
    public static UserIntent ChangePaneFilterText(PaneFilterEditing expectedState, string rawText)
    {
        return new PaneFilterTextSubmission(expectedState, rawText);
    }

    /// <summary>Qualifies one native filter completion, cancellation or focus loss.</summary>
    public static PaneFilterEditSubmission FinishPaneFilter(PaneFilterEditing expectedState, PaneFilterEditAction action, string rawText)
    {
        return new PaneFilterEditSubmission(expectedState, action, rawText);
    }

    /// <summary>Captures one explicit pane-surface filter request through existing pointer admission.</summary>
    public static UserIntent RequestPaneFilter(PaneSide side, PaneSnapshot expectedSnapshot, PaneFilterEntryAction action)
    {
        return new PaneFilterEntryRequest(side, expectedSnapshot, action);
    }

    /// <summary>Gets the intent to toggle explicit selection for the focus item.</summary>
    public static UserIntent ToggleSelection { get; } = new ToggleSelectionIntent();

    /// <summary>Gets the intent to select every currently visible entry without moving focus.</summary>
    public static UserIntent SelectAll { get; } = new SelectAllIntent();

    /// <summary>Gets the intent to invert selection over currently visible entries without moving focus.</summary>
    public static UserIntent InvertSelection { get; } = new InvertSelectionIntent();

    /// <summary>Gets the intent to clear idle selection and its anchor without moving focus.</summary>
    public static UserIntent ClearSelection { get; } = new ClearSelectionIntent();

    /// <summary>Gets the intent to extend or shrink the inclusive anchored range one row forward without wrapping.</summary>
    public static UserIntent SelectRangeNext { get; } = new SelectRangeNextIntent();

    /// <summary>Gets the intent to extend or shrink the inclusive anchored range one row backward without wrapping.</summary>
    public static UserIntent SelectRangePrevious { get; } = new SelectRangePreviousIntent();

    /// <summary>Gets the intent to extend or shrink the anchored range down by half the visible page.</summary>
    public static UserIntent SelectRangeHalfPageDown { get; } = new SelectRangeHalfPageDownIntent();

    /// <summary>Gets the intent to extend or shrink the anchored range up by half the visible page.</summary>
    public static UserIntent SelectRangeHalfPageUp { get; } = new SelectRangeHalfPageUpIntent();

    /// <summary>Gets the intent to select the inclusive anchored range to the first visible entry.</summary>
    public static UserIntent SelectRangeFirst { get; } = new SelectRangeFirstIntent();

    /// <summary>Gets the intent to select the inclusive anchored range to the last visible entry.</summary>
    public static UserIntent SelectRangeLast { get; } = new SelectRangeLastIntent();

    /// <summary>Gets the intent to toggle hidden and system entries in the active pane.</summary>
    public static UserIntent ToggleHiddenItems { get; } = new ToggleHiddenItemsIntent();

    /// <summary>
    /// Gets the intent to sort the active pane by name: again on a name order it reverses the
    /// direction, and from another key it starts ascending.
    /// </summary>
    public static UserIntent SortByName { get; } = new SortByNameIntent();

    /// <summary>
    /// Gets the intent to sort the active pane by extension: again on an extension order it
    /// reverses the direction, and from another key it starts ascending.
    /// </summary>
    public static UserIntent SortByExtension { get; } = new SortByExtensionIntent();

    /// <summary>
    /// Gets the intent to sort the active pane by the provider-reported size (ADR-0056): again on a
    /// size order it reverses the direction, and from another key it starts ascending.
    /// </summary>
    public static UserIntent SortBySize { get; } = new SortBySizeIntent();

    /// <summary>
    /// Gets the intent to sort the active pane by the provider-reported modification time
    /// (ADR-0056): again on a modification-time order it reverses the direction, and from another
    /// key it starts ascending.
    /// </summary>
    public static UserIntent SortByModified { get; } = new SortByModifiedIntent();

    /// <summary>Gets the intent to cancel transient state or clear selection.</summary>
    public static UserIntent Escape { get; } = new EscapeIntent();

    /// <summary>Gets the intent to begin rename.</summary>
    public static UserIntent Rename { get; } = new RenameIntent();

    /// <summary>Gets the intent to copy to the passive pane.</summary>
    public static UserIntent Copy { get; } = new CopyIntent();

    /// <summary>Gets the intent to move to the passive pane.</summary>
    public static UserIntent Move { get; } = new MoveIntent();

    /// <summary>Gets the intent to create a directory.</summary>
    public static UserIntent CreateDirectory { get; } = new CreateDirectoryIntent();

    /// <summary>Gets the operation to create one empty text file.</summary>
    public static UserIntent CreateTextFile { get; } = new CreateTextFileIntent();

    private sealed record CreateTextFileIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Gets the intent to request deletion.</summary>
    public static UserIntent Delete { get; } = new DeleteIntent();

    /// <summary>Gets the intent to focus the address input.</summary>
    public static UserIntent FocusAddress { get; } = new FocusAddressIntent();

    /// <summary>Gets the layout intent that shifts the divider to the left.</summary>
    public static UserIntent MoveDividerLeft { get; } = new MoveDividerLeftIntent();

    private sealed record MoveDividerLeftIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Gets the layout intent that shifts the divider to the right.</summary>
    public static UserIntent MoveDividerRight { get; } = new MoveDividerRightIntent();

    private sealed record MoveDividerRightIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Gets the layout intent that restores equal pane widths.</summary>
    public static UserIntent EqualizePanes { get; } = new EqualizePanesIntent();

    private sealed record EqualizePanesIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Gets the intent to refresh the active pane.</summary>
    public static UserIntent Refresh { get; } = new RefreshIntent();

    /// <summary>Gets the intent to confirm the pending modal question.</summary>
    public static UserIntent Confirm { get; } = new ConfirmIntent();

    /// <summary>Gets the intent to open the session-owned settings editor.</summary>
    public static UserIntent OpenSettings { get; } = new OpenSettingsIntent();

    /// <summary>Gets the intent to enter the one theme picker from settings or the command palette.</summary>
    public static UserIntent OpenColorSchemes { get; } = new OpenColorSchemesIntent();

    /// <summary>Gets the intent to open the session-owned command palette.</summary>
    public static UserIntent OpenCommandPalette { get; } = new OpenCommandPaletteIntent();

    /// <summary>Gets keyboard context selection over the current active pane without changing its targets.</summary>
    public static UserIntent OpenContextMenu { get; } = new OpenContextMenuIntent();

    /// <summary>Gets the intent to open the session-owned bookmark catalog editor.</summary>
    public static UserIntent OpenBookmarks { get; } = new OpenBookmarksIntent();

    /// <summary>Gets the intent to open the session-owned window adjustment mode.</summary>
    public static UserIntent OpenWindowAdjustment { get; } = new OpenWindowAdjustmentIntent();

    /// <summary>Gets the intent to open or close the keyboard help surface (ADR-0076).</summary>
    public static UserIntent OpenHelp { get; } = new OpenHelpIntent();

    /// <summary>Gets the intent to open the session-owned Locations picker of drives and WSL roots.</summary>
    public static UserIntent OpenLocations { get; } = new OpenLocationsIntent();

    /// <summary>Gets direct bookmark-navigation slot 1.</summary>
    public static UserIntent BookmarkSlotOne { get; } =
        new BookmarkShortcutSelection(BookmarkShortcutSlot.One);

    /// <summary>Gets direct bookmark-navigation slot 2.</summary>
    public static UserIntent BookmarkSlotTwo { get; } =
        new BookmarkShortcutSelection(BookmarkShortcutSlot.Two);

    /// <summary>Gets direct bookmark-navigation slot 3.</summary>
    public static UserIntent BookmarkSlotThree { get; } =
        new BookmarkShortcutSelection(BookmarkShortcutSlot.Three);

    /// <summary>Gets direct bookmark-navigation slot 4.</summary>
    public static UserIntent BookmarkSlotFour { get; } =
        new BookmarkShortcutSelection(BookmarkShortcutSlot.Four);

    /// <summary>Gets direct bookmark-navigation slot 5.</summary>
    public static UserIntent BookmarkSlotFive { get; } =
        new BookmarkShortcutSelection(BookmarkShortcutSlot.Five);

    /// <summary>Gets direct bookmark-navigation slot 6.</summary>
    public static UserIntent BookmarkSlotSix { get; } =
        new BookmarkShortcutSelection(BookmarkShortcutSlot.Six);

    /// <summary>Gets direct bookmark-navigation slot 7.</summary>
    public static UserIntent BookmarkSlotSeven { get; } =
        new BookmarkShortcutSelection(BookmarkShortcutSlot.Seven);

    /// <summary>Gets direct bookmark-navigation slot 8.</summary>
    public static UserIntent BookmarkSlotEight { get; } =
        new BookmarkShortcutSelection(BookmarkShortcutSlot.Eight);

    /// <summary>Gets direct bookmark-navigation slot 9.</summary>
    public static UserIntent BookmarkSlotNine { get; } =
        new BookmarkShortcutSelection(BookmarkShortcutSlot.Nine);

    private protected UserIntent()
    {
    }

    /// <summary>Creates the intent that confirms a name-entry modal with the text the user typed.</summary>
    /// <param name="name">Untrusted name text; validation belongs to the request built from it.</param>
    /// <returns>A <see cref="NameSubmission"/> carrying the text verbatim.</returns>
    public static UserIntent SubmitName(string name)
    {
        return new NameSubmission(name);
    }

    /// <summary>Creates one row gesture qualified by the exact pane and owned entry it displayed.</summary>
    public static UserIntent InteractWithPaneEntry(
        PaneSide side,
        PaneSnapshot expectedSnapshot,
        DirectoryEntry entry,
        PaneEntryAction action)
    {
        return new PaneRowInteraction(side, expectedSnapshot, entry, action);
    }

    /// <summary>Creates one blank-list or header gesture qualified by the exact rendered pane.</summary>
    public static UserIntent InteractWithPaneSurface(
        PaneSide side,
        PaneSnapshot expectedSnapshot,
        PaneSurfaceAction action)
    {
        return new PaneSurfaceInteraction(side, expectedSnapshot, action);
    }

    /// <summary>Creates an explicit address-edit start intent for the requested pane.</summary>
    public static UserIntent BeginAddressEdit(PaneSide side)
    {
        return new AddressFocusSubmission(side);
    }

    /// <summary>Creates an address submission carrying untrusted native editor text verbatim.</summary>
    public static UserIntent SubmitAddress(AddressEditorState expectedState, string rawText)
    {
        return new AddressSubmission(expectedState, rawText);
    }

    /// <summary>Creates a modal cancellation qualified by the editor state that owns it.</summary>
    public static UserIntent CancelAddress(AddressEditorState expectedState)
    {
        return new AddressCancellation(expectedState);
    }

    /// <summary>Creates a palette selection qualified by the exact open state that owns it.</summary>
    public static UserIntent SubmitCommand(CommandPaletteOpen expectedState, UserIntent selectedIntent)
    {
        return new CommandPaletteSubmission(expectedState, selectedIntent);
    }

    /// <summary>Creates a palette cancellation qualified by the exact open state that owns it.</summary>
    public static UserIntent CancelCommandPalette(CommandPaletteOpen expectedState)
    {
        return new CommandPaletteCancellation(expectedState);
    }

    /// <summary>Creates a Locations entry selection qualified by the exact open state that showed it.</summary>
    public static UserIntent SelectLocation(LocationsOpen expectedState, LocationItem item)
    {
        return new LocationSelection(expectedState, item);
    }

    /// <summary>Creates a Locations picker cancellation qualified by the exact open state that owns it.</summary>
    public static UserIntent CancelLocations(LocationsOpen expectedState)
    {
        return new LocationsCancellation(expectedState);
    }

    /// <summary>Creates a conflict decision qualified by the exact operation displayed by the modal.</summary>
    public static UserIntent ResolveConflict(
        OperationAwaitingConflict expectedState,
        TransferConflictDecision decision,
        TransferConflictScope scope)
    {
        return new ConflictDecisionSubmission(expectedState, decision, scope);
    }

    /// <summary>Creates an intent selecting one approved color scheme.</summary>
    /// <param name="scheme">Approved scheme selected by the editor.</param>
    /// <returns>The typed selection intent.</returns>
    public static UserIntent SelectColorScheme(ColorScheme scheme)
    {
        return new ColorSchemeSelection(scheme);
    }

    /// <summary>Creates an explicit theme acceptance qualified by the picker that displayed it.</summary>
    public static UserIntent SubmitColorScheme(ColorSchemePickerOpen expectedState, ColorScheme scheme)
    {
        return new ColorSchemePickerSubmission(expectedState, scheme);
    }

    /// <summary>Creates a theme cancellation qualified by the picker that owns it.</summary>
    public static UserIntent CancelColorSchemePicker(ColorSchemePickerOpen expectedState)
    {
        return new ColorSchemePickerCancellation(expectedState);
    }

    /// <summary>Creates an intent selecting the next-launch hidden-item default.</summary>
    /// <param name="visibility">Closed visibility selected by the editor.</param>
    /// <returns>The typed selection intent.</returns>
    public static UserIntent SelectLaunchHiddenItemVisibility(HiddenItemVisibility visibility)
    {
        return new LaunchHiddenItemVisibilitySelection(visibility);
    }

    /// <summary>Creates an intent selecting the interface language for the next launch.</summary>
    /// <param name="language">Shipped language selected by the editor.</param>
    /// <returns>The typed selection intent.</returns>
    public static UserIntent SelectInterfaceLanguage(InterfaceLanguage language)
    {
        return new InterfaceLanguageSelection(language);
    }

    /// <summary>Creates an intent selecting the normal footer hint visibility.</summary>
    /// <param name="visibility">Closed visibility selected by the editor.</param>
    /// <returns>The typed selection intent.</returns>
    public static UserIntent SelectKeyHintVisibility(KeyHintVisibility visibility)
    {
        return new KeyHintVisibilitySelection(visibility);
    }

    /// <summary>Creates a manager navigation intent from the complete entry the user selected.</summary>
    public static UserIntent NavigateBookmark(BookmarkSelection selection)
    {
        return new BookmarkNavigationSelection(selection);
    }

    /// <summary>Creates an intent for one closed bookmark-manager action.</summary>
    public static UserIntent ManageBookmarks(BookmarkEditorAction action)
    {
        return new BookmarkEditorActionSubmission(action);
    }

    private sealed record MoveNextIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record MovePreviousIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record FocusFirstIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record FocusLastIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record MoveHalfPageDownIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record MoveHalfPageUpIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record NavigateParentIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record NavigateBackIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record NavigateForwardIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record RevealFocusedIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record RevealLocationIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record OpenFocusedIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record OpenCurrentLocationInOtherPaneIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record ActivateOtherPaneIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record ToggleSelectionIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record ToggleHiddenItemsIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SortByNameIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SortByExtensionIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SortBySizeIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SortByModifiedIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record EscapeIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record RenameIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record CopyIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record MoveIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record CreateDirectoryIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record DeleteIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record FocusAddressIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record RefreshIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record ConfirmIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record OpenColorSchemesIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record OpenSettingsIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record OpenContextMenuIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record OpenCommandPaletteIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record OpenBookmarksIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record OpenWindowAdjustmentIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record OpenHelpIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record OpenLocationsIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SelectAllIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record InvertSelectionIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record ClearSelectionIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SelectRangeNextIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SelectRangePreviousIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SelectRangeHalfPageDownIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SelectRangeHalfPageUpIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SelectRangeFirstIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SelectRangeLastIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record OpenPaneFilterIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record ClearPaneFilterIntent : UserIntent
    {
        private protected override void RestrictDerivation()
        {
        }
    }
}
