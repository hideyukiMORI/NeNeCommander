using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Supplies complete successful child receipts and one fully consented two-leaf overwrite plan.</summary>
internal static class ProviderDirectoryReceiptTestContext
{
    internal static ProviderStepReceipt Success(TransferDirectoryPlan plan)
    {
        List<ProviderChildReceipt> children = [];
        foreach (TransferDirectoryPlanEntry entry in plan.Entries)
        {
            children.Add(Success(entry));
        }
        return ProviderStepReceipt.Create(Effects(plan.Root), null, [], children);
    }

    internal static ProviderChildReceipt Success(TransferDirectoryPlanEntry entry)
    {
        ProviderTargetObservation? target = entry is TransferDirectoryPlanEntry.OverwriteEntry overwrite
            ? ProviderTargetObservation.DesiredVerified(overwrite.Choice.Target.OverwriteEvidence!.Target.Observation,
                ReceiptObservationTestContext.Content(3)) : null;
        return ProviderChildReceipt.Create(entry, ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded,
            ProviderStepReceipt.Create(Effects(entry), target, [])));
    }

    internal static IReadOnlyList<ProviderStepEffectKind> Effects(TransferDirectoryPlanEntry entry)
    {
        return entry is TransferDirectoryPlanEntry.NewEntry ? [ProviderStepEffectKind.CopyTargetCreated] : [];
    }

    internal static FileEntrySnapshot Source(TransferDirectoryPlan plan)
    {
        return FileEntrySnapshot.Create(plan.Source.Root.Entry.Path, plan.Source.Root.Entry.Identity, DeletionCapability.NotRequested)
            .WithTransferTarget(plan.Root.Target).WithDirectoryWork(TransferDirectoryWork.Resolve(plan));
    }

    internal static TransferDirectoryPlan Overwrites()
    {
        TransferDirectoryPlanEntry a = ProviderChildTestContext.Overwrite("a");
        TransferDirectoryPlanEntry b = ProviderChildTestContext.Overwrite("b");
        TransferDirectorySnapshot sourceRoot = DirectoryMergeTestContext.Contents("C:/source", a.Source, b.Source);
        TransferSourceTree source = TransferSourceTree.Create([sourceRoot]);
        TransferDirectorySnapshot target = DirectoryMergeTestContext.Contents("D:/target",
            TransferDirectoryEntry.Create(a.Choice!.Target.OverwriteEvidence!.Target.Observation.Entry, DirectoryEntryKind.File),
            TransferDirectoryEntry.Create(b.Choice!.Target.OverwriteEvidence!.Target.Observation.Entry, DirectoryEntryKind.File));
        TransferMergeDirectory binding = TransferMergeDirectory.Create(sourceRoot, target);
        TransferDirectoryMergeEvidence evidence = TransferDirectoryMergeEvidence.Create(source, [binding]);
        TransferDirectoryEntry root = Assert.IsInstanceOfType<TransferDirectoryEntry>(source.Find(sourceRoot.Entry.Path));
        TransferConflict rootConflict = DirectoryMergePlanTestContext.Conflict(root, TransferConflictTarget.Create(target.Entry.Path,
            TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Folder), evidence), "D:/target (2)");
        TransferResolution resolution = DirectoryMergePlanTestContext.Add(TransferResolution.None, rootConflict, TransferConflictDecision.MergeContents);
        resolution = AddOverwrite(resolution, a);
        resolution = AddOverwrite(resolution, b);
        return TransferDirectoryPlan.Create(source, resolution, [TransferDirectoryPlanEntry.Merge(root, binding),
            TransferDirectoryPlanEntry.Overwrite(a.Source, resolution.Find(a.Source.Entry.Path)!),
            TransferDirectoryPlanEntry.Overwrite(b.Source, resolution.Find(b.Source.Entry.Path)!)]);
    }

    private static TransferResolution AddOverwrite(TransferResolution resolution, TransferDirectoryPlanEntry entry)
    {
        TransferConflictChoice choice = Assert.IsInstanceOfType<TransferConflictChoice>(entry.Choice);
        TransferConflict conflict = TransferConflict.Create(choice.SourceSnapshot, choice.Target, choice.KeepBothCandidate);
        return DirectoryMergePlanTestContext.Add(resolution, conflict, TransferConflictDecision.OverwriteContents);
    }
}
