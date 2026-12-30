using System;
using System.Collections.Generic;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

// The menu selects an explicit source before the existing owner opens a surface.
internal static class SelectionPickerSourceMenu
{
    internal static IReadOnlyList<SelectionPickerOpening> Entries { get; } = Array.AsReadOnly(
    [
        UserIntent.OpenSelectionSource(SelectionSourceKind.VisibleItems),
        UserIntent.OpenSelectionSource(SelectionSourceKind.Bookmarks),
        UserIntent.OpenSelectionSource(SelectionSourceKind.RecentLocations),
        UserIntent.OpenSelectionSource(SelectionSourceKind.Commands),
        UserIntent.OpenSelectionSource(SelectionSourceKind.Descendants),
    ]);

    internal static string LabelFor(SelectionSourceKind source)
    {
        return source switch
        {
            _ when source == SelectionSourceKind.VisibleItems => "SelectionMenuVisibleItems",
            _ when source == SelectionSourceKind.Bookmarks => "SelectionMenuBookmarks",
            _ when source == SelectionSourceKind.RecentLocations => "SelectionMenuRecentLocations",
            _ when source == SelectionSourceKind.Descendants => "SelectionMenuDescendants",
            _ when source == SelectionSourceKind.Commands => "SelectionMenuCommands",
            _ => throw new ArgumentException("Unknown selection source.", nameof(source)),
        };
    }
}
