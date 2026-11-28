using System;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>
/// Freezes provider identity and the requested deletion observation for one preflighted source entry.
/// </summary>
public sealed record FileEntrySnapshot
{
    private readonly FileEntryTransfer _transfer;

    private FileEntrySnapshot(
        FileSystemPath path,
        FileIdentity identity,
        DeletionCapability deletionCapability,
        FileEntryTransfer transfer)
    {
        Path = path;
        Identity = identity;
        DeletionCapability = deletionCapability;
        _transfer = transfer;
    }

    /// <summary>Gets the source path captured during preflight.</summary>
    public FileSystemPath Path { get; }

    /// <summary>Gets the provider identity captured during preflight.</summary>
    public FileIdentity Identity { get; }

    /// <summary>Gets the provider-reported deletion capability or its explicit unrequested state.</summary>
    public DeletionCapability DeletionCapability { get; }

    /// <summary>Gets the exact preflighted transfer target, or absence before transfer preflight.</summary>
    public FileSystemPath? TransferTarget => _transfer.Target;

    /// <summary>Gets the operation-scoped conflict choice applied during resumed preflight.</summary>
    public TransferConflictChoice? ConflictChoice => _transfer.Choice;

    /// <summary>Gets original directory work, or absence for an ordinary source without frozen descendants.</summary>
    public TransferDirectoryWork? DirectoryWork => _transfer.DirectoryWork;

    /// <summary>
    /// Creates an immutable preflight snapshot from validated components.
    /// </summary>
    /// <param name="path">Validated source path.</param>
    /// <param name="identity">Validated provider identity.</param>
    /// <param name="deletionCapability">Provider delete capability.</param>
    /// <returns>A complete immutable snapshot.</returns>
    public static FileEntrySnapshot Create(
        FileSystemPath path,
        FileIdentity identity,
        DeletionCapability deletionCapability)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(deletionCapability);
        return new FileEntrySnapshot(path, identity, deletionCapability, FileEntryTransfer.Create(null, null, null));
    }

    internal FileEntrySnapshot WithTransferTarget(FileSystemPath target)
    {
        ArgumentNullException.ThrowIfNull(target);
        return new FileEntrySnapshot(Path, Identity, DeletionCapability, FileEntryTransfer.Create(target, ConflictChoice, DirectoryWork));
    }

    internal FileEntrySnapshot WithDirectoryWork(TransferDirectoryWork directoryWork)
    {
        ArgumentNullException.ThrowIfNull(directoryWork);
        VerifiedEntrySnapshot root = directoryWork.Source.Root.Entry;
        return Identity != root.Identity || !FileSystemPathIdentityComparer.Instance.Equals(Path, root.Path)
            ? throw new ArgumentException("Directory work must retain this original source root.", nameof(directoryWork))
            : new FileEntrySnapshot(Path, Identity, DeletionCapability, FileEntryTransfer.Create(TransferTarget, ConflictChoice, directoryWork));
    }

    internal FileEntrySnapshot WithConflictChoice(TransferConflictChoice? choice)
    {
        return new FileEntrySnapshot(Path, Identity, DeletionCapability, FileEntryTransfer.Create(TransferTarget, choice, DirectoryWork));
    }
}
