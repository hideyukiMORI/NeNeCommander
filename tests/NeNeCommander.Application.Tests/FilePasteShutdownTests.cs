using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Application.Windowing;

namespace NeNeCommander.Application.Tests;

/// <summary>Ordinary close after the host has drained its last admitted pane task.</summary>
[TestClass]
public sealed class FilePasteShutdownTests
{
    /// <summary>A paused paste still owns the native lease even though no pane task remains in flight.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task StopAsyncWhenConflictIsPendingConsumesContinuationAndAwaitsReleaseOnceAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedSettingsStore store = new(SettingsReadOutcome.Absent());
        CommanderSession session = Compose(fixture, store, out DualPaneSession panes);
        ScriptedPasteOffer offer = new();
        OperationAwaitingConflict pending = await PauseAsync(fixture, panes, offer);
        int calls = fixture.Port.Calls.Count;
        Task stopping = session.StopAsync(null, new RecordingCommanderObserver());
        Task duplicate = session.StopAsync(null, new RecordingCommanderObserver());
        Assert.IsTrue(offer.Disposing.IsCompleted);
        Assert.IsFalse(stopping.IsCompleted);
        Assert.IsFalse(duplicate.IsCompleted);
        Assert.IsFalse(panes.Current.CanInteractWithPanes);
        offer.Release();
        await Task.WhenAll(stopping, duplicate);

