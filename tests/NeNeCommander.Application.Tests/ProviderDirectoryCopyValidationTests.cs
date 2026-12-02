using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves every successful directory provider outcome is checked before verification or source deletion.</summary>
[TestClass]
public sealed class ProviderDirectoryCopyValidationTests
{
    /// <summary>The full original plan accepts created, merged and retained actions in their exact order.</summary>
    [TestMethod]
    public void MatchesWhenCompleteOriginalPlanIsCleanAcceptsIt()
    {
        VerifiedDirectoryTestContext fixture = new();
        ProviderStepReceipt receipt = ProviderDirectoryReceiptTestContext.Success(fixture.Plan);
        Assert.IsTrue(ProviderDirectoryCopyValidation.Matches(fixture.Source, receipt));
        TransferDirectoryPlan overwrites = ProviderDirectoryReceiptTestContext.Overwrites();
        Assert.IsTrue(ProviderDirectoryCopyValidation.Matches(ProviderDirectoryReceiptTestContext.Source(overwrites),
            ProviderDirectoryReceiptTestContext.Success(overwrites)));
    }

    /// <summary>Foreign, reverse-order, duplicated or missing child results cannot authorize later verification/deletion.</summary>
    [TestMethod]
    [DataRow("foreign")]
    [DataRow("reverse")]
    [DataRow("duplicate")]
    [DataRow("missing")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public async Task ExecuteAsyncWhenChildInventoryIsInvalidRetainsEffectsAndStopsBeforeVerification(string defect)
    {
        VerifiedDirectoryTestContext fixture = new();
        ProviderStepReceipt original = ProviderDirectoryReceiptTestContext.Success(fixture.Plan);
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], InvalidChildren(fixture, original, defect));
        ScriptedFileOperationPort port = ScriptedFileOperationPort.Create(null, null);
        TransferExecution execution = Execution(fixture, port);
        port.EnqueueCopy(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, receipt));
        FileOperationOutcome outcome = await execution.ExecuteAsync(fixture.Original.Resolution,
            RecordingFileOperationProgress.Create(), CancellationToken.None);
        Assert.HasCount(1, port.CopiedSources);
        Assert.AreSame(FileOperationFailureKind.ProviderUnavailable, outcome.Failure);
        Assert.AreSame(FileOperationCompletionKind.PartiallyCompleted, outcome.Completion);
        Assert.AreSame(receipt, outcome.ProviderSteps[0].Receipt);
        Assert.IsEmpty(outcome.Effects);
        Assert.IsFalse(port.Calls.Any(call => call.StartsWith("Verify:", System.StringComparison.Ordinal) ||
            call.StartsWith("Delete:", System.StringComparison.Ordinal)));
    }

    /// <summary>Successful overwrite must prove desired content and complete removal of every created artifact.</summary>
    [TestMethod]
    [DataRow("untouched")]
    [DataRow("uncertain-target")]
    [DataRow("unidentified")]
    [DataRow("retained")]
    [DataRow("uncertain-cleanup")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-003")]
    public void MatchesWhenOverwriteSuccessCarriesUncertaintyRejectsIt(string defect)
    {
        TransferDirectoryPlan plan = ProviderDirectoryReceiptTestContext.Overwrites();
        TransferDirectoryPlanEntry entry = plan.Entries[1];
        ProviderTargetObservation target = defect == "untouched" ? ProviderTargetObservation.Untouched(entry.Choice!.Target.OverwriteEvidence!.Target.Observation)
            : defect == "uncertain-target" ? ProviderChildTestContext.Target(entry)
            : ProviderDirectoryReceiptTestContext.Success(entry).Outcome.Receipt.Target!;
        IReadOnlyList<TransferArtifactReceipt> artifacts = Artifacts(defect);
        ProviderChildReceipt child = ProviderChildReceipt.Create(entry, ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded,
            ProviderStepReceipt.Create([], target, artifacts)));
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [],
            [ProviderDirectoryReceiptTestContext.Success(plan.Root), child, ProviderDirectoryReceiptTestContext.Success(plan.Entries[2])]);
        Assert.IsFalse(ProviderDirectoryCopyValidation.Matches(ProviderDirectoryReceiptTestContext.Source(plan), receipt));
        Assert.AreSame(child, receipt.Children[1]);
    }

    /// <summary>A non-directory transfer cannot accept an unrelated directory's child authority.</summary>
    [TestMethod]
    public void MatchesWhenUnplannedSourceClaimsChildrenRejectsThem()
    {
        VerifiedDirectoryTestContext fixture = new();
        Assert.IsFalse(ProviderDirectoryCopyValidation.Matches(fixture.Original.RootConflict.Source,
            ProviderDirectoryReceiptTestContext.Success(fixture.Plan)));
        Assert.IsTrue(ProviderDirectoryCopyValidation.Matches(fixture.Original.RootConflict.Source, ProviderStepReceipt.Empty));
    }

    /// <summary>Uncertain exclusive creation is preserved, but never becomes a fresh conflict continuation or deletion authority.</summary>
    [TestMethod]
    [DataRow("success")]
    [DataRow("failure")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public async Task ExecuteAsyncWhenNativeCreationIsUncertainRetainsItAndStops(string result)
    {
        VerifiedDirectoryTestContext fixture = new();
        List<ProviderChildReceipt> children = [.. ProviderDirectoryReceiptTestContext.Success(fixture.Plan).Children];
        int index = fixture.Plan.Entries.ToList().FindIndex(entry => entry is TransferDirectoryPlanEntry.NewEntry);
        ProviderStepCompletion completion = result == "success" ? ProviderStepCompletion.Succeeded : ProviderStepCompletion.Failed(FileOperationFailureKind.Conflict);
        children[index] = ProviderChildReceipt.Create(fixture.Plan.Entries[index], ProviderStepOutcome.Create(completion,
            ProviderStepReceipt.Create([ProviderStepEffectKind.CopyTargetCreationUncertain], null, [])));
        ProviderStepReceipt receipt = ProviderStepReceipt.Create([], null, [], children);
        ScriptedFileOperationPort port = ScriptedFileOperationPort.Create(null, null);
        TransferExecution execution = Execution(fixture, port);
        port.EnqueueCopy(ProviderStepOutcome.Create(completion, receipt));
        FileOperationOutcome outcome = await execution.ExecuteAsync(fixture.Original.Resolution,
            RecordingFileOperationProgress.Create(), CancellationToken.None);
        Assert.AreEqual(FileOperationCompletionKind.PartiallyCompleted, outcome.Completion);
        Assert.IsNull(outcome.Continuation);
        Assert.AreSame(receipt, outcome.ProviderSteps[0].Receipt);
        Assert.IsEmpty(outcome.Effects);
        Assert.IsFalse(port.Calls.Any(call => call.StartsWith("Verify:", System.StringComparison.Ordinal) ||
            call.StartsWith("Delete:", System.StringComparison.Ordinal)));
    }

    private static IReadOnlyList<ProviderChildReceipt> InvalidChildren(VerifiedDirectoryTestContext fixture, ProviderStepReceipt original, string defect)
    {
        return defect switch
        {
            "foreign" => ProviderDirectoryReceiptTestContext.Success(new VerifiedDirectoryTestContext().Plan).Children,
            "reverse" => original.Children.Reverse().ToList(),
            "duplicate" => [.. original.Children, original.Children[0]],
            _ => original.Children.Take(fixture.Plan.Entries.Count - 1).ToList(),
        };
    }

    private static TransferExecution Execution(VerifiedDirectoryTestContext fixture, ScriptedFileOperationPort port)
    {
        FileSystemPath destination = GatewayTestContext.ParsePath("D:/destination");
        MoveRequest request = Assert.IsInstanceOfType<MoveRequest>(Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            MoveRequest.Create([fixture.Source.Path], destination)).Request);
        FrozenTransfer frozen = FrozenTransfer.Create(request, [fixture.Original.RootConflict.Source], destination)
            .CaptureOriginalTrees(Assert.IsInstanceOfType<ConflictSet>(TransferPreflightOutcome.Conflicted([fixture.Original.RootConflict])));
        port.ObservePreflightSources(sources => port.EnqueuePreflight(TransferPreflightOutcome.Succeeded(
            [TransferPlanEntry.Transfer(sources[0], fixture.Plan.Root.Target, fixture.Plan)])));
        return new TransferExecution(port, frozen, new object());
    }

    private static IReadOnlyList<TransferArtifactReceipt> Artifacts(string defect)
    {
        return defect switch
        {
            "unidentified" => [TransferArtifactReceipt.Unidentified(TransferArtifactRole.OriginalBackup, GatewayTestContext.ParsePath("D:/target/b"))],
            "retained" => [ProviderChildTestContext.Artifact("a")],
            "uncertain-cleanup" => [ReceiptObservationTestContext.Artifact(TransferArtifactRole.OriginalBackup, ArtifactLinkObservation.Uncertain)],
            _ => [],
        };
    }
}
