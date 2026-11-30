using System;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Retains either original directory observations across input or the one resolved plan sent to execution.</summary>
public abstract record TransferDirectoryWork
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    private TransferDirectoryWork()
    {
    }

    /// <summary>Gets the same complete source tree originally frozen before conflict input.</summary>
    public abstract TransferSourceTree Source { get; }

    internal static TransferDirectoryWork Observe(TransferSourceTree source, TransferResolution resolution)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(resolution);
        foreach (TransferConflictChoice choice in resolution.Choices)
        {
            if (source.Find(choice.Source) is not TransferDirectoryEntry entry || entry.Entry.Identity != choice.SourceSnapshot.Identity)
            {
                throw new ArgumentException("A directory continuation must retain decisions for its original source tree only.", nameof(resolution));
            }
        }
        return new ObservedDirectory(source, resolution);
    }

    internal static TransferDirectoryWork Resolve(TransferDirectoryPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return new ResolvedDirectory(plan);
    }

    /// <summary>Retains original source observations and exact choices while descendant conflicts remain possible.</summary>
    public sealed record ObservedDirectory : TransferDirectoryWork
    {
        internal ObservedDirectory(TransferSourceTree source, TransferResolution resolution)
        {
            Source = source;
            Resolution = resolution;
        }
        /// <inheritdoc />
        public override TransferSourceTree Source { get; }
        /// <summary>Gets immutable root and descendant choices from the same continuation owner.</summary>
        public TransferResolution Resolution { get; }
        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Retains the exact complete plan after all conflicts and mappings have been validated.</summary>
    public sealed record ResolvedDirectory : TransferDirectoryWork
    {
        internal ResolvedDirectory(TransferDirectoryPlan plan)
        {
            Plan = plan;
        }
        /// <summary>Gets the sole resolved mapping permitted for this execution.</summary>
        public TransferDirectoryPlan Plan { get; }
        /// <inheritdoc />
        public override TransferSourceTree Source => Plan.Source;
        private protected override void RestrictDerivation()
        {
        }
    }
}
