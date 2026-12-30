using System;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Directories;

/// <summary>
/// Represents one immutable, provider-neutral request to read the direct entries of a location.
/// </summary>
public abstract record DirectoryReadRequest
{
    private protected abstract void RestrictDerivation();

    internal DirectoryReadRequest(FileSystemPath location, int entryBoundary)
    {
        Location = location;
        EntryBoundary = entryBoundary;
    }

    /// <summary>Gets the validated location to read.</summary>
    public FileSystemPath Location { get; }

    /// <summary>
    /// Gets the positive number of entries after which an adapter must stop enumerating
    /// and report a bounded listing.
    /// </summary>
    public int EntryBoundary { get; }

    /// <summary>
    /// Creates a validated read request.
    /// </summary>
    /// <param name="location">Validated location to read.</param>
    /// <param name="entryBoundary">Entry boundary between one and <see cref="DirectoryListing.EntryBoundaryLimit"/>.</param>
    /// <returns>An accepted request or a typed rejection.</returns>
    public static DirectoryReadRequestCreation Create(FileSystemPath location, int entryBoundary)
    {
        ArgumentNullException.ThrowIfNull(location);
        return IsValidEntryBoundary(entryBoundary)
            ? new DirectoryReadRequestAccepted(new LocationRequest(location, entryBoundary))
            : new DirectoryReadRequestRejected();
    }

    /// <summary>Requires a direct listing of the selected descendant's own parent under the captured identities.</summary>
    public static DirectoryReadRequestCreation Create(DescendantEntry entry, int entryBoundary)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return IsValidEntryBoundary(entryBoundary) && entry.Path.Parent is WindowsLocalPath parent
            ? new DirectoryReadRequestAccepted(new DescendantParentReadRequest(parent, entryBoundary, entry))
            : new DirectoryReadRequestRejected();
    }

    private sealed record LocationRequest : DirectoryReadRequest
    {
        private protected override void RestrictDerivation() { }

        internal LocationRequest(FileSystemPath location, int entryBoundary) : base(location, entryBoundary) { }
    }

    internal static bool IsValidEntryBoundary(int entryBoundary)
    {
        return entryBoundary is >= 1 and <= DirectoryListing.EntryBoundaryLimit;
    }
}
