using System;
using NeNeCommander.Application.Directories;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Closes a descendant's execution choice over its exact original source and reserved target.</summary>
public abstract record TransferDirectoryPlanEntry
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    private protected TransferDirectoryPlanEntry(TransferDirectoryEntry source, FileSystemPath target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        Source = source;
        Target = target;
    }

    /// <summary>Gets the exact owned source-tree observation.</summary>
    public TransferDirectoryEntry Source { get; }
    /// <summary>Gets the reserved target, including the unchanged conflict target for a skip.</summary>
    public FileSystemPath Target { get; }
    /// <summary>Gets the exact disclosed leaf decision, or absence for an implicit new copy or nested merge.</summary>
    public abstract TransferConflictChoice? Choice { get; }

    /// <summary>Plans an exclusive new target, optionally using the exact confirmed KeepBoth candidate.</summary>
    public static TransferDirectoryPlanEntry Copy(
        TransferDirectoryEntry source, FileSystemPath target, TransferConflictChoice? choice)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        if (choice is not null)
        {
            RequireChoice(source, choice, TransferConflictDecision.KeepBoth);
            if (!FileSystemPathIdentityComparer.Instance.Equals(target, choice.KeepBothCandidate))
            {
                throw new ArgumentException("A new conflict target must be the exact confirmed alternate.", nameof(target));
            }
        }
        return new NewEntry(source, target, choice);
    }

    /// <summary>Plans only the qualified file overwrite already accepted for the exact original source.</summary>
    public static TransferDirectoryPlanEntry Overwrite(TransferDirectoryEntry source, TransferConflictChoice choice)
    {
        RequireChoice(source, choice, TransferConflictDecision.OverwriteContents);
        return source.Kind != DirectoryEntryKind.File || choice.Target.OverwriteEvidence is not TransferOverwriteEvidence evidence ||
            source.Entry.ObjectIdentity != evidence.Source.Observation.Entry.ObjectIdentity
            ? throw new ArgumentException("A descendant overwrite requires the original qualified file object.", nameof(choice))
            : new OverwriteEntry(source, choice);
    }

    /// <summary>Plans an observed existing-directory pair, still requiring root consent at plan admission.</summary>
    public static TransferDirectoryPlanEntry Merge(TransferDirectoryEntry source, TransferMergeDirectory binding)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(binding);
        return source.Kind != DirectoryEntryKind.Directory || !Matches(source.Entry, binding.Source.Entry)
            ? throw new ArgumentException("A merged node must retain the exact source-directory observation.", nameof(source))
            : new MergedEntry(source, binding);
    }

    /// <summary>Retains an explicitly skipped source entry or subtree without any copy/deletion authority.</summary>
    public static TransferDirectoryPlanEntry Skip(TransferDirectoryEntry source, TransferConflictChoice choice)
    {
        RequireChoice(source, choice, TransferConflictDecision.Skip);
        return new RetainedEntry(source, choice);
    }

    private static void RequireChoice(
        TransferDirectoryEntry source, TransferConflictChoice choice, TransferConflictDecision decision)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(choice);
        if (choice.Decision != decision || source.Entry.Identity != choice.SourceSnapshot.Identity ||
            !FileSystemPathIdentityComparer.Instance.Equals(source.Entry.Path, choice.Source))
        {
            throw new ArgumentException("The choice must address this original source with the required decision.", nameof(choice));
        }
    }

    private static bool Matches(VerifiedEntrySnapshot first, VerifiedEntrySnapshot second)
    {
        return FileSystemPathIdentityComparer.Instance.Equals(first.Path, second.Path) &&
            first.Identity == second.Identity && first.ObjectIdentity == second.ObjectIdentity;
    }

    /// <summary>Represents an exclusive new file or directory target.</summary>
    public sealed record NewEntry : TransferDirectoryPlanEntry
    {
        internal NewEntry(TransferDirectoryEntry source, FileSystemPath target, TransferConflictChoice? choice) : base(source, target)
        {
            Choice = choice;
        }
        /// <inheritdoc />
        public override TransferConflictChoice? Choice { get; }
        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Represents one exact file overwrite with its independent consent and recovery obligations.</summary>
    public sealed record OverwriteEntry : TransferDirectoryPlanEntry
    {
        internal OverwriteEntry(TransferDirectoryEntry source, TransferConflictChoice choice) : base(source, choice.Target.Path)
        {
            Choice = choice;
        }
        /// <inheritdoc />
        public override TransferConflictChoice Choice { get; }
        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Represents one existing target directory under the root's qualified merge decision.</summary>
    public sealed record MergedEntry : TransferDirectoryPlanEntry
    {
        internal MergedEntry(TransferDirectoryEntry source, TransferMergeDirectory binding) : base(source, binding.Target.Entry.Path)
        {
            Binding = binding;
        }
        /// <summary>Gets the exact source/target directory observations owned by the original merge evidence.</summary>
        public TransferMergeDirectory Binding { get; }
        /// <inheritdoc />
        public override TransferConflictChoice? Choice => null;
        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Represents one explicitly retained source entry; descendants are not executable plan nodes.</summary>
    public sealed record RetainedEntry : TransferDirectoryPlanEntry
    {
        internal RetainedEntry(TransferDirectoryEntry source, TransferConflictChoice choice) : base(source, choice.Target.Path)
        {
            Choice = choice;
        }
        /// <inheritdoc />
        public override TransferConflictChoice Choice { get; }
        private protected override void RestrictDerivation()
        {
        }
    }
}
