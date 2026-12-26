using System;
using System.Collections.Generic;
using System.Linq;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Directories;

/// <summary>
/// Represents an immutable, deterministically ordered snapshot of one directory's direct entries.
/// </summary>
public sealed record DirectoryListing
{
    /// <summary>Gets the fixed upper boundary of entries any listing may contain.</summary>
    public const int EntryBoundaryLimit = 10000;

    private readonly DirectoryEntrySnapshot _entries;

    private DirectoryListing(
        FileSystemPath location,
        DirectoryEntrySnapshot entries,
        DirectoryListingCompleteness completeness,
        int unrepresentableEntryCount)
    {
        Location = location;
        _entries = entries;
        Completeness = completeness;
        UnrepresentableEntryCount = unrepresentableEntryCount;
    }

    /// <summary>Gets the validated location that was read.</summary>
    public FileSystemPath Location { get; }

    /// <summary>
    /// Gets the entries ordered by kind with directories first, then by name ignoring case,
    /// then by ordinal name so providers with case-sensitive names remain deterministic.
    /// The owned sequence retains its contents after publication through public collection APIs.
    /// </summary>
    public IReadOnlyList<DirectoryEntry> Entries => _entries;

    /// <summary>Gets whether enumeration read every entry or stopped at its boundary.</summary>
    public DirectoryListingCompleteness Completeness { get; }

    /// <summary>Gets the number of entries the provider reported but the path model rejected.</summary>
    public int UnrepresentableEntryCount { get; }

    /// <summary>
    /// Validates and orders adapter-supplied entries without depending on enumeration order.
    /// </summary>
    /// <param name="location">Validated location that was read.</param>
    /// <param name="entries">Direct entries in any order.</param>
    /// <param name="completeness">Whether enumeration stopped at its boundary.</param>
    /// <param name="unrepresentableEntryCount">Count of provider entries rejected by the path model.</param>
    /// <returns>An accepted listing or a typed rejection.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The unrepresentable count is negative, which is an adapter defect.</exception>
    public static DirectoryListingCreation Create(
        FileSystemPath location,
        IReadOnlyList<DirectoryEntry> entries,
        DirectoryListingCompleteness completeness,
        int unrepresentableEntryCount)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(completeness);
        ArgumentOutOfRangeException.ThrowIfNegative(unrepresentableEntryCount);

        int reported = entries.Count;
        if (reported > EntryBoundaryLimit)
        {
            return new DirectoryListingRejected(DirectoryListingFailureKind.TooManyEntries);
        }

        // The bounded count is a capacity hint. Order only references checked in this single pass.
        Dictionary<FileSystemPath, DirectoryEntry> captured = new(Math.Max(0, reported), FileSystemPathIdentityComparer.Instance);
        DirectoryListingFailureKind? failure = CaptureEntries(entries, captured);
        if (failure is not null)
        {
            return new DirectoryListingRejected(failure);
        }

        DirectoryEntrySnapshot ordered = DirectoryEntrySnapshot.Create(captured.Values
            .OrderBy(entry => entry.Kind == DirectoryEntryKind.Directory ? 0 : 1)
            .ThenBy(entry => entry.Name, StringComparer.OrdinalIgnoreCase)
            .ThenBy(entry => entry.Name, StringComparer.Ordinal));
        return new DirectoryListingAccepted(
            new DirectoryListing(location, ordered, completeness, unrepresentableEntryCount));
    }

    private static DirectoryListingFailureKind? CaptureEntries(
        IReadOnlyList<DirectoryEntry> entries,
        Dictionary<FileSystemPath, DirectoryEntry> captured)
    {
        foreach (DirectoryEntry entry in entries)
        {
            if (captured.Count == EntryBoundaryLimit)
            {
                return DirectoryListingFailureKind.TooManyEntries;
            }
            if (entry is null)
            {
                return DirectoryListingFailureKind.NullEntry;
            }
            if (!captured.TryAdd(entry.Path, entry))
            {
                return DirectoryListingFailureKind.DuplicateEntry;
            }
        }
        return null;
    }
}
