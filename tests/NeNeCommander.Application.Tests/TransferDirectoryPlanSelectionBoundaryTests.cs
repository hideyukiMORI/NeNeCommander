using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves exact directory decisions and original target kinds still constrain plan admission.</summary>
[TestClass]
public sealed class TransferDirectoryPlanSelectionBoundaryTests
{
    /// <summary>A merge root must not borrow authority from a target that never disclosed a merge capability.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenRootDecisionHasNoMergeCapabilityRejectsIt()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferConflict conflict = DirectoryMergePlanTestContext.Conflict(fixture.Nodes[0].Source,
            DirectoryMergePlanTestContext.Target(fixture.RootConflict.ExistingTarget.CanonicalText), "D:/destination/source (2)");
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(TransferResolution.None, conflict, TransferConflictDecision.Skip);
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(fixture.Evidence.Source, resolution, fixture.Nodes));
    }

    /// <summary>A fabricated alternate at a volume root cannot become a sibling of the existing child.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void CreateWhenChildAlternateIsVolumeRootRejectsIt()
    {
        DirectoryMergePlanTestContext fixture = new();
        TransferDirectoryPlanEntry[] nodes = [.. fixture.Nodes];
        TransferConflict conflict = DirectoryMergePlanTestContext.Conflict(nodes[2].Source, fixture.NewConflict.Target, "D:/");
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(fixture.Resolution, conflict, TransferConflictDecision.KeepBoth);
        nodes[2] = TransferDirectoryPlanEntry.Copy(nodes[2].Source, conflict.KeepBothCandidate, resolution.Find(conflict.Source.Path));
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(fixture.Evidence.Source, resolution, nodes));
    }

    /// <summary>File overwrite evidence cannot override an original target membership observed as a directory.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void CreateWhenOverwriteTargetsOriginalDirectoryRejectsIt()
    {
        TransferDirectoryPlan original = ProviderDirectoryReceiptTestContext.Overwrites();
        TransferDirectoryMergeEvidence first = original.Evidence!;
        TransferDirectoryEntry[] targets = [.. first.Root.Target.Children];
        targets[0] = TransferDirectoryEntry.Create(targets[0].Entry, DirectoryEntryKind.Directory);
        TransferMergeDirectory binding = TransferMergeDirectory.Create(first.Root.Source,
            TransferDirectorySnapshot.Create(first.Root.Target.Entry, targets));
        TransferDirectoryMergeEvidence evidence = TransferDirectoryMergeEvidence.Create(original.Source, [binding]);
        TransferConflict root = DirectoryMergePlanTestContext.Conflict(original.Root.Source,
            TransferConflictTarget.Create(binding.Target.Entry.Path, TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Folder), evidence), "D:/target (2)");
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(TransferResolution.None, root, TransferConflictDecision.MergeContents);
        TransferDirectoryPlanEntry[] nodes = [.. original.Entries];
        nodes[0] = TransferDirectoryPlanEntry.Merge(nodes[0].Source, binding);
        for (int index = 1; index < nodes.Length; index++)
        {
            TransferConflictChoice choice = nodes[index].Choice!;
            TransferConflict conflict = TransferConflict.Create(choice.SourceSnapshot, choice.Target, choice.KeepBothCandidate);
            resolution = DirectoryMergePlanTestContext.Add(resolution, conflict, TransferConflictDecision.OverwriteContents);
            nodes[index] = TransferDirectoryPlanEntry.Overwrite(nodes[index].Source, resolution.Find(choice.Source)!);
        }
        _ = Assert.ThrowsExactly<ArgumentException>(() => TransferDirectoryPlan.Create(original.Source, resolution, nodes));
    }
}
