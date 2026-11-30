using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using NeNeCommander.Application.Directories;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Closes ordinary exact copying versus complete original-plan coverage with explicitly retained members.</summary>
public abstract record VerifiedDirectoryCoverage
{
    private VerifiedDirectoryCoverage()
    {
    }

    /// <summary>Restricts concrete coverage cases to the owning assembly and trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    /// <summary>Gets ordinary one-to-one directory coverage without skipped or additional members.</summary>
    public static VerifiedDirectoryCoverage ExactCopy { get; } = new ExactDirectory();
    /// <summary>Gets original direct source members deliberately retained outside the verified children.</summary>
    public abstract IReadOnlyList<TransferDirectoryEntry> RetainedSources { get; }
    /// <summary>Gets original target members preserved without claiming their contents were copied.</summary>
    public abstract IReadOnlyList<TransferDirectoryEntry> PreservedTargets { get; }

    /// <summary>Derives coverage solely from one exact admitted plan node; caller-selected subsets cannot enter it.</summary>
    public static VerifiedDirectoryCoverage FromPlan(TransferDirectoryPlan plan, TransferDirectoryPlanEntry directory)
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentNullException.ThrowIfNull(directory);
        return !ReferenceEquals(plan.Find(directory.Source.Entry.Path), directory) ||
            directory.Source.Kind != DirectoryEntryKind.Directory || directory is TransferDirectoryPlanEntry.RetainedEntry
            ? throw new ArgumentException("Planned verification requires an exact selected directory node.", nameof(directory))
            : new PlannedDirectory(plan, directory, Retained(plan, directory), Preserved(plan, directory));
    }

    private static ImmutableList<TransferDirectoryEntry> Retained(TransferDirectoryPlan plan, TransferDirectoryPlanEntry directory)
    {
        TransferDirectorySnapshot source = plan.Source.DirectoryAt(directory.Source.Entry.Path);
        return [.. source.Children.Where(child => plan.Find(child.Entry.Path) is TransferDirectoryPlanEntry.RetainedEntry)];
    }

    private static ImmutableList<TransferDirectoryEntry> Preserved(TransferDirectoryPlan plan, TransferDirectoryPlanEntry directory)
    {
        if (directory is not TransferDirectoryPlanEntry.MergedEntry merged)
        {
            return [];
        }
        HashSet<FileSystemPath> selected = new(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectoryPlanEntry node in merged.Binding.Source.Children.Select(child => plan.Find(child.Entry.Path))
            .OfType<TransferDirectoryPlanEntry>().Where(node => node is not TransferDirectoryPlanEntry.RetainedEntry))
        {
            _ = selected.Add(node.Target);
        }

        return [.. plan.TargetDirectory(merged).Children.Where(child => !selected.Contains(child.Entry.Path))];
    }

    /// <summary>Represents ordinary complete, name-preserving source/target membership.</summary>
    public sealed record ExactDirectory : VerifiedDirectoryCoverage
    {
        internal ExactDirectory()
        {
        }
        /// <inheritdoc />
        public override IReadOnlyList<TransferDirectoryEntry> RetainedSources { get; } = ImmutableList<TransferDirectoryEntry>.Empty;
        /// <inheritdoc />
        public override IReadOnlyList<TransferDirectoryEntry> PreservedTargets { get; } = ImmutableList<TransferDirectoryEntry>.Empty;
        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Retains exact original-plan authority and derived disjoint source/target retention sets.</summary>
    public sealed record PlannedDirectory : VerifiedDirectoryCoverage
    {
        internal PlannedDirectory(TransferDirectoryPlan plan, TransferDirectoryPlanEntry directory,
            ImmutableList<TransferDirectoryEntry> retainedSources, ImmutableList<TransferDirectoryEntry> preservedTargets)
        {
            Plan = plan;
            Directory = directory;
            RetainedSources = retainedSources;
            PreservedTargets = preservedTargets;
        }
        /// <summary>Gets the exact original plan admitted by the gateway.</summary>
        public TransferDirectoryPlan Plan { get; }
        /// <summary>Gets the exact selected directory node in that plan.</summary>
        public TransferDirectoryPlanEntry Directory { get; }
        /// <inheritdoc />
        public override IReadOnlyList<TransferDirectoryEntry> RetainedSources { get; }
        /// <inheritdoc />
        public override IReadOnlyList<TransferDirectoryEntry> PreservedTargets { get; }
        private protected override void RestrictDerivation()
        {
        }
    }
}
