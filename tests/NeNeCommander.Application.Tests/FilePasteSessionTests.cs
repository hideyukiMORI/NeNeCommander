using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Application.Tests;

/// <summary>Controls acquisition, notification and release without an operating system clipboard.</summary>
[TestClass]
public sealed class FilePasteSessionTests
{
    /// <summary>Escape cancels the owner even if the port returns a valid move after cancellation.</summary>
    [TestMethod]
    public async Task PasteAsyncWhenLateAfterEscapeDrainsWithoutTransferAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        DirectoryListing target = await ListActiveAsync(fixture);
        ScriptedPasteOffer offer = new();
        Task<DualPaneSnapshot> running = PasteAsync(fixture, offer);
        Assert.IsFalse(fixture.Panes.Current.CanInteractWithPanes);
        _ = await HandleAsync(fixture, UserIntent.ActivateOtherPane);
        _ = await PasteAsync(fixture, offer);
        _ = await HandleAsync(fixture, UserIntent.Escape);

        offer.Supply(Request(target, OperationKind.Move));
        _ = await Task.WhenAny(offer.Disposing, running);
        Assert.AreEqual(1, offer.Disposals);
        Assert.IsFalse(running.IsCompleted);
        _ = await HandleAsync(fixture, UserIntent.Copy);
        Assert.IsFalse(fixture.Panes.Current.CanInteractWithPanes);
        offer.Release();
        DualPaneSnapshot finished = await running;

