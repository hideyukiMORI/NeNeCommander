using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Application.Tests;

/// <summary>Separates owner turns while the pane receives delayed operation results.</summary>
[TestClass]
public sealed class PaneOperationDispatchTests
{
    /// <summary>Cancellation delivered after the owner retires must never touch the disposed attempt.</summary>
    [TestMethod]
    public async Task CancelWhenGatewayHasRetiredDoesNotTargetDisposedAttemptAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        FileInspectionSucceeded inspection = await PrepareDecisionAsync(fixture);
        fixture.Port.EnqueueInspection(inspection);
        OperationActivity published = OperationActivity.Idle;
        PaneOperationSession operations = new(fixture.Gateway, () => fixture.Panes.Current,
            state => published = state, (_, _, _) => Task.CompletedTask);
        FileOperationRequestCreation request = DeleteRequest.Create([inspection.Snapshot.Path], null);

        _ = await operations.StartAsync(OperationKind.Delete, request, RecordingDualPaneObserver.Create(), CancellationToken.None);
        OperationAwaitingConfirmation decision = Assert.IsInstanceOfType<OperationAwaitingConfirmation>(published);
        operations.Cancel();

        Assert.AreSame(decision, published);
        Assert.IsEmpty(fixture.Port.DeletionModes);
    }

    /// <summary>Escape on any running turn must prevent a delayed decision from appearing afterward.</summary>
    [TestMethod]
    [DataRow("copy")]
    [DataRow("move")]
    [DataRow("delete")]
    public async Task HandleAsyncWhenEscapeBeforeDecisionCancelsOnEveryOwnerTurnAsync(string operation)
    {
        for (int turn = 0; ; turn++)
        {
            if (await EscapeBeforeDecisionAsync(operation, turn))
            {
                return;
            }
        }
    }

    private static async Task<bool> EscapeBeforeDecisionAsync(string operation, int turn)
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        FileInspectionSucceeded inspection = await PrepareDecisionAsync(fixture);
        TaskCompletionSource<FileInspectionOutcome> pending = fixture.Port.DelayInspection();
        CapabilityOwnerContext owner = new();
        UserIntent intent = operation switch
        {
            "delete" => UserIntent.Delete,
            "move" => UserIntent.Move,
            _ => UserIntent.Copy
        };
        Task<DualPaneSnapshot> work = StartPostedAsync(owner, () => HandleAsync(fixture, intent));
        pending.SetResult(inspection);
        for (int index = 0; index < turn && !work.IsCompleted; index++)
        {
            await AdvanceAsync(owner, work);
        }
        bool decision = fixture.Panes.Current.Operation is OperationAwaitingConflict or OperationAwaitingConfirmation;
        bool waiting = !work.IsCompleted;
        Assert.IsTrue(decision || waiting);
        _ = await HandleAsync(fixture, UserIntent.Escape);
        while (!work.IsCompleted)
        {
            await AdvanceAsync(owner, work);
        }
        DualPaneSnapshot returned = await work;
        if (waiting)
        {
            Assert.AreSame(fixture.Panes.Current.Operation, returned.Operation, $"Stale decision returned at turn {turn}.");
        }
        Assert.IsTrue(fixture.Panes.Current.CanInteractWithPanes, $"Unexpected decision after Escape at turn {turn}.");
        Assert.IsEmpty(fixture.Port.DeletionModes);
        Assert.IsEmpty(fixture.Port.CopiedSources);
        return decision;
    }

    private static async Task<FileInspectionSucceeded> PrepareDecisionAsync(DualPaneSessionTestContext fixture)
    {
        DirectoryListing left = DualPaneSessionTestContext.Listing(@"C:\left", ("item", DirectoryEntryKind.File));
        DirectoryListing right = DualPaneSessionTestContext.Listing(@"C:\right", ("item", DirectoryEntryKind.File));
        await fixture.ListBothAsync(left, right);
        FileInspectionSucceeded inspection = Assert.IsInstanceOfType<FileInspectionSucceeded>(
            DualPaneSessionTestContext.Inspection(left.Entries[0].Path, DeletionCapability.PermanentOnly));
        TransferConflict conflict = TransferConflictTestContext.Conflict(left.Entries[0].Path, right.Location, "item (2)");
        conflict = TransferConflict.Create(inspection.Snapshot, conflict.Target, conflict.KeepBothCandidate);
        fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([conflict]));
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(left, null));
        fixture.Right.Enqueue(DirectoryReadOutcome.Succeeded(right, null));
        return inspection;
    }

    /// <summary>A retained offer must keep the pane frozen until its release.</summary>
    [TestMethod]
    [DataRow("copy")]
    [DataRow("invalid")]
    public async Task PasteAsyncWhenOwnerPostsBetweenPhasesKeepsPaneFrozenAsync(string reply)
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        FileOperationRequestCreation request = await PrepareAsync(fixture, reply);
        ScriptedPasteOffer offer = new();
        CapabilityOwnerContext owner = new();
        Task<DualPaneSnapshot> work = StartAsync(owner, fixture, offer);
        offer.Report(PasteNotification.Delivered);
        offer.Supply(request);
        bool admitted = false;
        while (!offer.Disposing.IsCompleted && !work.IsCompleted)
        {
            await AdvanceAsync(owner, work);
            if (fixture.Panes.Current.CanInteractWithPanes)
            {
                admitted = true;
                _ = await HandleAsync(fixture, UserIntent.ActivateOtherPane);
            }
        }
        DualPaneSnapshot result = await FinishAsync(owner, offer, work);

        Assert.AreSame(PaneSide.Left, result.ActiveSide);
        Assert.IsFalse(admitted);
        Assert.AreEqual(1, offer.Disposals);
        Assert.IsTrue(result.CanInteractWithPanes);
    }

    /// <summary>Escape after verification but before a queued notification cancels only the remaining work.</summary>
    [TestMethod]
    public async Task PasteAsyncWhenEscapeBetweenTransferAndAdvisorySkipsNotificationAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        FileOperationRequestCreation request = await PrepareAsync(fixture, "copy");
        ScriptedPasteOffer offer = new();
        CapabilityOwnerContext owner = new();
        Task<DualPaneSnapshot> work = StartAsync(owner, fixture, offer);
        offer.Report(PasteNotification.Delivered);
        offer.Supply(request);
        while (fixture.Port.CopiedSources.Count == 0 && !work.IsCompleted)
        {
            await AdvanceAsync(owner, work);
        }
        Assert.AreEqual(0, offer.Notifications);
        _ = await HandleAsync(fixture, UserIntent.Escape);
        DualPaneSnapshot result = await FinishAsync(owner, offer, work);

        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(result.Operation);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, completed.Outcome.Completion);
        Assert.HasCount(1, fixture.Port.CopiedSources);
        Assert.AreEqual(0, offer.Notifications);
        Assert.IsNull(completed.Notification);
        Assert.AreEqual(1, offer.Disposals);
        Assert.HasCount(2, fixture.Left.Tokens);
        Assert.IsFalse(fixture.Left.Tokens[1].IsCancellationRequested);
    }

    /// <summary>Escape cannot disappear while a captured conflict awaits publication.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    public async Task PasteAsyncWhenEscapeAtConflictHandoffRetiresOnceAsync(int extraTurns)
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        FileOperationRequestCreation request = await PrepareAsync(fixture, "conflict");
        ScriptedPasteOffer offer = new();
        CapabilityOwnerContext owner = new();
        Task<DualPaneSnapshot> work = StartAsync(owner, fixture, offer);
        offer.Supply(request);
        offer.Release();
        while (fixture.Port.Calls.Count < 2 && !work.IsCompleted)
        {
            await AdvanceAsync(owner, work);
        }
        for (int turn = 0; turn < extraTurns && !work.IsCompleted; turn++)
        {
            await AdvanceAsync(owner, work);
        }
        _ = await HandleAsync(fixture, UserIntent.Escape);
        while (!work.IsCompleted)
        {
            await AdvanceAsync(owner, work);
        }
        _ = await work;
        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(fixture.Panes.Current.Operation);
        Assert.AreSame(FileOperationCompletionKind.Cancelled, completed.Outcome.Completion);
        Assert.IsEmpty(fixture.Port.CopiedSources);
        Assert.AreEqual(1, offer.Disposals);
        Assert.AreEqual(0, offer.Notifications);
    }

    private static Task<DualPaneSnapshot> StartAsync(
        CapabilityOwnerContext owner, DualPaneSessionTestContext fixture, ScriptedPasteOffer offer)
    {
        return StartPostedAsync(owner, () => fixture.Panes.PasteAsync(offer, RecordingDualPaneObserver.Create(), CancellationToken.None));
    }

    private static Task<DualPaneSnapshot> StartPostedAsync(
        CapabilityOwnerContext owner, Func<Task<DualPaneSnapshot>> start)
    {
        return owner.StartAsync(() =>
        {
            // One serialized queue. A distinct capture forces posting instead of inline continuation.
            SynchronizationContext.SetSynchronizationContext(new PostingView(owner));
            return start();
        });
    }

    private static Task<DualPaneSnapshot> HandleAsync(DualPaneSessionTestContext fixture, UserIntent intent)
    {
        return fixture.Panes.HandleAsync(intent, RecordingDualPaneObserver.Create(), CancellationToken.None);
    }

    private static async Task AdvanceAsync(CapabilityOwnerContext owner, Task work)
    {
        Task posted = owner.Posted;
        _ = await Task.WhenAny(work, posted).WaitAsync(TimeSpan.FromSeconds(15), CancellationToken.None);
        if (posted.IsCompleted)
        {
            owner.Advance();
        }
    }

    private static async Task<DualPaneSnapshot> FinishAsync(
        CapabilityOwnerContext owner, ScriptedPasteOffer offer, Task<DualPaneSnapshot> work)
    {
        offer.Release();
        while (!work.IsCompleted)
        {
            await AdvanceAsync(owner, work);
        }
        return await work;
    }

    private static async Task<FileOperationRequestCreation> PrepareAsync(DualPaneSessionTestContext fixture, string reply)
    {
        DirectoryListing target = DualPaneSessionTestContext.Listing(@"D:\target");
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        _ = await fixture.Panes.NavigateAsync(PaneSide.Left, target.Location, CancellationToken.None);
        if (reply == "invalid")
        {
            return FilePasteRequest.InvalidOffer;
        }
        FileOperationRequestAccepted request = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            FilePasteRequest.Create([@"C:\item"], OperationKind.Copy, target.Location));
        ProviderStepOutcome success = ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty);
        FileInspectionSucceeded inspection = FileCutTestContext.Inspect(request.Request.Sources[0]);
        fixture.Port.EnqueueInspection(inspection);
        if (reply == "conflict")
        {
            TransferConflict conflict = TransferConflictTestContext.Conflict(request.Request.Sources[0], target.Location, "item (2)");
            conflict = TransferConflict.Create(inspection.Snapshot, conflict.Target, conflict.KeepBothCandidate);
            fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([conflict]));
            fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
            return request;
        }
        fixture.Port.EnqueuePreflight(success);
        fixture.Port.EnqueueCopy(success);
        fixture.Port.EnqueueVerification(success);
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        return request;
    }

    private sealed class PostingView : SynchronizationContext
    {
        private readonly CapabilityOwnerContext _owner;

        internal PostingView(CapabilityOwnerContext owner)
        {
            _owner = owner;
        }

        public override void Post(SendOrPostCallback callback, object? state)
        {
            _owner.Post(callback, state);
        }
    }
}
