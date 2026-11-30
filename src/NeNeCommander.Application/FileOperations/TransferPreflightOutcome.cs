using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Represents the closed result of complete-batch transfer preflight.</summary>
public abstract record TransferPreflightOutcome
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    private protected TransferPreflightOutcome()
    {
    }

    /// <summary>Gets the normalized rejection, or absence for a successful plan.</summary>
    public abstract FileOperationFailureKind? Failure { get; }

    /// <summary>Creates a successful exact transfer plan.</summary>
    public static TransferPreflightOutcome Succeeded(IReadOnlyList<TransferPlanEntry> plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ImmutableList<TransferPlanEntry> snapshot = [.. plan];
        foreach (TransferPlanEntry entry in snapshot)
        {
            ArgumentNullException.ThrowIfNull(entry);
        }
        return new TransferPreflightSucceeded(snapshot);
    }

    /// <summary>Creates a fail-closed preflight rejection.</summary>
    public static TransferPreflightOutcome Rejected(FileOperationFailureKind failure)
    {
        ArgumentNullException.ThrowIfNull(failure);
        return new TransferPreflightRejected(failure);
    }

    /// <summary>Creates a non-mutating conflict set.</summary>
    public static TransferPreflightOutcome Conflicted(IReadOnlyList<TransferConflict> conflicts, IReadOnlyList<TransferSourceTree>? sourceTrees = null)
    {
        ArgumentNullException.ThrowIfNull(conflicts);
        ImmutableList<TransferConflict> snapshot = [.. conflicts];
        foreach (TransferConflict conflict in snapshot)
        {
            ArgumentNullException.ThrowIfNull(conflict);
        }
        _ = snapshot.Count > 0
            ? snapshot
            : throw new ArgumentException("A conflict set requires at least one conflict.", nameof(conflicts));
        return new ConflictSet(snapshot, TransferConflictSourceTrees.Snapshot(snapshot, sourceTrees));
    }
}