        Assert.AreSame(OperationActivity.Idle, finished.Operation);
        Assert.AreSame(PaneSide.Left, finished.ActiveSide);
        Assert.AreEqual(1, offer.Acquisitions);
        Assert.AreEqual(0, offer.Notifications);
        Assert.IsEmpty(fixture.Port.Calls);
    }

    /// <summary>Replacement of the same listed location invalidates a delayed offer.</summary>
    [TestMethod]
    public async Task PasteAsyncWhenDestinationReloadsRejectsStaleReturnAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        DirectoryListing target = await ListActiveAsync(fixture);
        ScriptedPasteOffer offer = new();
        Task<DualPaneSnapshot> running = PasteAsync(fixture, offer);
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        _ = await fixture.LeftSession.RefreshAsync(CancellationToken.None);

        offer.Release();
        offer.Supply(Request(target, OperationKind.Copy));
        DualPaneSnapshot snapshot = await running;

        Assert.AreSame(OperationActivity.Idle, snapshot.Operation);
        Assert.IsEmpty(fixture.Port.Calls);
        Assert.AreEqual(1, offer.Disposals);
        Assert.AreEqual(0, offer.Notifications);
    }

    /// <summary>Advisory uncertainty cannot erase a verified transfer or trigger a second attempt.</summary>
    [TestMethod]
    [DataRow("copy")]
    [DataRow("move")]
    public async Task PasteAsyncWhenNotificationUncertainPreservesTransferAndRejectsReentryAsync(string action)
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        OperationKind kind = action == "copy" ? OperationKind.Copy : OperationKind.Move;
        ScriptedPasteOffer offer = new();
        if (kind == OperationKind.Move)
        {
            await FileCutTestContext.PublishAsync(fixture, offer);
        }
        DirectoryListing target = await ListActiveAsync(fixture);
        FileOperationRequestAccepted request = Request(target, kind);
        offer.Supply(request);
        EnqueueSuccess(fixture, request, target);

        Task<DualPaneSnapshot> running = PasteAsync(fixture, offer);
        _ = await Task.WhenAny(offer.Called, running);
        Assert.AreSame(OperationActivity.ClipboardPending, fixture.Panes.Current.Operation);
        Assert.AreEqual(1, offer.Notifications);
        Assert.IsFalse(fixture.Panes.Current.CanInteractWithPanes);
        _ = await PasteAsync(fixture, offer);
        _ = await HandleAsync(fixture, UserIntent.ActivateOtherPane);
        offer.Release();
        offer.Report(PasteNotification.Uncertain);
        DualPaneSnapshot snapshot = await running;

        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(snapshot.Operation);
        Assert.AreSame(kind, completed.Kind);
        Assert.IsTrue(completed.IsPasteResult);
        Assert.AreSame(PasteNotification.Uncertain, completed.Notification);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, completed.Outcome.Completion);
        Assert.AreEqual(@"Preflight:D:\target", fixture.Port.Calls[kind == OperationKind.Copy ? 1 : 2]);
        Assert.HasCount(kind == OperationKind.Copy ? 0 : 1, fixture.Port.DeletionModes);
        Assert.HasCount(1, fixture.Port.CopiedSources);
        Assert.AreEqual(1, offer.Acquisitions);
        Assert.AreEqual(1, offer.Disposals);
        Assert.AreEqual(1, offer.Notifications);
        Assert.AreSame(PaneSide.Left, snapshot.ActiveSide);
        Assert.HasCount(kind == OperationKind.Copy ? 2 : 3, fixture.Left.Requests);
    }

    /// <summary>Replayed decisions cannot resume a newer conflict or reacquire the clipboard.</summary>
    [TestMethod]
    public async Task PasteAsyncWhenSkipConflictsAgainRetainsExactOfferUntilFinalDecisionAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer offer = new();
        await FileCutTestContext.PublishAsync(fixture, offer);
        DirectoryListing target = await ListActiveAsync(fixture);
        FileOperationRequestAccepted request = Request(target, OperationKind.Move);
        offer.Supply(request);
        TransferConflict conflict = EnqueueConflict(fixture, request, target);
        // A premature release or notification must fail an assertion even if the port answers immediately.
        offer.Report(PasteNotification.Delivered);
        offer.Release();
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        DualPaneSnapshot paused = await PasteAsync(fixture, offer);
        Assert.AreEqual(0, offer.Disposals);
        OperationAwaitingConflict first = Assert.IsInstanceOfType<OperationAwaitingConflict>(paused.Operation);
        TransferConflict next = TransferConflict.Create(
            TransferConflictTestContext.ResolvedSource(conflict, TransferConflictDecision.Skip),
            TransferConflictTarget.Create(conflict.ExistingTarget, TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Unconfirmed), null),
            conflict.KeepBothCandidate);
        fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([next]));

        UserIntent decision = UserIntent.ResolveConflict(first, TransferConflictDecision.Skip, TransferConflictScope.Current);
        DualPaneSnapshot second = await HandleAsync(fixture, decision);
        OperationAwaitingConflict pending = Assert.IsInstanceOfType<OperationAwaitingConflict>(second.Operation);
        Assert.AreSame(pending, (await HandleAsync(fixture, decision)).Operation);
        Assert.AreEqual(0, offer.Disposals);
        fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Succeeded([TransferPlanEntry.Skip(
            TransferConflictTestContext.ResolvedSource(next, TransferConflictDecision.Skip), next.ExistingTarget)]));
        DualPaneSnapshot result = await HandleAsync(fixture,
            UserIntent.ResolveConflict(pending, TransferConflictDecision.Skip, TransferConflictScope.Current));

        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(result.Operation);
        Assert.IsTrue(completed.IsPasteResult);
        Assert.HasCount(1, completed.Outcome.NotTransferred);
        Assert.AreEqual(1, offer.Acquisitions);
        Assert.AreEqual(1, offer.Disposals);
        Assert.AreEqual(0, offer.Notifications);
        Assert.IsEmpty(fixture.Port.DeletionModes);
    }

    /// <summary>Cancellation inside preflight must reach the gateway and never send a success advisory.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PasteAsyncWhenEscapeDuringInspectionPreservesCancellationAsync()
    {
        DualPaneSessionTestContext? owner = null;
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create(
            ScriptedCallbackPoint.AfterInspection,
            () => _ = owner?.Panes.HandleAsync(UserIntent.Escape, RecordingDualPaneObserver.Create(), CancellationToken.None));
        ScriptedPasteOffer offer = new();
        await FileCutTestContext.PublishAsync(fixture, offer);
        owner = fixture;
        DirectoryListing target = await ListActiveAsync(fixture);
        FileOperationRequestAccepted request = Request(target, OperationKind.Move);
        offer.Supply(request);
        offer.Release();
        EnqueueSuccess(fixture, request, target);

        DualPaneSnapshot result = await PasteAsync(fixture, offer);

        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(result.Operation);
        Assert.AreSame(FileOperationCompletionKind.Cancelled, completed.Outcome.Completion);
        Assert.IsTrue(completed.IsPasteResult);
        Assert.IsEmpty(fixture.Port.DeletionModes);
        Assert.AreEqual(0, offer.Notifications);
        Assert.AreEqual(1, offer.Disposals);
        Assert.IsFalse(fixture.Left.Tokens[^1].IsCancellationRequested);
    }

    /// <summary>Escape abandons the exact awaiting transfer and releases its retained object.</summary>
    [TestMethod]
    public async Task PasteAsyncWhenEscapeAtConflictRetiresOfferAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer offer = new();
        await FileCutTestContext.PublishAsync(fixture, offer);
        DirectoryListing target = await ListActiveAsync(fixture);
        FileOperationRequestAccepted request = Request(target, OperationKind.Move);
        offer.Supply(request);
        _ = EnqueueConflict(fixture, request, target);
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        DualPaneSnapshot paused = await PasteAsync(fixture, offer);
        _ = Assert.IsInstanceOfType<OperationAwaitingConflict>(paused.Operation);
        offer.Release();

        DualPaneSnapshot result = await HandleAsync(fixture, UserIntent.Escape);

        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(result.Operation);
        Assert.AreSame(FileOperationCompletionKind.Cancelled, completed.Outcome.Completion);
        Assert.IsTrue(result.CanInteractWithPanes);
        Assert.AreEqual(0, offer.Notifications);
        Assert.AreEqual(1, offer.Disposals);
        Assert.IsEmpty(fixture.Port.DeletionModes);
    }

    /// <summary>Reject invalid transport data without assigning either transfer kind.</summary>
    [TestMethod]
    public async Task PasteAsyncWhenOfferIsInvalidRefusesBeforeGatewayAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        _ = await ListActiveAsync(fixture);
        ScriptedPasteOffer offer = new();
        offer.Supply(FilePasteRequest.InvalidOffer);
        offer.Release();

        DualPaneSnapshot result = await PasteAsync(fixture, offer);

        OperationRequestRejected rejected = Assert.IsInstanceOfType<OperationRequestRejected>(result.Operation);
        Assert.AreSame(OperationKind.Paste, rejected.Kind);
        Assert.AreSame(FileOperationRequestFailureKind.InvalidOffer, rejected.Failure);
        Assert.IsEmpty(fixture.Port.Calls);
        Assert.AreEqual(0, offer.Notifications);
        Assert.AreEqual(1, offer.Disposals);
    }

    /// <summary>Late cancellation of the advisory cannot roll back the completed move.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PasteAsyncWhenCancelledInsideNotificationReturnsVerifiedOutcomeAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer offer = new();
        await FileCutTestContext.PublishAsync(fixture, offer);
        DirectoryListing target = await ListActiveAsync(fixture);
        FileOperationRequestAccepted request = Request(target, OperationKind.Move);
        offer.Supply(request);
        offer.Release();
        EnqueueSuccess(fixture, request, target);

        Task<DualPaneSnapshot> running = PasteAsync(fixture, offer);
        _ = await Task.WhenAny(offer.Called, running);
        Assert.AreSame(OperationActivity.ClipboardPending, fixture.Panes.Current.Operation);
        Assert.AreEqual(1, offer.Notifications);
        _ = await HandleAsync(fixture, UserIntent.Escape);
        offer.CancelNotification();
        DualPaneSnapshot result = await running;

        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(result.Operation);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, completed.Outcome.Completion);
        Assert.AreSame(FileOperationEffectKind.SourceDeleted, completed.Outcome.Effects[^1].Kind);
        Assert.AreSame(PasteNotification.Uncertain, completed.Notification);
        Assert.HasCount(1, fixture.Port.DeletionModes);
        Assert.AreEqual(1, offer.Notifications);
        Assert.AreEqual(1, offer.Disposals);
        Assert.IsFalse(fixture.Left.Tokens[^1].IsCancellationRequested);
    }

    /// <summary>A cancelled attempt or missing listing cannot acquire a data object.</summary>
    [TestMethod]
    public async Task PasteAsyncWhenNotAdmittedLeavesPortUntouchedAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer offer = new();
        offer.Supply(FilePasteRequest.InvalidOffer);
        offer.Release();

        DualPaneSnapshot empty = await PasteAsync(fixture, offer);
        _ = await ListActiveAsync(fixture);
        DualPaneSnapshot cancelled = await fixture.Panes.PasteAsync(
            offer, RecordingDualPaneObserver.Create(), new CancellationToken(true));

        Assert.AreSame(OperationActivity.Idle, empty.Operation);
        Assert.AreSame(OperationActivity.Idle, cancelled.Operation);
        Assert.AreEqual(0, offer.Acquisitions);
        Assert.AreEqual(0, offer.Disposals);
        Assert.IsEmpty(fixture.Port.Calls);
    }

    /// <summary>A transport defect propagates after the gateway result and refresh have been retained.</summary>
    [TestMethod]
    public async Task PasteAsyncWhenNotificationThrowsRefreshesAndReleasesWithoutRetryAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        DirectoryListing target = await ListActiveAsync(fixture);
        ScriptedPasteOffer offer = new();
        FileOperationRequestAccepted request = Request(target, OperationKind.Copy);
        offer.Supply(request);
        offer.Release();
        offer.FaultNotification();
        EnqueueSuccess(fixture, request, target);

        _ = await Assert.ThrowsExactlyAsync<System.InvalidOperationException>(() => PasteAsync(fixture, offer));

        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(fixture.Panes.Current.Operation);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, completed.Outcome.Completion);
        Assert.HasCount(2, fixture.Left.Requests);
        Assert.AreEqual(1, offer.Notifications);
        Assert.AreEqual(1, offer.Disposals);
        Assert.IsTrue(fixture.Panes.Current.CanInteractWithPanes);
        Assert.HasCount(1, fixture.Port.CopiedSources);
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

    private static FileOperationRequestAccepted Request(DirectoryListing target, OperationKind kind)
    {
        return Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            FilePasteRequest.Create([@"C:\item"], kind, target.Location));
    }

    private static TransferConflict EnqueueConflict(
        DualPaneSessionTestContext fixture, FileOperationRequestAccepted request, DirectoryListing target)
    {
        TransferConflict conflict = TransferConflictTestContext.Conflict(request.Request.Sources[0], target.Location, "item (2)");
        FileInspectionSucceeded inspection = FileCutTestContext.Inspect(request.Request.Sources[0]);
        conflict = TransferConflict.Create(inspection.Snapshot, conflict.Target, conflict.KeepBothCandidate);
        fixture.Port.EnqueueInspection(inspection);
        fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([conflict]));
        return conflict;
    }

    private static void EnqueueSuccess(
        DualPaneSessionTestContext fixture, FileOperationRequestAccepted request, DirectoryListing target)
    {
        ProviderStepOutcome success = ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty);
        fixture.Port.EnqueueInspection(FileCutTestContext.Inspect(request.Request.Sources[0]));
        fixture.Port.EnqueuePreflight(success);
        fixture.Port.EnqueueCopy(success);
        fixture.Port.EnqueueVerification(success);
        fixture.Port.EnqueueDeletion(success);
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
    }
}
