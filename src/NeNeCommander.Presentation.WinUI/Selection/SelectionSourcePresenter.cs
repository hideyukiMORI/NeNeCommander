using System;
using System.Globalization;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.Presentation.WinUI.Selection;

// Source scope is independent of query matches and reuses the canonical listing count qualifiers.
internal static class SelectionSourcePresenter
{
    internal static string Present(SelectionSource source, PanePresentation pane, Func<string, string> localize)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(pane);
        ArgumentNullException.ThrowIfNull(localize);
        PaneSnapshot captured = source.Side == PaneSide.Left ? source.Left : source.Right;
        return source.Kind switch
        {
            _ when !ReferenceEquals(captured, pane.SourceSnapshot) =>
                throw new ArgumentException("The pane projection must belong to the captured source.", nameof(pane)),
            _ when source.Kind == SelectionSourceKind.Descendants =>
                string.Format(CultureInfo.InvariantCulture, localize("SelectionSourceDescendantsFormat"), pane.AddressText),
            _ when source.Kind == SelectionSourceKind.VisibleItems =>
                string.Format(CultureInfo.InvariantCulture, localize("SelectionSourceVisibleFormat"),
                    pane.AddressText, PaneCountsLine.Compose(pane, localize)),
            _ => string.Format(CultureInfo.InvariantCulture, localize(CountKey(source.Kind)), source.Candidates.Count)
        };
    }

    private static string CountKey(SelectionSourceKind kind)
    {
        return kind switch
        {
            _ when kind == SelectionSourceKind.Commands => "SelectionSourceCommandsFormat",
            _ when kind == SelectionSourceKind.Bookmarks => "SelectionSourceBookmarksFormat",
            _ when kind == SelectionSourceKind.RecentLocations => "SelectionSourceRecentFormat",
            _ => throw new InvalidOperationException("Unknown counted selection source.")
        };
    }
}
