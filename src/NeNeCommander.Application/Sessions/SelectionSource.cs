using System;
using System.Collections.Generic;
using System.Linq;
using NeNeCommander.Application.Commands;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Settings;
using NeNeCommander.Application.Search;
namespace NeNeCommander.Application.Sessions;
/// <summary>Source capture with one immutable candidate snapshot; exact pane, settings and history identities qualify later use.</summary>
public sealed class SelectionSource
{
    private readonly UserSettings _settings;
    private readonly PaneNavigationHistory _history;
    private readonly IReadOnlyList<CommandCandidate> _commands;
    private SelectionSource(DualPaneSnapshot panes, UserSettings settings, SelectionSourceKind kind)
    {
        Left = panes.Left; Right = panes.Right; Side = panes.ActiveSide; Kind = kind; _settings = settings;
        PaneState state = ((PaneContentListed)panes.Of(Side).Content).State;
        IsWsl = state.Location is NeNeCommander.Domain.Paths.WslPath;
        _history = state.NavigationHistory;
        _commands = kind == SelectionSourceKind.Commands ? CommandCatalog.Capture(panes, CommandSurface.Palette) : Array.Empty<CommandCandidate>();
        IEnumerable<SelectionCandidate> rows = kind switch
        {
            _ when kind == SelectionSourceKind.Descendants => Array.Empty<SelectionCandidate>(),
            _ when kind == SelectionSourceKind.VisibleItems => state.VisibleEntries.Select((entry, index) => (SelectionCandidate)PaneSelectionCandidate.Create(index, entry)),
            _ when kind == SelectionSourceKind.Commands => _commands.Select((command, index) => (SelectionCandidate)CommandSelectionCandidate.Create(index, command)),
            _ when kind == SelectionSourceKind.Bookmarks => settings.Bookmarks.Bookmarks.Select((entry, index) => (SelectionCandidate)BookmarkSelectionCandidate.Create(index, entry)),
            _ when kind == SelectionSourceKind.RecentLocations => _history.Locations.Select((path, index) => (path, index)).Reverse().Select((visit, index) => (SelectionCandidate)HistorySelectionCandidate.Create(index, visit.index, visit.path)),
            _ => throw new InvalidOperationException("Unknown source kind"),
        };
        Candidates = SelectionCandidates.Capture(rows);
    }
    internal static SelectionSource Capture(DualPaneSnapshot panes, UserSettings settings, SelectionSourceKind kind)
    {
        return new(panes, settings, kind);
    }

    /// <summary>Gets the exact left pane snapshot retained at capture.</summary>
    public PaneSnapshot Left { get; }
    /// <summary>Gets the exact right pane snapshot retained at capture.</summary>
    public PaneSnapshot Right { get; }
    /// <summary>Gets the active pane at capture; a later side switch invalidates the source.</summary>
    public PaneSide Side { get; }
    /// <summary>Gets whether the captured pane belongs to WSL.</summary>
    public bool IsWsl { get; }
    /// <summary>Gets the source kind used for candidate capture and revalidation.</summary>
    public SelectionSourceKind Kind { get; }
    /// <summary>Gets the owned source-order candidate references.</summary>
    public SelectionCandidates Candidates => _listing?.Candidates ?? Window?.Rows.Candidates ?? field;
    private volatile DescendantListing? _listing;
    internal SelectionResultStatus? TraversalStatus => _listing?.Status;
    internal DescendantWindow? Window { get; private set; }
    internal void UpdateWindow(DescendantWindow window)
    {
        Window = window;
    }
    internal void ResetWindow()
    {
        Window = null;
        _listing = null;
    }
    internal void AcceptListing(DescendantListing listing, DescendantWindow? final = null)
    {
        if (Kind != SelectionSourceKind.Descendants || _listing is not null)
        {
            throw new InvalidOperationException("Only a pending descendant source accepts a listing.");
        }
        Window = final;
        _listing = listing;
    }
    internal bool Retains(DualPaneSnapshot panes, UserSettings settings, InteractionOwnership ownership)
    {
        return ownership == InteractionOwnership.ScopeOwnsInput && panes.CanInteractWithPanes &&
            panes.ActiveSide == Side && ReferenceEquals(Left, panes.Left) && ReferenceEquals(Right, panes.Right) &&
            (Kind != SelectionSourceKind.Bookmarks || ReferenceEquals(_settings, settings)) &&
            (Kind != SelectionSourceKind.RecentLocations ||
                ReferenceEquals(_history, ((PaneContentListed)panes.Of(Side).Content).State.NavigationHistory));
    }
    internal bool Contains(SelectionCandidate row)
    {
        return row.Ordinal >= 0 && row.Ordinal < Candidates.Count &&
        ReferenceEquals(Candidates[row.Ordinal], row);
    }

    internal bool Available(SelectionCandidate row, DualPaneSnapshot panes, UserSettings settings)
    {
        return Contains(row) && row switch
        {
            DescendantSelectionCandidate => Kind == SelectionSourceKind.Descendants,
            PaneSelectionCandidate item => ((PaneContentListed)panes.Of(Side).Content).State.VisibleEntries.Any(entry => ReferenceEquals(entry, item.Entry)),
            CommandSelectionCandidate command => SelectionSession.AdmitCommand(_commands, command.Command.Intent) is not null &&
                SelectionSession.AdmitCommand(CommandCatalog.Capture(panes, CommandSurface.Palette), command.Command.Intent) is not null,
            BookmarkSelectionCandidate bookmark => ReferenceEquals(settings.Bookmarks.Find(bookmark.Key), bookmark.Entry),
            HistorySelectionCandidate history => history.VisitIndex >= 0 && history.VisitIndex < _history.Locations.Count &&
                ReferenceEquals(_history.Locations[history.VisitIndex], history.Path),
            _ => false,
        };
    }
}
