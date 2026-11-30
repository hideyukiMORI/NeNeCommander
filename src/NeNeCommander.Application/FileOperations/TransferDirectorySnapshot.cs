using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Owns one directory observation and its exact directly observed child membership.</summary>
public sealed record TransferDirectorySnapshot
{
    private TransferDirectorySnapshot(VerifiedEntrySnapshot entry, ImmutableList<TransferDirectoryEntry> children)
    {
        Entry = entry;
        Children = children;
    }

    /// <summary>Gets the directory's original provider observation.</summary>
    public VerifiedEntrySnapshot Entry { get; }
    /// <summary>Gets the complete direct membership captured by the provider.</summary>
    public IReadOnlyList<TransferDirectoryEntry> Children { get; }

    /// <summary>Snapshots and validates each direct child once before publishing the membership.</summary>
    public static TransferDirectorySnapshot Create(
        VerifiedEntrySnapshot entry,
        IReadOnlyList<TransferDirectoryEntry> children)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(children);
        ImmutableList<TransferDirectoryEntry> snapshot = [.. children];
        HashSet<FileSystemPath> names = new(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectoryEntry child in snapshot)
        {
            ArgumentNullException.ThrowIfNull(child);
            if (child.Entry.Path.Parent is not FileSystemPath parent ||
                !FileSystemPathIdentityComparer.Instance.Equals(parent, entry.Path) ||
                !names.Add(child.Entry.Path))
            {
                throw new ArgumentException("Directory membership requires distinct exact direct children.", nameof(children));
            }
        }
        return new TransferDirectorySnapshot(entry, snapshot);
    }
}
