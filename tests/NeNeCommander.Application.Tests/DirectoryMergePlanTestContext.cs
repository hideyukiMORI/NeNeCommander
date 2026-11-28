using System.Collections.Generic;
using System.Collections.Immutable;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Owns one mixed merge with a copied file, renamed empty directory and retained nested file.</summary>
internal sealed class DirectoryMergePlanTestContext
{
    internal DirectoryMergePlanTestContext()
    {
        DirectoryMergeEvidenceTestContext observations = new();
        Evidence = TransferDirectoryMergeEvidence.Create(observations.Source, [observations.Root, observations.Child]);
        TransferConflict root = Conflict(Source(@"C:\source"), TransferConflictTarget.Create(Evidence.Root.Target.Entry.Path,
            TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Folder), Evidence), @"D:\destination\source (2)");
        TransferConflict nested = Conflict(Source(@"C:\source\child\nested.txt"), Target(@"D:\destination\source\child\nested.txt"),
            @"D:\destination\source\child\nested (2).txt");
        TransferConflict newDirectory = Conflict(Source(@"C:\source\new"), Target(@"D:\destination\source\new"), @"D:\destination\source\new (2)");
        RootConflict = root;
        NestedConflict = nested;
        NewConflict = newDirectory;
        Resolution = Add(Add(Add(TransferResolution.None, root, TransferConflictDecision.MergeContents),
            nested, TransferConflictDecision.Skip), newDirectory, TransferConflictDecision.KeepBoth);
        TransferConflictChoice nestedChoice = Assert.IsInstanceOfType<TransferConflictChoice>(Resolution.Find(nested.Source.Path));
        TransferConflictChoice newChoice = Assert.IsInstanceOfType<TransferConflictChoice>(Resolution.Find(newDirectory.Source.Path));
        Nodes = ImmutableList.Create(
            TransferDirectoryPlanEntry.Merge(Source(@"C:\source"), Evidence.Root),
            TransferDirectoryPlanEntry.Merge(Source(@"C:\source\child"), observations.Child),
            TransferDirectoryPlanEntry.Copy(Source(@"C:\source\new"), newDirectory.KeepBothCandidate, newChoice),
            TransferDirectoryPlanEntry.Copy(Source(@"C:\source\file.txt"), GatewayTestContext.ParsePath(@"D:\destination\source\file.txt"), null),
            TransferDirectoryPlanEntry.Skip(Source(@"C:\source\child\nested.txt"), nestedChoice));
    }

    internal TransferDirectoryMergeEvidence Evidence { get; }
    internal TransferResolution Resolution { get; }
    internal TransferConflict RootConflict { get; }
    internal TransferConflict NestedConflict { get; }
    internal TransferConflict NewConflict { get; }
    internal IReadOnlyList<TransferDirectoryPlanEntry> Nodes { get; }

    internal TransferDirectoryEntry Source(string path)
    {
        return Assert.IsInstanceOfType<TransferDirectoryEntry>(Evidence.Source.Find(GatewayTestContext.ParsePath(path)));
    }

    internal static TransferResolution Add(TransferResolution resolution, TransferConflict conflict, TransferConflictDecision decision)
    {
        return resolution.Add(Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([conflict])), decision, TransferConflictScope.Current);
    }

    internal static TransferConflict Conflict(TransferDirectoryEntry source, TransferConflictTarget target, string candidate)
    {
        return TransferConflict.Create(FileEntrySnapshot.Create(source.Entry.Path, source.Entry.Identity, DeletionCapability.NotRequested),
            target, GatewayTestContext.ParsePath(candidate));
    }

    internal static TransferConflictTarget Target(string path)
    {
        return TransferConflictTarget.Create(GatewayTestContext.ParsePath(path),
            TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Unconfirmed), null);
    }
}
