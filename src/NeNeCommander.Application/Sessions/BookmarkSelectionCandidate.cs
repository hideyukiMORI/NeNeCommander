using NeNeCommander.Application.Bookmarks;

namespace NeNeCommander.Application.Sessions;

/// <summary>One configured bookmark, qualified by its original entry and category/name key.</summary>
public sealed record BookmarkSelectionCandidate : SelectionCandidate
{
    private BookmarkSelectionCandidate(int ordinal, BookmarkEntry entry) : base(ordinal)
    {
        Entry = entry;
        Key = new BookmarkKey(entry.Category, entry.Name);
    }

    /// <summary>Gets the exact immutable entry captured from the owning source.</summary>
    public BookmarkEntry Entry { get; }

    /// <summary>Gets the exact category/name key used for fresh bookmark lookup.</summary>
    public BookmarkKey Key { get; }

    internal static BookmarkSelectionCandidate Create(int ordinal, BookmarkEntry entry)
    {
        return new BookmarkSelectionCandidate(ordinal, entry);
    }

    private protected override void RestrictDerivation()
    {
    }
}
