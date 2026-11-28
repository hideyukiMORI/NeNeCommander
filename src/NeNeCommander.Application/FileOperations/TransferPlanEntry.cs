using System;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Fixes the exact target and disposition for one frozen source.</summary>
public sealed record TransferPlanEntry
{
    private TransferPlanEntry(
        FileEntrySnapshot source,
        FileSystemPath target,
        TransferDisposition disposition,
        TransferDirectoryPlan? directoryPlan)
    {
        Source = source;
        Target = target;
        Disposition = disposition;
        DirectoryPlan = directoryPlan;
    }

    /// <summary>Gets the original frozen source.</summary>
    public FileEntrySnapshot Source { get; }
    /// <summary>Gets the exact target reserved by preflight.</summary>
    public FileSystemPath Target { get; }
    /// <summary>Gets whether the source is transferred or skipped.</summary>
    public TransferDisposition Disposition { get; }

    /// <summary>Gets the complete original-tree mapping, or absence for an ordinary source without descendant decisions.</summary>
    public TransferDirectoryPlan? DirectoryPlan { get; }

    /// <summary>Gets the same confirmed target binding retained by the original choice, or absence for an unconflicted source.</summary>
    public TransferConflictTarget? ConflictTarget => Source.ConflictChoice?.Target;

    /// <summary>Creates an entry that transfers to an exact target.</summary>
    public static TransferPlanEntry Transfer(FileEntrySnapshot source, FileSystemPath target, TransferDirectoryPlan? directoryPlan = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        return directoryPlan is not null &&
            (directoryPlan.Root is TransferDirectoryPlanEntry.RetainedEntry || source.Identity != directoryPlan.Source.Root.Entry.Identity ||
                !FileSystemPathIdentityComparer.Instance.Equals(source.Path, directoryPlan.Source.Root.Entry.Path) ||
                !FileSystemPathIdentityComparer.Instance.Equals(target, directoryPlan.Root.Target))
            ? throw new ArgumentException("A transfer must retain the original directory source and exact planned target.", nameof(directoryPlan))
            : new TransferPlanEntry(source, target, TransferDisposition.Transfer, directoryPlan);
    }

    /// <summary>Creates an entry that records an explicit non-effect.</summary>
    public static TransferPlanEntry Skip(FileEntrySnapshot source, FileSystemPath target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        return new TransferPlanEntry(source, target, TransferDisposition.Skip, null);
    }
}
