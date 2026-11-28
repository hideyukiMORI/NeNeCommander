using System;
using NeNeCommander.Application.Directories;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Pairs one directly observed transfer child with its provider-reported non-link kind.</summary>
public sealed record TransferDirectoryEntry
{
    private TransferDirectoryEntry(VerifiedEntrySnapshot entry, DirectoryEntryKind kind)
    {
        Entry = entry;
        Kind = kind;
    }

    /// <summary>Gets the original full and object identities at the exact child path.</summary>
    public VerifiedEntrySnapshot Entry { get; }
    /// <summary>Gets the observed file or directory kind; native admission still belongs to the provider.</summary>
    public DirectoryEntryKind Kind { get; }

    /// <summary>Creates one complete direct-child observation without inferring native capability.</summary>
    public static TransferDirectoryEntry Create(VerifiedEntrySnapshot entry, DirectoryEntryKind kind)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(kind);
        return new TransferDirectoryEntry(entry, kind);
    }
}
