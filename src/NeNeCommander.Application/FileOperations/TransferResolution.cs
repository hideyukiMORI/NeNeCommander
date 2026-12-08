using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Holds the immutable, operation-scoped conflict choices already made.</summary>
public sealed record TransferResolution
{
    private readonly ImmutableList<TransferConflictChoice> _choices;
    private readonly ImmutableDictionary<FileSystemPath, TransferConflictChoice> _bySource;

    private TransferResolution(ImmutableList<TransferConflictChoice> choices)
    {
        _choices = choices;
        ImmutableDictionary<FileSystemPath, TransferConflictChoice>.Builder bySource =
            ImmutableDictionary.CreateBuilder<FileSystemPath, TransferConflictChoice>(FileSystemPathIdentityComparer.Instance, ReferenceEqualityComparer.Instance);
        foreach (TransferConflictChoice choice in choices)
        {
            bySource[choice.Source] = choice;
        }
        _bySource = bySource.ToImmutable();
    }

    /// <summary>Gets the initial resolution with no user choices.</summary>
    public static TransferResolution None { get; } = new([]);
    /// <summary>Gets the ordered operation-scoped choices.</summary>
    public IReadOnlyList<TransferConflictChoice> Choices => _choices;

    /// <summary>Adds the explicit decision for the selected conflict scope.</summary>
    public TransferResolution Add(
        ConflictSet conflicts,
        TransferConflictDecision decision,
        TransferConflictScope scope)
    {
        ArgumentNullException.ThrowIfNull(conflicts);
        ArgumentNullException.ThrowIfNull(decision);
        ArgumentNullException.ThrowIfNull(scope);
        IEnumerable<TransferConflict> selected = scope == TransferConflictScope.All
            ? conflicts.Conflicts
            : conflicts.Conflicts.Take(1);
        if (scope == TransferConflictScope.All)
        {
            selected = selected.Where(conflict => conflict.AllowedDecisions.Contains(decision));
        }
        return new TransferResolution(_choices.AddRange(
            selected.Select(conflict => TransferConflictChoice.Create(conflict, decision))));
    }

    internal TransferResolution ForTree(TransferSourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        return new TransferResolution([.. _choices.Where(choice => tree.Find(choice.Source) is not null)]);
    }

    /// <summary>Finds the latest choice for a source, or absence when it is unresolved.</summary>
    public TransferConflictChoice? Find(FileSystemPath source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return _bySource.TryGetValue(source, out TransferConflictChoice? choice) ? choice : null;
    }
}
