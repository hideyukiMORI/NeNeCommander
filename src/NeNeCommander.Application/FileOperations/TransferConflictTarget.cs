using System;
using NeNeCommander.Application.Directories;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Owns one disclosed target observation and at most one qualified transfer capability.</summary>
public sealed record TransferConflictTarget
{
    private TransferConflictTarget(FileSystemPath path, TransferOverwriteCapability overwrite,
        TransferDirectoryMergeEvidence? mergeEvidence, TransferDirectoryEntry? observedTarget)
    {
        Path = path;
        Overwrite = overwrite;
        MergeEvidence = mergeEvidence;
        ObservedTarget = observedTarget;
    }

    /// <summary>Gets the ordinary target path, which may also be only a batch reservation.</summary>
    public FileSystemPath Path { get; }
    /// <summary>Gets the sole original overwrite capability or explicit refusal.</summary>
    public TransferOverwriteCapability Overwrite { get; }
    /// <summary>Gets the qualified overwrite observation, or absence when unavailable.</summary>
    public TransferOverwriteEvidence? OverwriteEvidence => (Overwrite as TransferOverwriteCapability.QualifiedOverwrite)?.Evidence;
    /// <summary>Gets the complete original directory-merge binding, or absence when merge is unavailable.</summary>
    public TransferDirectoryMergeEvidence? MergeEvidence { get; }
    /// <summary>Gets the exact disclosed target; absence means no observed object, such as a reservation-only conflict.</summary>
    public TransferDirectoryEntry? ObservedTarget { get; }

    /// <summary>Validates one exact target and mutually exclusive capability evidence; qualified observations cannot disagree.</summary>
    public static TransferConflictTarget Create(FileSystemPath path, TransferOverwriteCapability overwrite,
        TransferDirectoryMergeEvidence? mergeEvidence, TransferDirectoryEntry? observedTarget = null)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(overwrite);
        if (mergeEvidence is not null &&
            (overwrite is not TransferOverwriteCapability.UnavailableOverwrite refusal ||
                refusal.Reason != TransferOverwriteUnavailableReason.Folder))
        {
            throw new ArgumentException("Directory merge requires the observed folder refusal for file overwrite.", nameof(overwrite));
        }
        TransferDirectoryEntry? qualified = QualifiedObservation(overwrite, mergeEvidence);
        TransferDirectoryEntry? observed = observedTarget ?? qualified;
        return (observed is not null && !FileSystemPathIdentityComparer.Instance.Equals(path, observed.Entry.Path)) ||
            (qualified is not null && observed != qualified)
            ? throw new ArgumentException("The disclosed target and its capability must describe the same exact observation.", nameof(observedTarget))
            : new TransferConflictTarget(path, overwrite, mergeEvidence, observed);
    }

    private static TransferDirectoryEntry? QualifiedObservation(
        TransferOverwriteCapability overwrite, TransferDirectoryMergeEvidence? mergeEvidence)
    {
        return overwrite is TransferOverwriteCapability.QualifiedOverwrite qualified
            ? TransferDirectoryEntry.Create(qualified.Evidence.Target.Observation.Entry, DirectoryEntryKind.File)
            : mergeEvidence is null ? null : TransferDirectoryEntry.Create(mergeEvidence.Root.Target.Entry, DirectoryEntryKind.Directory);
    }
}
