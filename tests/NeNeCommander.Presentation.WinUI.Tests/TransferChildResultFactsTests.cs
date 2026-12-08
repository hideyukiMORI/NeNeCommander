using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves nested transfer results disclose every independent overwrite observation exactly once.</summary>
[TestClass]
public sealed class TransferChildResultFactsTests
{
    /// <summary>One completed overwrite and one uncertain overwrite retain separate sources and recovery material under the failed parent.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task ComposeAsyncWhenSecondChildFailsDisplaysBothTargetsAndArtifactsOnce()
    {
        ProviderChildReceipt first = Child("first", ProviderStepCompletion.Succeeded);
        ProviderChildReceipt second = Child("second", ProviderStepCompletion.Failed(FileOperationFailureKind.Copy));
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], [first, second]);
        TransferResultDetail detail = await TransferResultFixture.RunAsync(OperationKind.Copy,
            ProviderStepOutcome.Create(ProviderStepCompletion.Failed(FileOperationFailureKind.Copy), receipt),
            ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        IReadOnlyList<string> rows = TransferResultFacts.Compose(detail, TransferResultFixture.Localize);
        Assert.HasCount(8, rows);
        Assert.AreEqual("The copy stage did not complete.", rows[0]);
        Assert.StartsWith("Destination contents verified against the source.", rows[1]);
        Assert.StartsWith("Destination contents may have changed. Not verified.", rows[4]);
        foreach (ProviderChildReceipt child in receipt.Children)
        {
            Assert.AreEqual(1, rows.Count(row => row.Contains(child.Target.CanonicalText, StringComparison.Ordinal) && !row.Contains("backup", StringComparison.Ordinal)));
            Assert.AreEqual(1, rows.Count(row => row.Contains(child.Source.CanonicalText, StringComparison.Ordinal)));
            Assert.AreEqual(1, rows.Count(row => row.Contains(child.Target.CanonicalText + ".backup", StringComparison.Ordinal)));
        }
        Assert.StartsWith("Saved observations may be outdated.", rows[7]);
        Assert.AreSame(FileOperationCompletionKind.PartiallyCompleted, detail.Outcome.Completion);
        Assert.AreEqual(0, detail.Copied);
        Assert.AreEqual(0, detail.SourceDeleted);
    }

    private static ProviderChildReceipt Child(string name, ProviderStepCompletion completion)
    {
        TransferOverwriteFileObservation source = File("C:/left/source/" + name);
        TransferOverwriteFileObservation target = File("D:/right/source/" + name);
        TransferOverwriteEvidence evidence = TransferOverwriteEvidence.Create(source, target);
        FileEntrySnapshot snapshot = FileEntrySnapshot.Create(source.Observation.Entry.Path, source.Observation.Entry.Identity, DeletionCapability.NotRequested);
        TransferConflict conflict = TransferConflict.Create(snapshot, TransferConflictTarget.Create(target.Observation.Entry.Path,
            TransferOverwriteCapability.Available(evidence), null), DualPaneTestContext.ParsePath("D:/right/source/" + name + " (2)"));
        TransferDirectoryPlanEntry entry = TransferDirectoryPlanEntry.Overwrite(TransferDirectoryEntry.Create(source.Observation.Entry, DirectoryEntryKind.File),
            TransferConflictChoice.Create(conflict, TransferConflictDecision.OverwriteContents));
        ObservedTransferEntry observation = ObservedTransferEntry.Create(target.Observation.Entry, TransferPathObservation.LastKnownPath);
        ProviderTargetObservation result = completion == ProviderStepCompletion.Succeeded
            ? ProviderTargetObservation.DesiredVerified(observation, TransferResultFixture.Content())
            : ProviderTargetObservation.MayHaveChanged(observation);
        TransferArtifactReceipt artifact = TransferArtifactReceipt.Unidentified(TransferArtifactRole.OriginalBackup,
            DualPaneTestContext.ParsePath("D:/right/source/" + name + ".backup"));
        return ProviderChildReceipt.Create(entry, ProviderStepOutcome.Create(completion, ProviderStepReceipt.Create([], result, [artifact])));
    }

    private static TransferOverwriteFileObservation File(string path)
    {
        FileIdentity identity = Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("original:" + path)).Identity;
        ObservedTransferEntry entry = ObservedTransferEntry.Create(VerifiedEntrySnapshot.Create(DualPaneTestContext.ParsePath(path), identity,
            FileObjectIdentity.Create("object:" + path)), TransferPathObservation.CurrentPathVerified);
        return TransferOverwriteFileObservation.Create(entry, DirectoryEntryKind.File,
            Assert.IsInstanceOfType<KnownEntrySize>(EntrySize.Create(17)),
            Assert.IsInstanceOfType<KnownEntryTimestamp>(EntryTimestamp.Create(new DateTimeOffset(2026, 11, 28, 0, 0, 0, TimeSpan.Zero))));
    }
}
