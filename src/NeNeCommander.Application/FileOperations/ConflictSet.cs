using System.Collections.Generic;
using System.Collections.Immutable;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Contains every unresolved collision found by complete-batch preflight.</summary>
public sealed record ConflictSet : TransferPreflightOutcome
{
    private protected override void RestrictDerivation()
    {
    }

    internal ConflictSet(ImmutableList<TransferConflict> conflicts, ImmutableList<TransferSourceTree> sourceTrees)
    {
        Conflicts = conflicts;
        SourceTrees = sourceTrees;
    }

    /// <summary>Gets the ordered unresolved conflicts.</summary>
    public IReadOnlyList<TransferConflict> Conflicts { get; }
    /// <summary>Gets owned complete original source trees, including unconflicted selected roots observed before the first question.</summary>
    public IReadOnlyList<TransferSourceTree> SourceTrees { get; }
    /// <inheritdoc />
    public override FileOperationFailureKind Failure => FileOperationFailureKind.Conflict;
}
