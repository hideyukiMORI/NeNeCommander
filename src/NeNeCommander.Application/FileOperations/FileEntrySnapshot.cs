using System;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>
/// Freezes provider identity and the requested deletion observation for one preflighted source entry.
/// </summary>
public sealed record FileEntrySnapshot
{
    private readonly FileEntryTransfer _transfer;
    private readonly IdentityObservation _identity;

    private FileEntrySnapshot(
        FileSystemPath path,
        IdentityObservation identity,
        DeletionCapability deletionCapability,
        FileEntryTransfer transfer)
    {
        Path = path;
        _identity = identity;
        DeletionCapability = deletionCapability;
        _transfer = transfer;
    }

    /// <summary>Gets the source path captured during preflight.</summary>
    public FileSystemPath Path { get; }

    /// <summary>Gets the provider identity captured during preflight.</summary>
    public FileIdentity Identity => _identity.Full;

    /// <summary>Gets the stable object observed with the original full identity, or absence when the provider supplies no stable observation.</summary>
    public FileObjectIdentity? ObjectIdentity => _identity.Object;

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
    /// <param name="objectIdentity">Stable object observed together with the full identity, or absence for a provider without that observation.</param>
    /// <returns>A complete immutable snapshot.</returns>
    public static FileEntrySnapshot Create(
        FileSystemPath path,
        FileIdentity identity,
        DeletionCapability deletionCapability,
        FileObjectIdentity? objectIdentity = null)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(identity);
        ArgumentNullException.ThrowIfNull(deletionCapability);
        return new FileEntrySnapshot(path, new IdentityObservation(identity, objectIdentity), deletionCapability, FileEntryTransfer.Create(null, null, null));
    }

    /// <summary>Gets reservations for the complete admitted transfer batch, or absence before execution admission.</summary>
    public TransferArtifactReservations? TransferReservations => _transfer.Reservations;

    internal FileEntrySnapshot WithTransferReservations(TransferArtifactReservations reservations)
    {
        ArgumentNullException.ThrowIfNull(reservations);
        return new FileEntrySnapshot(Path, _identity, DeletionCapability,
            FileEntryTransfer.Create(TransferTarget, ConflictChoice, DirectoryWork, reservations));
    }

    internal FileEntrySnapshot WithTransferTarget(FileSystemPath target)
    {
        ArgumentNullException.ThrowIfNull(target);
        return new FileEntrySnapshot(Path, _identity, DeletionCapability, FileEntryTransfer.Create(target, ConflictChoice, DirectoryWork, TransferReservations));
    }

    internal FileEntrySnapshot WithDirectoryWork(TransferDirectoryWork directoryWork)
    {
        ArgumentNullException.ThrowIfNull(directoryWork);
        VerifiedEntrySnapshot root = directoryWork.Source.Root.Entry;
        return !MatchesObservation(root)
            ? throw new ArgumentException("Directory work must retain this original source root.", nameof(directoryWork))
            : new FileEntrySnapshot(Path, _identity, DeletionCapability, FileEntryTransfer.Create(TransferTarget, ConflictChoice, directoryWork, TransferReservations));
    }

    internal FileEntrySnapshot WithConflictChoice(TransferConflictChoice? choice)
    {
        return new FileEntrySnapshot(Path, _identity, DeletionCapability, FileEntryTransfer.Create(TransferTarget, choice, DirectoryWork, TransferReservations));
    }
    /// <summary>Matches the original path and full identity, requiring the original stable object whenever inspection supplied it.</summary>
    public bool MatchesObservation(VerifiedEntrySnapshot observation)
    {
        ArgumentNullException.ThrowIfNull(observation);
        return Identity == observation.Identity && FileSystemPathIdentityComparer.Instance.Equals(Path, observation.Path) &&
            (ObjectIdentity is null || ObjectIdentity == observation.ObjectIdentity);
    }

    private sealed record IdentityObservation
    {
        internal IdentityObservation(FileIdentity full, FileObjectIdentity? objectIdentity)
        {
            Full = full;
            Object = objectIdentity;
        }

        internal FileIdentity Full { get; }
        internal FileObjectIdentity? Object { get; }
    }
}
