using System;
using System.Collections.Generic;
using System.Linq;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Presentation.WinUI.Panes;

/// <summary>Ranks direct children and known destinations without mutating the captured pane.</summary>
internal sealed class AddressSuggestions
{
    private const int Limit = 32;
    private readonly List<AddressCandidate> _known = [];
    private readonly List<FileSystemPath> _listed = [];
    private readonly HiddenItemVisibility _visibility;
    private readonly string _origin;

    internal AddressSuggestions(CommanderSnapshot snapshot)
    {
        PaneSide side = snapshot.Panes.ActiveSide;
        PaneContentListed active = (PaneContentListed)snapshot.Panes.Of(side).Content;
        _origin = active.Listing.Location.CanonicalText;
        _visibility = active.State.HiddenItemVisibility;
        Capture(active);
        if (snapshot.Panes.Of(side == PaneSide.Left ? PaneSide.Right : PaneSide.Left).Content is PaneContentListed other)
        {
            Capture(other);
        }
        foreach (NeNeCommander.Application.Bookmarks.BookmarkEntry bookmark in snapshot.Settings.Settings.Bookmarks.Bookmarks)
        {
            _known.Add(new AddressCandidate(bookmark.Path.Value, bookmark.Name.Value));
        }
    }

    private void Capture(PaneContentListed pane)
    {
        FileSystemPath path = pane.Listing.Location;
        _listed.Add(path);
        _known.AddRange(Folders(pane.State.VisibleEntries));
        _known.Add(new AddressCandidate(path, path.CanonicalText));
    }

    private static IEnumerable<AddressCandidate> Folders(IEnumerable<DirectoryEntry> entries)
    {
        return entries.Where(entry => entry.Kind == DirectoryEntryKind.Directory)
            .Select(entry => new AddressCandidate(entry.Path, entry.Name));
    }

    internal AddressRoots? Roots { get; set; }

    internal FileSystemPath? Request(string draft)
    {
        return draft != _origin && ObservationParent(draft) is FileSystemPath parent &&
            !_listed.Contains(parent, FileSystemPathIdentityComparer.Instance) ? parent : null;
    }

    internal static FileSystemPath? ObservationParent(string draft)
    {
        int end = draft.LastIndexOf('\\') + 1;
        return end >= 3 && FileSystemPath.Parse(draft[..end]) is PathParseSuccess { Path: WindowsLocalPath or WslPath } success
            ? success.Path : null;
    }

    internal static bool IsDistributionQuery(string draft)
    {
        string server = draft[..(draft.LastIndexOf('\\') + 1)];
        return server.Equals(@"\\wsl.localhost\", StringComparison.OrdinalIgnoreCase) ||
            server.Equals(@"\\wsl$\", StringComparison.OrdinalIgnoreCase);
    }

    internal IReadOnlyList<AddressCandidate> Match(string draft, DirectoryListing? extra)
    {
        if (draft.Length == 0)
        {
            return Roots?.Rows ?? [];
        }
        string search = draft == _origin && !draft.EndsWith('\\') ? draft + "\\" : draft;
        IEnumerable<AddressCandidate> candidates = Roots is not null && (!draft.Contains('\\') || IsDistributionQuery(draft))
            ? Roots.Rows.Concat(_known) : _known;
        if (extra is not null && FileSystemPathIdentityComparer.Instance.Equals(extra.Location, ObservationParent(draft)))
        {
            candidates = candidates.Concat(Folders(extra.Entries.Where(entry =>
                _visibility == HiddenItemVisibility.Shown || entry.Metadata.Visibility == EntryVisibility.Normal)));
        }
        return Rank(search, candidates);
    }

    internal static IReadOnlyList<AddressCandidate> Rank(string draft, IEnumerable<AddressCandidate> candidates)
    {
        int split = draft.LastIndexOf('\\') + 1;
        string parent = draft[..split];
        string query = draft[split..];
        WslPath? wsl = ObservationParent(draft) as WslPath;
        if (IsDistributionQuery(draft))
        {
            candidates = candidates.Where(item => item.Path is WslPath { LinuxPath.Length: 1 });
            parent = string.Empty;
        }
        return candidates.Select(item => (Item: item, Score: Score(item, parent, query, wsl)))
            .Where(pair => pair.Score >= 0)
            .OrderBy(pair => pair.Score)
            .Select(pair => pair.Item)
            .DistinctBy(item => item.Path, FileSystemPathIdentityComparer.Instance)
            .Take(Limit).ToArray();
    }

    private static int Score(AddressCandidate item, string parent, string query, WslPath? wsl)
    {
        if (wsl is not null)
        {
            return item.Path is WslPath child && FileSystemPathIdentityComparer.Instance.Equals(child.Parent, wsl)
                ? MatchName(child.LinuxPath.AsSpan(child.LinuxPath.LastIndexOf('/') + 1), query, StringComparison.Ordinal) : -1;
        }
        string location = item.Path.CanonicalText;
        StringComparison comparison = item.Comparison;
        if (!location.StartsWith(parent, comparison) || location.Length <= parent.Length)
        {
            return -1;
        }
        ReadOnlySpan<char> relative = location.AsSpan(parent.Length);
        if (parent.Length > 0)
        {
            return relative.Contains('\\') ? -1 : MatchName(relative, query, comparison);
        }
        int name = MatchName(relative[(relative.LastIndexOf('\\') + 1)..], query, comparison);
        return name >= 0 ? name : MatchName(item.Name, query, comparison);
    }

    private static int MatchName(ReadOnlySpan<char> name, string query, StringComparison comparison)
    {
        if (name.StartsWith(query, comparison))
        {
            return name.Length == query.Length ? 0 : 1;
        }
        if (name.Contains(query, comparison))
        {
            return 2;
        }
        int distance = 0;
        foreach (char letter in query)
        {
            int index = name.IndexOf(new ReadOnlySpan<char>(in letter), comparison);
            if (index < 0)
            {
                return -1;
            }
            distance += index;
            name = name[(index + 1)..];
        }
        return 3 + distance;
    }
}
