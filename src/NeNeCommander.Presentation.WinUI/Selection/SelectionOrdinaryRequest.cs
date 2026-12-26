using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

// A fresh-dispatch guard while workers drain; no action may use a changed captured context.
internal sealed class SelectionOrdinaryRequest
{
    private readonly CommanderSnapshot _snapshot;

    internal SelectionOrdinaryRequest(CommanderSnapshot snapshot)
    {
        _snapshot = snapshot;
    }

    internal bool Cancelled { get; set; }

    internal bool Retains(CommanderSnapshot current)
    {
        return current.Panes.ActiveSide == _snapshot.Panes.ActiveSide &&
            ReferenceEquals(current.Panes.Left, _snapshot.Panes.Left) && ReferenceEquals(current.Panes.Right, _snapshot.Panes.Right) &&
            ReferenceEquals(current.Settings.Settings, _snapshot.Settings.Settings) &&
            ReferenceEquals(current.Settings.Editor, _snapshot.Settings.Editor) &&
            ReferenceEquals(current.Settings.BookmarksEditor, _snapshot.Settings.BookmarksEditor) &&
            ReferenceEquals(current.Scopes.Selection, _snapshot.Scopes.Selection) &&
            ReferenceEquals(current.Scopes.AddressEditor, _snapshot.Scopes.AddressEditor) &&
            ReferenceEquals(current.Scopes.NameFilter, _snapshot.Scopes.NameFilter) &&
            ReferenceEquals(current.Scopes.Locations, _snapshot.Scopes.Locations) &&
            ReferenceEquals(current.Scopes.WindowAdjustment, _snapshot.Scopes.WindowAdjustment) &&
            ReferenceEquals(current.Scopes.KeyboardHelp, _snapshot.Scopes.KeyboardHelp);
    }
}
