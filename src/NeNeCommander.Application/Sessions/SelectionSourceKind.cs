namespace NeNeCommander.Application.Sessions;
/// <summary>The closed sources that share one selection owner.</summary>
public abstract record SelectionSourceKind
{
    private protected abstract void RestrictDerivation();
    private protected SelectionSourceKind() { }
    /// <summary>Gets the current visible pane entries source.</summary>
    public static SelectionSourceKind VisibleItems { get; } = new Items();
    /// <summary>Gets the existing canonical command catalog source.</summary>
    public static SelectionSourceKind Commands { get; } = new CommandsCase();
    /// <summary>Gets configured bookmarks in their stored order.</summary>
    public static SelectionSourceKind Bookmarks { get; } = new BookmarksCase();
    /// <summary>Gets reverse chronological visits, preserving duplicate paths as distinct candidates.</summary>
    public static SelectionSourceKind RecentLocations { get; } = new RecentCase();
    /// <summary>Gets the explicit bounded descendant name search.</summary>
    public static SelectionSourceKind Descendants { get; } = new DescendantCase();
    private sealed record DescendantCase : SelectionSourceKind { private protected override void RestrictDerivation() { } }
    private sealed record Items : SelectionSourceKind { private protected override void RestrictDerivation() { } }
    private sealed record CommandsCase : SelectionSourceKind { private protected override void RestrictDerivation() { } }
    private sealed record BookmarksCase : SelectionSourceKind { private protected override void RestrictDerivation() { } }
    private sealed record RecentCase : SelectionSourceKind { private protected override void RestrictDerivation() { } }
}
