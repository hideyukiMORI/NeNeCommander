using System;
using System.Collections.Generic;
using NeNeCommander.Application.Directories;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Validates exact disjoint mapped/retained membership without weakening ordinary-copy evidence.</summary>
internal static class VerifiedDirectoryPlanValidation
{
    internal static void Validate(VerifiedEntrySnapshot source, VerifiedEntrySnapshot target,
        IReadOnlyList<VerifiedCopyEntry> children, VerifiedDirectoryCoverage.PlannedDirectory coverage)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        TransferDirectoryPlanEntry directory = coverage.Directory;
        if (source != directory.Source.Entry || !FileSystemPathIdentityComparer.Instance.Equals(target.Path, directory.Target) ||
            (directory is TransferDirectoryPlanEntry.MergedEntry merged && target.ObjectIdentity != merged.Binding.Target.Entry.ObjectIdentity))
        {
            throw new ArgumentException("Verified directory roots must retain their exact original plan binding.", nameof(coverage));
        }
        HashSet<FileSystemPath> sources = new(FileSystemPathIdentityComparer.Instance);
        HashSet<FileSystemPath> targets = new(FileSystemPathIdentityComparer.Instance);
        foreach (VerifiedCopyEntry child in children)
        {
            if (!sources.Add(child.Source.Path) || !targets.Add(child.Target.Path) ||
                !FileSystemPathIdentityComparer.Instance.Equals(child.Source.Path.Parent, source.Path) ||
                !FileSystemPathIdentityComparer.Instance.Equals(child.Target.Path.Parent, target.Path) ||
                !MatchesChild(child, coverage.Plan))
            {
                throw new ArgumentException("Verified children require complete exact plan mappings and per-file requirements.", nameof(children));
            }
        }
        AddRetained(coverage.RetainedSources, sources);
        AddRetained(coverage.PreservedTargets, targets);
        TransferDirectorySnapshot original = coverage.Plan.Source.FindDirectory(source.Path) ?? throw new ArgumentException("The original source is absent.", nameof(source));
        if (sources.Count != original.Children.Count)
        {
            throw new ArgumentException("Verified and retained children must cover every original source child.", nameof(children));
        }
    }

    private static bool MatchesChild(VerifiedCopyEntry child, TransferDirectoryPlan plan)
    {
        TransferDirectoryPlanEntry? node = plan.Find(child.Source.Path);
        return node is not null && node is not TransferDirectoryPlanEntry.RetainedEntry && child.Source == node.Source.Entry &&
            FileSystemPathIdentityComparer.Instance.Equals(child.Target.Path, node.Target) &&
            (child switch
            {
                VerifiedCopyEntry.VerifiedFile file => node.Source.Kind == DirectoryEntryKind.File && MatchesFile(file, node),
                VerifiedCopyEntry.VerifiedDirectory directory => node.Source.Kind == DirectoryEntryKind.Directory &&
                    directory.Coverage is VerifiedDirectoryCoverage.PlannedDirectory nested &&
                    ReferenceEquals(nested.Plan, plan) && ReferenceEquals(nested.Directory, node),
                _ => false,
            });
    }

    private static bool MatchesFile(VerifiedCopyEntry.VerifiedFile file, TransferDirectoryPlanEntry node)
    {
        return node is TransferDirectoryPlanEntry.OverwriteEntry overwrite
            ? file.Requirements == FileVerificationRequirements.OverwriteContents &&
                file.Target.ObjectIdentity == overwrite.Choice.Target.OverwriteEvidence?.Target.Observation.Entry.ObjectIdentity
            : node is TransferDirectoryPlanEntry.NewEntry && file.Requirements == FileVerificationRequirements.DefaultStream;
    }

    private static void AddRetained(IReadOnlyList<TransferDirectoryEntry> entries, HashSet<FileSystemPath> paths)
    {
        foreach (TransferDirectoryEntry entry in entries)
        {
            if (!paths.Add(entry.Entry.Path))
            {
                throw new ArgumentException("Retained members must be disjoint from verified mappings.", nameof(entries));
            }
        }
    }
}
