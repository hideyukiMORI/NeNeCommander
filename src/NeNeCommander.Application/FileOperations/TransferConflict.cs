using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Describes one source whose ordinary target already exists.</summary>
public sealed record TransferConflict
{
    private readonly ImmutableList<TransferConflictDecision> _allowedDecisions;

    private TransferConflict(
        FileEntrySnapshot source,
        TransferConflictTarget target,
        FileSystemPath keepBothCandidate)
    {
        Source = source;
        Target = target;
        KeepBothCandidate = keepBothCandidate;
        _allowedDecisions = Decisions(target);
    }

    /// <summary>Gets the original frozen source.</summary>
    public FileEntrySnapshot Source { get; }
    /// <summary>Gets the ordinary target that already exists or is reserved.</summary>
    public FileSystemPath ExistingTarget => Target.Path;
    /// <summary>Gets the original target binding that every resulting choice must retain.</summary>
    public TransferConflictTarget Target { get; }
    /// <summary>Gets the provider-validated alternate target shown to the user.</summary>
    public FileSystemPath KeepBothCandidate { get; }
    /// <summary>Gets the decisions the provider permits for this conflict.</summary>
    public IReadOnlyList<TransferConflictDecision> AllowedDecisions => _allowedDecisions;

    /// <summary>Creates one complete transfer conflict retaining the exact source and target evidence.</summary>
    public static TransferConflict Create(
        FileEntrySnapshot source,
        TransferConflictTarget target,
        FileSystemPath keepBothCandidate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(keepBothCandidate);
        VerifiedEntrySnapshot? original = target.OverwriteEvidence?.Source.Observation.Entry ?? target.MergeEvidence?.Root.Source.Entry;
        return original is not null &&
            (source.Identity != original.Identity || !FileSystemPathIdentityComparer.Instance.Equals(source.Path, original.Path))
            ? throw new ArgumentException("The evidence does not describe the frozen source.", nameof(source))
            : new TransferConflict(source, target, keepBothCandidate);
    }

    private static ImmutableList<TransferConflictDecision> Decisions(TransferConflictTarget target)
    {
        return target.OverwriteEvidence is not null
            ? [TransferConflictDecision.Skip, TransferConflictDecision.KeepBoth, TransferConflictDecision.OverwriteContents, TransferConflictDecision.Cancel]
            : target.MergeEvidence is not null
                ? [TransferConflictDecision.Skip, TransferConflictDecision.KeepBoth, TransferConflictDecision.MergeContents, TransferConflictDecision.Cancel]
                : [TransferConflictDecision.Skip, TransferConflictDecision.KeepBoth, TransferConflictDecision.Cancel];
    }
}
