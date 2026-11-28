using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Supplies separate per-child overwrite consent and deterministic preparation observations.</summary>
internal static class ProviderChildTestContext
{
    internal static TransferDirectoryPlanEntry Overwrite(string name)
    {
        TransferOverwriteFileObservation source = File(@"C:\source\" + name);
        TransferOverwriteFileObservation target = File(@"D:\target\" + name);
        TransferOverwriteEvidence evidence = TransferOverwriteEvidence.Create(source, target);
        FileEntrySnapshot snapshot = FileEntrySnapshot.Create(source.Observation.Entry.Path, source.Observation.Entry.Identity, DeletionCapability.NotRequested);
        TransferConflict conflict = TransferConflict.Create(snapshot, TransferConflictTarget.Create(target.Observation.Entry.Path,
            TransferOverwriteCapability.Available(evidence), null), GatewayTestContext.ParsePath(@"D:\target\" + name + " (2)"));
        return TransferDirectoryPlanEntry.Overwrite(TransferDirectoryEntry.Create(source.Observation.Entry, DirectoryEntryKind.File),
            TransferConflictChoice.Create(conflict, TransferConflictDecision.OverwriteContents));
    }

    internal static ProviderTargetObservation Target(TransferDirectoryPlanEntry entry)
    {
        VerifiedEntrySnapshot original = entry.Choice!.Target.OverwriteEvidence!.Target.Observation.Entry;
        return ProviderTargetObservation.MayHaveChanged(ObservedTransferEntry.Create(original, TransferPathObservation.LastKnownPath));
    }

    internal static TransferArtifactReceipt Artifact(string name)
    {
        return TransferArtifactReceipt.Identified(TransferArtifactRole.OriginalBackup,
            ReceiptObservationTestContext.ArtifactEntry(@"D:\target\" + name + ".backup", TransferPathObservation.LastKnownPath),
            ArtifactContentObservation.Partial, ArtifactLinkObservation.Retained);
    }

    internal static ProviderChildReceipt Child(TransferDirectoryPlanEntry entry, TransferArtifactReceipt artifact)
    {
        return ProviderChildReceipt.Create(entry, ProviderStepOutcome.Create(ProviderStepCompletion.Failed(FileOperationFailureKind.Copy),
            ProviderStepReceipt.Create([], Target(entry), [artifact])));
    }

    private static TransferOverwriteFileObservation File(string path)
    {
        return TransferOverwriteFileObservation.Create(ReceiptObservationTestContext.Entry(path, TransferPathObservation.CurrentPathVerified),
            DirectoryEntryKind.File, Assert.IsInstanceOfType<KnownEntrySize>(EntrySize.Create(3)),
            Assert.IsInstanceOfType<KnownEntryTimestamp>(EntryTimestamp.Create(new DateTimeOffset(2026, 11, 28, 0, 0, 0, TimeSpan.Zero))));
    }
}
