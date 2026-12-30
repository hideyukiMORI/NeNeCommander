using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Application.Tests;

/// <summary>A pending paste belongs to the active listing originally captured before acquisition.</summary>
[TestClass]
public sealed class FilePasteConflictLifetimeTests
{
    /// <summary>Do not apply a decision to a replaced listing, even when the exact same directory is visible again.</summary>
    [TestMethod]
    [DataRow("copy")]
    [DataRow("cut")]
    [DataRow("another-folder")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PasteAsyncWhenListingChangesDuringConflictCancelsWithoutNewPreflightAsync(string scenario)
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer offer = new();
        OperationKind kind = scenario == "cut" ? OperationKind.Move : OperationKind.Copy;
        if (kind == OperationKind.Move)
        {
            await FileCutTestContext.PublishAsync(fixture, offer);
        }
        DirectoryListing target = await ListActiveAsync(fixture);
        TransferConflict conflict = Prepare(fixture, target, offer, kind);
        OperationAwaitingConflict pending = Assert.IsInstanceOfType<OperationAwaitingConflict>((await PasteAsync(fixture, offer)).Operation);
        DirectoryListing replacement = scenario == "another-folder" ? DualPaneSessionTestContext.Listing(@"D:\other") : target;
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(replacement, null));
        PaneSnapshot visible = await fixture.LeftSession.NavigateAsync(replacement.Location, CancellationToken.None);
        int calls = fixture.Port.Calls.Count;
        int reads = fixture.Left.Requests.Count;
        fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Succeeded([TransferPlanEntry.Skip(
            TransferConflictTestContext.ResolvedSource(conflict, TransferConflictDecision.Skip), conflict.ExistingTarget)]));
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(replacement, null));
        offer.Release();

        DualPaneSnapshot result = await HandleAsync(fixture,
            UserIntent.ResolveConflict(pending, TransferConflictDecision.Skip, TransferConflictScope.Current));

        AssertStopped(result, offer);
        Assert.AreEqual(calls, fixture.Port.Calls.Count);
        Assert.AreEqual(reads, fixture.Left.Requests.Count);
        Assert.AreSame(visible, result.Left);
        await AssertConsumedAsync(fixture, pending);
    }

    /// <summary>Retire a stale conflict returned from preflight before asking the user for a decision.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PasteAsyncWhenListingChangesInsidePreflightNeverExposesLateConflictAsync()
    {
        DualPaneSessionTestContext? owner = null;
        Task<PaneSnapshot>? refresh = null;
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create(
            ScriptedCallbackPoint.AfterPreflight, () => refresh = owner?.LeftSession.RefreshAsync(CancellationToken.None));
        owner = fixture;
        DirectoryListing target = await ListActiveAsync(fixture);
        ScriptedPasteOffer offer = new();
        _ = Prepare(fixture, target, offer, OperationKind.Copy);
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        offer.Release();

        DualPaneSnapshot result = await PasteAsync(fixture, offer);

        Assert.IsNotNull(refresh);
        Assert.AreSame(await refresh, result.Left);
        AssertStopped(result, offer);
        Assert.HasCount(2, fixture.Left.Requests);
        Assert.HasCount(2, fixture.Port.Calls);
    }

    /// <summary>An old decision cannot consume a later conflict, even when its listing is no longer current.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PasteAsyncWhenListingChangesAfterSecondConflictOnlyCurrentDecisionCanRetireAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        DirectoryListing target = await ListActiveAsync(fixture);
        ScriptedPasteOffer offer = new();
        TransferConflict conflict = Prepare(fixture, target, offer, OperationKind.Copy);
        OperationAwaitingConflict first = Assert.IsInstanceOfType<OperationAwaitingConflict>((await PasteAsync(fixture, offer)).Operation);
        TransferConflict next = TransferConflict.Create(
            TransferConflictTestContext.ResolvedSource(conflict, TransferConflictDecision.Skip),
            TransferConflictTarget.Create(conflict.ExistingTarget,
                TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Unconfirmed), null),
            conflict.KeepBothCandidate);
        fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([next]));
        UserIntent stale = UserIntent.ResolveConflict(first, TransferConflictDecision.Skip, TransferConflictScope.Current);
        OperationAwaitingConflict second = Assert.IsInstanceOfType<OperationAwaitingConflict>((await HandleAsync(fixture, stale)).Operation);
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        _ = await fixture.LeftSession.RefreshAsync(CancellationToken.None);
        int calls = fixture.Port.Calls.Count;
        Assert.AreSame(second, (await HandleAsync(fixture, stale)).Operation);
        Assert.AreEqual(0, offer.Disposals);
        offer.Release();
        AssertStopped(await HandleAsync(fixture,
            UserIntent.ResolveConflict(second, TransferConflictDecision.Skip, TransferConflictScope.Current)), offer);
        Assert.AreEqual(calls, fixture.Port.Calls.Count);
        await AssertConsumedAsync(fixture, second);
    }

    /// <summary>Once cancelled, the paused request cannot re-enter preflight or refresh its old target.</summary>
    [TestMethod]
    [DataRow("original")]
    [DataRow("decision")]
    public async Task PasteAsyncWhenCancelledWhilePausedRetiresWithoutNewWorkAsync(string phase)
    {
        using CancellationTokenSource stop = new();
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        DirectoryListing target = await ListActiveAsync(fixture);
        ScriptedPasteOffer offer = new();
        _ = Prepare(fixture, target, offer, OperationKind.Copy);
        DualPaneSnapshot paused = await fixture.Panes.PasteAsync(offer, RecordingDualPaneObserver.Create(),
            phase == "original" ? stop.Token : CancellationToken.None);
        OperationAwaitingConflict pending = Assert.IsInstanceOfType<OperationAwaitingConflict>(paused.Operation);
        stop.Cancel();
        offer.Release();
        DualPaneSnapshot result = await fixture.Panes.HandleAsync(
            UserIntent.ResolveConflict(pending, TransferConflictDecision.Skip, TransferConflictScope.Current),
            RecordingDualPaneObserver.Create(), phase == "decision" ? stop.Token : CancellationToken.None);
        AssertStopped(result, offer);
        Assert.AreSame(paused.Left, result.Left);
        Assert.HasCount(1, fixture.Left.Requests);
        Assert.HasCount(2, fixture.Port.Calls);
        await AssertConsumedAsync(fixture, pending);
    }

    private static void AssertStopped(DualPaneSnapshot result, ScriptedPasteOffer offer)
    {
        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(result.Operation);
        Assert.AreSame(FileOperationCompletionKind.Cancelled, completed.Outcome.Completion);
        Assert.IsEmpty(completed.Outcome.Effects);
        Assert.IsEmpty(completed.Outcome.ProviderSteps);
        Assert.IsNull(completed.Notification);
        Assert.AreEqual(1, offer.Acquisitions);
        Assert.AreEqual(1, offer.Disposals);
        Assert.AreEqual(0, offer.Notifications);
    }

    private static async Task AssertConsumedAsync(DualPaneSessionTestContext fixture, OperationAwaitingConflict pending)
    {
        FileOperationOutcome replay = await fixture.Gateway.ResumeAsync(pending.Continuation,
            TransferConflictResponse.Create(TransferConflictDecision.Cancel, TransferConflictScope.Current),
            RecordingFileOperationProgress.Create(), CancellationToken.None);
        Assert.AreSame(FileOperationFailureKind.Reentrant, replay.Failure);
    }

    private static async Task<DirectoryListing> ListActiveAsync(DualPaneSessionTestContext fixture)
    {
        DirectoryListing target = DualPaneSessionTestContext.Listing(@"D:\target");
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        _ = await fixture.Panes.NavigateAsync(PaneSide.Left, target.Location, CancellationToken.None);
        return target;
    }

    private static Task<DualPaneSnapshot> PasteAsync(DualPaneSessionTestContext fixture, ScriptedPasteOffer offer)
    {
        return fixture.Panes.PasteAsync(offer, RecordingDualPaneObserver.Create(), CancellationToken.None);
    }

    private static Task<DualPaneSnapshot> HandleAsync(DualPaneSessionTestContext fixture, UserIntent intent)
    {
        return fixture.Panes.HandleAsync(intent, RecordingDualPaneObserver.Create(), CancellationToken.None);
    }

    private static TransferConflict Prepare(
        DualPaneSessionTestContext fixture, DirectoryListing target, ScriptedPasteOffer offer, OperationKind kind)
    {
        FileOperationRequestAccepted request = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            FilePasteRequest.Create([@"C:\item"], kind, target.Location));
        offer.Supply(request);
        TransferConflict conflict = TransferConflictTestContext.Conflict(request.Request.Sources[0], target.Location, "item (2)");
        FileInspectionSucceeded inspection = FileCutTestContext.Inspect(request.Request.Sources[0]);
        conflict = TransferConflict.Create(inspection.Snapshot, conflict.Target, conflict.KeepBothCandidate);
        fixture.Port.EnqueueInspection(inspection);
        fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([conflict]));
        return conflict;
    }
}