        OperationCompleted terminal = Assert.IsInstanceOfType<OperationCompleted>(panes.Current.Operation);
        Assert.AreSame(FileOperationCompletionKind.Cancelled, terminal.Outcome.Completion);
        Assert.IsNull(terminal.Notification);
        Assert.IsEmpty(terminal.Outcome.Effects);
        FileOperationOutcome replay = await fixture.Gateway.ResumeAsync(pending.Continuation,
            TransferConflictResponse.Create(TransferConflictDecision.Cancel, TransferConflictScope.Current),
            RecordingFileOperationProgress.Create(), CancellationToken.None);
        Assert.AreSame(FileOperationFailureKind.Reentrant, replay.Failure);
        Assert.AreEqual(calls, fixture.Port.Calls.Count);
        Assert.HasCount(1, fixture.Left.Requests);
        Assert.IsEmpty(fixture.Right.Requests);
        Assert.AreEqual(1, offer.Acquisitions);
        Assert.AreEqual(1, offer.Disposals);
        Assert.AreEqual(0, offer.Notifications);
        Assert.IsEmpty(store.Writes);
    }

    /// <summary>A release defect reaches the close owner only after the final placement write drains.</summary>
    [TestMethod]
    public async Task StopAsyncWhenReleaseFaultsStillDrainsFinalSettingsAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedSettingsStore store = new(SettingsReadOutcome.Absent());
        TaskCompletionSource<SettingsWriteOutcome> write = store.PlanWrite();
        CommanderSession session = Compose(fixture, store, out DualPaneSession panes);
        ScriptedPasteOffer offer = new();
        _ = await PauseAsync(fixture, panes, offer);
        SavedWindowPlacement placement = SavedWindowPlacement.Create(
            WindowBounds.Create(-1200, 40, 1000, 700), WindowPresenterState.Maximized);
        Task stopping = session.StopAsync(placement, new RecordingCommanderObserver());
        offer.FaultRelease();
        await store.WaitForWriteCountAsync(1).WaitAsync(TimeSpan.FromSeconds(15));
        Assert.IsFalse(stopping.IsCompleted);
        write.SetResult(SettingsWriteOutcome.Succeeded());
        InvalidOperationException defect = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => stopping);
        Assert.AreEqual("Release failed.", defect.Message);
        Assert.HasCount(1, store.Writes);
        Assert.AreEqual(1, offer.Disposals);
        Assert.AreEqual(0, offer.Notifications);
        Assert.IsTrue(panes.Current.CanInteractWithPanes);
    }

    /// <summary>Stopping a listed idle session retires clipboard admission without changing the listing.</summary>
    [TestMethod]
    public async Task StopAsyncWhenIdleRejectsLatePublicationAndAcquisitionAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        CommanderSession session = Compose(fixture, new ScriptedSettingsStore(SettingsReadOutcome.Absent()), out DualPaneSession panes);
        DirectoryListing source = DualPaneSessionTestContext.Listing(@"C:\", ("item", DirectoryEntryKind.File));
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(source, null));
        _ = await panes.NavigateAsync(PaneSide.Left, source.Location, CancellationToken.None);
        ScriptedPasteOffer offer = new();
        await session.StopAsync(null, new RecordingCommanderObserver());
        Assert.AreSame(FileClipboardPublication.Refused,
            await panes.PublishAsync(offer, OperationKind.Move, CancellationToken.None));
        _ = await panes.PasteAsync(offer, RecordingDualPaneObserver.Create(), CancellationToken.None);
        Assert.AreEqual(0, offer.Acquisitions);
        Assert.AreEqual(0, offer.Publications);
        Assert.IsEmpty(fixture.Port.Calls);
        Assert.HasCount(1, fixture.Left.Requests);
    }

    /// <summary>A synchronous close callback inside release must join the original drain, including any failure.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [DataRow("released")]
    [DataRow("faulted")]
    public async Task StopClipboardAsyncWhenReleaseReentersSharesThePendingDrainAsync(string outcome)
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        _ = Compose(fixture, new ScriptedSettingsStore(SettingsReadOutcome.Absent()), out DualPaneSession panes);
        Task? nested = null;
        ScriptedPasteOffer offer = new() { DuringRelease = () => nested = panes.StopClipboardAsync() };
        _ = await PauseAsync(fixture, panes, offer);

        Task first = panes.StopClipboardAsync();
        Assert.IsNotNull(nested);
        bool returnedEarly = nested.IsCompleted;
        if (outcome == "released")
        {
            offer.Release();
            await Task.WhenAll(first, nested);
        }
        else
        {
            offer.FaultRelease();
            InvalidOperationException defect = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => first);
            Assert.AreSame(defect, await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => nested));
        }

        Assert.IsFalse(returnedEarly);
        Assert.AreSame(first, nested);
        Assert.AreSame(first, panes.StopClipboardAsync());
        Assert.AreEqual(1, offer.Disposals);
        Assert.AreEqual(0, offer.Notifications);
        Assert.HasCount(1, fixture.Left.Requests);
    }

    private static CommanderSession Compose(
        DualPaneSessionTestContext fixture, ScriptedSettingsStore store, out DualPaneSession panes)
    {
        CommanderSessionTestComposition composition = new(fixture.Left, fixture.Right, fixture.Gateway, store);
        return composition.CreateSession(out panes);
    }

    private static async Task<OperationAwaitingConflict> PauseAsync(
        DualPaneSessionTestContext fixture, DualPaneSession panes, ScriptedPasteOffer offer)
    {
        DirectoryListing target = DualPaneSessionTestContext.Listing(@"D:\target");
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        _ = await panes.NavigateAsync(PaneSide.Left, target.Location, CancellationToken.None);
        FileOperationRequestAccepted request = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            FilePasteRequest.Create([@"C:\item"], OperationKind.Copy, target.Location));
        TransferConflict conflict = TransferConflictTestContext.Conflict(request.Request.Sources[0], target.Location, "item (2)");
        FileInspectionSucceeded inspection = FileCutTestContext.Inspect(request.Request.Sources[0]);
        conflict = TransferConflict.Create(inspection.Snapshot, conflict.Target, conflict.KeepBothCandidate);
        fixture.Port.EnqueueInspection(inspection);
        fixture.Port.EnqueuePreflight(TransferPreflightOutcome.Conflicted([conflict]));
        offer.Supply(request);
        DualPaneSnapshot paused = await panes.PasteAsync(offer, RecordingDualPaneObserver.Create(), CancellationToken.None);
        return Assert.IsInstanceOfType<OperationAwaitingConflict>(paused.Operation);
    }
}
