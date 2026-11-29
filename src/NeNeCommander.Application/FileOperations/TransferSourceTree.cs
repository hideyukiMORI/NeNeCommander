using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using NeNeCommander.Application.Directories;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Freezes a complete source directory tree without recursing or refreshing any child observation.</summary>
public sealed record TransferSourceTree
{
    private readonly ImmutableDictionary<FileSystemPath, TransferDirectoryEntry> _entries;
    private readonly ImmutableDictionary<FileSystemPath, TransferDirectorySnapshot> _directories;

    private TransferSourceTree(
        ImmutableList<TransferDirectorySnapshot> directories,
        ImmutableDictionary<FileSystemPath, TransferDirectoryEntry> entries,
        ImmutableDictionary<FileSystemPath, TransferDirectorySnapshot> directoryIndex)
    {
        Directories = directories;
        _entries = entries;
        _directories = directoryIndex;
    }

    /// <summary>Gets the first captured directory, which is the source root.</summary>
    public TransferDirectorySnapshot Root => Directories[0];
    /// <summary>Gets the original complete directory snapshots, with the root first.</summary>
    public IReadOnlyList<TransferDirectorySnapshot> Directories { get; }
    /// <summary>Gets the number of distinct observed entries, including the root.</summary>
    public int EntryCount => _entries.Count;

    /// <summary>Finds an original source entry by provider-aware path identity.</summary>
    public TransferDirectoryEntry? Find(FileSystemPath path)
    {
        ArgumentNullException.ThrowIfNull(path);
        return _entries.TryGetValue(path, out TransferDirectoryEntry? entry) ? entry : null;
    }

    /// <summary>Finds an original complete directory observation, without reading the filesystem.</summary>
    public TransferDirectorySnapshot? FindDirectory(FileSystemPath path)
    {
        ArgumentNullException.ThrowIfNull(path);
        return _directories.TryGetValue(path, out TransferDirectorySnapshot? directory) ? directory : null;
    }

    /// <summary>Indexes complete membership for an already admitted directory node; absent paths still fail.</summary>
    internal TransferDirectorySnapshot DirectoryAt(FileSystemPath path)
    {
        return _directories[path];
    }

    /// <summary>Owns the snapshots and rejects missing, foreign, duplicated or contradictory descendants.</summary>
    public static TransferSourceTree Create(IReadOnlyList<TransferDirectorySnapshot> directories)
    {
        ArgumentNullException.ThrowIfNull(directories);
        ImmutableList<TransferDirectorySnapshot> snapshot = [.. directories];
        if (snapshot.Count == 0)
        {
            throw new ArgumentException("A source tree requires its root directory.", nameof(directories));
        }
        Dictionary<FileSystemPath, TransferDirectorySnapshot> directoryIndex = IndexDirectories(snapshot);
        Dictionary<FileSystemPath, TransferDirectoryEntry> entries = IndexEntries(snapshot);
        ValidateCoverage(snapshot, entries, directoryIndex);
        return new TransferSourceTree(snapshot,
            entries.ToImmutableDictionary(FileSystemPathIdentityComparer.Instance),
            directoryIndex.ToImmutableDictionary(FileSystemPathIdentityComparer.Instance));
    }

    private static Dictionary<FileSystemPath, TransferDirectorySnapshot> IndexDirectories(
        ImmutableList<TransferDirectorySnapshot> directories)
    {
        Dictionary<FileSystemPath, TransferDirectorySnapshot> index = new(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectorySnapshot directory in directories)
        {
            ArgumentNullException.ThrowIfNull(directory);
            if (!index.TryAdd(directory.Entry.Path, directory))
            {
                throw new ArgumentException("A source directory has exactly one original snapshot.", nameof(directories));
            }
        }
        return index;
    }

    private static Dictionary<FileSystemPath, TransferDirectoryEntry> IndexEntries(
        ImmutableList<TransferDirectorySnapshot> directories)
    {
        Dictionary<FileSystemPath, TransferDirectoryEntry> entries = new(FileSystemPathIdentityComparer.Instance)
        {
            [directories[0].Entry.Path] = TransferDirectoryEntry.Create(directories[0].Entry, DirectoryEntryKind.Directory),
        };
        foreach (TransferDirectorySnapshot directory in directories)
        {
            foreach (TransferDirectoryEntry child in directory.Children)
            {
                entries.Add(child.Entry.Path, child);
            }
        }
        return entries;
    }

    private static void ValidateCoverage(
        ImmutableList<TransferDirectorySnapshot> directories,
        Dictionary<FileSystemPath, TransferDirectoryEntry> entries,
        Dictionary<FileSystemPath, TransferDirectorySnapshot> directoryIndex)
    {
        foreach (TransferDirectorySnapshot directory in directories)
        {
            if (!entries.TryGetValue(directory.Entry.Path, out TransferDirectoryEntry? original) ||
                original.Kind != DirectoryEntryKind.Directory || original.Entry.Identity != directory.Entry.Identity ||
                original.Entry.ObjectIdentity != directory.Entry.ObjectIdentity)
            {
                throw new ArgumentException("Every source directory must match its recorded parent membership.", nameof(directories));
            }
        }
        foreach (TransferDirectoryEntry entry in entries.Values)
        {
            if (entry.Kind == DirectoryEntryKind.Directory && !directoryIndex.ContainsKey(entry.Entry.Path))
            {
                throw new ArgumentException("Every source directory requires its complete original membership.", nameof(directories));
            }
        }
    }
}
