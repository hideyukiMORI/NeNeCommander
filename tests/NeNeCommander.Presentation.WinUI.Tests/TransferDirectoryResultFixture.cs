using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Runs a real merge continuation and selective Move with deterministic provider facts.</summary>
internal static class TransferDirectoryResultFixture
{
    internal static async Task<TransferResultDetail> RunAsync(string completion)
    {
        TransferDirectorySnapshot source = TransferDirectorySnapshot.Create(Entry("C:/left/source"),
            [Child("C:/left/source/copied"), Child("C:/left/source/skipped")]);
        TransferDirectorySnapshot target = TransferDirectorySnapshot.Create(Entry("D:/right/source"), [Child("D:/right/source/skipped")]);
        TransferDirectoryMergeEvidence merge = TransferDirectoryMergeEvidence.Create(TransferSourceTree.Create([source]),
            [TransferMergeDirectory.Create(source, target)]);
        TransferConflict root = Conflict(source.Entry, TransferConflictTarget.Create(target.Entry.Path,
            TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Folder), merge));
        TransferConflict skipped = Conflict(source.Children[1].Entry, TransferConflictTarget.Create(target.Children[0].Entry.Path,
            TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Unconfirmed), null, target.Children[0]));
        QueuedFileOperationPort port = QueuedFileOperationPort.Create();
        port.EnqueueInspection(FileInspectionOutcome.Succeeded(root.Source));
        port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([root]));
        port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([skipped]));
        port.EnqueuePreflight((sources, _) => Plan(port, sources[0], merge, completion));
        FileOperationRequest request = Assert.IsInstanceOfType<FileOperationRequestAccepted>(MoveRequest.Create(
            [source.Entry.Path], DualPaneTestContext.ParsePath("D:/right"))).Request;
        using FileOperationGateway gateway = new(port);
        FileOperationOutcome awaitingRoot = await gateway.ExecuteAsync(request, new ProgressSink(), CancellationToken.None);
        FileOperationOutcome awaitingChild = await gateway.ResumeAsync(Assert.IsInstanceOfType<TransferContinuation>(awaitingRoot.Continuation),
            TransferConflictResponse.Create(TransferConflictDecision.MergeContents, TransferConflictScope.Current), new ProgressSink(), CancellationToken.None);

        FileOperationOutcome result = await gateway.ResumeAsync(Assert.IsInstanceOfType<TransferContinuation>(awaitingChild.Continuation),
            TransferConflictResponse.Create(TransferConflictDecision.Skip, TransferConflictScope.Current), new ProgressSink(), CancellationToken.None);
        return new TransferResultDetail(OperationKind.Move, result);
    }

    private static TransferPreflightOutcome Plan(QueuedFileOperationPort port, FileEntrySnapshot source,
        TransferDirectoryMergeEvidence merge, string completion)
    {
        TransferDirectoryWork.ObservedDirectory work = Assert.IsInstanceOfType<TransferDirectoryWork.ObservedDirectory>(source.DirectoryWork);
        TransferDirectoryEntry sourceRoot = Assert.IsInstanceOfType<TransferDirectoryEntry>(work.Source.Find(source.Path));
        TransferDirectoryEntry copied = work.Source.Root.Children[0];
        TransferDirectoryEntry skipped = work.Source.Root.Children[1];
        TransferDirectoryPlan plan = TransferDirectoryPlan.Create(work.Source, work.Resolution,
            [TransferDirectoryPlanEntry.Merge(sourceRoot, merge.Root),
                TransferDirectoryPlanEntry.Copy(copied, DualPaneTestContext.ParsePath("D:/right/source/copied"), null),
                TransferDirectoryPlanEntry.Skip(skipped, Assert.IsInstanceOfType<TransferConflictChoice>(work.Resolution.Find(skipped.Entry.Path)))]);
        ProviderStepCompletion copyCompletion = completion == "uncertain-copy"
            ? ProviderStepCompletion.Failed(FileOperationFailureKind.Copy) : ProviderStepCompletion.Succeeded;
        ProviderChildReceipt[] children = [.. plan.Entries.Select(entry => ProviderChildReceipt.Create(entry,
            ProviderStepOutcome.Create(entry == plan.Entries[1] ? copyCompletion : ProviderStepCompletion.Succeeded,
                ProviderStepReceipt.Create(entry is TransferDirectoryPlanEntry.NewEntry
                    ? [completion == "uncertain-copy" ? ProviderStepEffectKind.CopyTargetCreationUncertain : ProviderStepEffectKind.CopyTargetCreated] : [], null, []))))];
        port.EnqueueStep(ProviderStepOutcome.Create(copyCompletion, ProviderStepReceipt.Create([], null, [], children)));
        port.EnqueueVerification(snapshot => Verify(snapshot, plan));
        ProviderStepCompletion deletion = completion switch
        {
            "delete-failure" => ProviderStepCompletion.Failed(FileOperationFailureKind.Delete),
            "delete-cancelled" => ProviderStepCompletion.Cancelled,
            _ => ProviderStepCompletion.Succeeded,
        };
        port.EnqueueStep(ProviderStepOutcome.Create(deletion, ProviderStepReceipt.Create([ProviderStepEffectKind.SourcePartiallyDeleted], null, [],
            [ProviderChildReceipt.Create(plan.Entries[1], ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded,
                ProviderStepReceipt.Create([ProviderStepEffectKind.SourceEntryRemoved], null, [])))])));
        return TransferPreflightOutcome.Succeeded([TransferPlanEntry.Transfer(source, plan.Root.Target, plan)]);
    }

    private static CopyVerificationOutcome Verify(FileEntrySnapshot source, TransferDirectoryPlan plan)
    {
        TransferDirectoryPlanEntry copied = plan.Entries[1];
        VerifiedCopyEntry file = VerifiedCopyEntry.File(copied.Source.Entry, Entry(copied.Target.CanonicalText),
            FileContentHash.Create(new string('0', 64)), FileVerificationRequirements.DefaultStream);
        TransferDirectoryPlanEntry.MergedEntry root = Assert.IsInstanceOfType<TransferDirectoryPlanEntry.MergedEntry>(plan.Root);
        VerifiedCopyEntry directory = VerifiedCopyEntry.Directory(root.Source.Entry, root.Binding.Target.Entry,
            [file], VerifiedDirectoryCoverage.FromPlan(plan, root));
        return CopyVerificationOutcome.Succeeded(VerifiedCopyReceipt.Create(source, directory, VerifiedTreeBoundary.Create([], [])));
    }

    private static TransferConflict Conflict(VerifiedEntrySnapshot source, TransferConflictTarget target)
    {
        return TransferConflict.Create(FileEntrySnapshot.Create(source.Path, source.Identity, DeletionCapability.NotRequested, source.ObjectIdentity),
            target, DualPaneTestContext.ParsePath(target.Path.CanonicalText + " (2)"));
    }

    private static TransferDirectoryEntry Child(string path)
    {
        return TransferDirectoryEntry.Create(Entry(path), DirectoryEntryKind.File);
    }

    private static VerifiedEntrySnapshot Entry(string path)
    {
        FileIdentity identity = Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("original:" + path)).Identity;
        return VerifiedEntrySnapshot.Create(DualPaneTestContext.ParsePath(path), identity, FileObjectIdentity.Create("object:" + path));
    }

    private sealed class ProgressSink : IFileOperationProgressObserver
    {
        public void Report(FileOperationProgress progress)
        {
            _ = progress;
        }
    }
}
