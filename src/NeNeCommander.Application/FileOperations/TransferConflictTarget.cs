using System;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Owns one conflict's original target binding and at most one qualified transfer capability.</summary>
public sealed record TransferConflictTarget
{
    private TransferConflictTarget(
        FileSystemPath path,
        TransferOverwriteCapability overwrite,
        TransferDirectoryMergeEvidence? mergeEvidence)
    {
        Path = path;
        Overwrite = overwrite;
        MergeEvidence = mergeEvidence;
    }

    /// <summary>Gets the original ordinary target path, which may also be only a batch reservation.</summary>
    public FileSystemPath Path { get; }
    /// <summary>Gets the sole original overwrite capability or explicit refusal.</summary>
    public TransferOverwriteCapability Overwrite { get; }
    /// <summary>Gets the qualified overwrite observation, or absence when unavailable.</summary>
    public TransferOverwriteEvidence? OverwriteEvidence => (Overwrite as TransferOverwriteCapability.QualifiedOverwrite)?.Evidence;
    /// <summary>Gets the complete original directory-merge binding, or absence when merge is unavailable.</summary>
    public TransferDirectoryMergeEvidence? MergeEvidence { get; }

    /// <summary>Validates one exact target and mutually exclusive file-overwrite or directory-merge evidence.</summary>
    public static TransferConflictTarget Create(
        FileSystemPath path,
        TransferOverwriteCapability overwrite,
        TransferDirectoryMergeEvidence? mergeEvidence)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(overwrite);
        if (mergeEvidence is not null &&
            (overwrite is not TransferOverwriteCapability.UnavailableOverwrite refusal ||
                refusal.Reason != TransferOverwriteUnavailableReason.Folder))
        {
            throw new ArgumentException("Directory merge requires the observed folder refusal for file overwrite.", nameof(overwrite));
        }
        VerifiedEntrySnapshot? original = (overwrite as TransferOverwriteCapability.QualifiedOverwrite)?.Evidence.Target.Observation.Entry ??
            mergeEvidence?.Root.Target.Entry;
        return original is not null && !FileSystemPathIdentityComparer.Instance.Equals(path, original.Path)
            ? throw new ArgumentException("The evidence does not describe the original conflict target.", nameof(path))
            : new TransferConflictTarget(path, overwrite, mergeEvidence);
    }
}
