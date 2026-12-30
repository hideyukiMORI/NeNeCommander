using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Application.Tests;

/// <summary>Preserves transfer facts across advisory, refresh and release failures.</summary>
[TestClass]
public sealed class FilePasteRetirementTests
{
    /// <summary>Cleanup cannot replace an earlier defect or repeat the same STA failure.</summary>
    [TestMethod]
    [DataRow("release")]
    [DataRow("refresh")]
    [DataRow("both")]
    [DataRow("same")]
    public async Task PasteAsyncWhenRetirementAlsoFailsPreservesEachDefectAsync(string scenario)
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer offer = await PrepareCopyAsync(fixture);
        InvalidOperationException notification = new("Advisory failed.");
        InvalidOperationException refresh = new("Refresh failed.");
        InvalidOperationException release = new("Release failed.");
        offer.FaultNotification(notification);
        if (scenario is "refresh" or "both")
        {
            fixture.Left.EnqueuePending().SetException(refresh);
        }
        else
        {
            EnqueueRefresh(fixture);
        }
        if (scenario == "refresh")
        {
            offer.Release();
        }
        else
        {
            offer.FaultRelease(scenario == "same" ? notification : release);
        }

        await AssertPasteDefectsAsync(PasteAsync(fixture, offer), scenario, [notification, refresh, release]);

        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(fixture.Panes.Current.Operation);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, completed.Outcome.Completion);
        Assert.HasCount(2, fixture.Left.Requests);
        Assert.AreEqual(1, offer.Notifications);
        Assert.AreEqual(1, offer.Disposals);
        if (scenario is "refresh" or "both")
        {
            await RecoverAsync(fixture);
        }
        Assert.IsTrue(fixture.Panes.Current.CanInteractWithPanes);
        Assert.HasCount(1, fixture.Port.CopiedSources);
    }

    private static async Task AssertPasteDefectsAsync(Task paste, string scenario, InvalidOperationException[] faults)
    {
        if (scenario == "same")
        {
            Assert.AreSame(faults[0], await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => paste));
            return;
        }
        AggregateException combined = await Assert.ThrowsExactlyAsync<AggregateException>(() => paste);
        InvalidOperationException[] expected = scenario switch
        {
            "release" => [faults[0], faults[2]],
            "refresh" => [faults[0], faults[1]],
            _ => faults
        };
        CollectionAssert.AreEqual(expected, combined.Flatten().InnerExceptions);
    }

    /// <summary>A refresh failure cannot erase an observed advisory or allow it to be retried.</summary>
    [TestMethod]
    [DataRow("delivered")]
    [DataRow("refused")]
    [DataRow("uncertain")]
    public async Task PasteAsyncWhenRefreshFailsKeepsNotificationAsync(string scenario)
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer offer = await PrepareCopyAsync(fixture);
        PasteNotification expected = scenario switch
        {
            "delivered" => PasteNotification.Delivered,
            "refused" => PasteNotification.Refused,
            _ => PasteNotification.Uncertain
        };
        offer.Report(expected);
        offer.Release();
        InvalidOperationException refresh = new("Refresh failed.");
        fixture.Left.EnqueuePending().SetException(refresh);

        Assert.AreSame(refresh, await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => PasteAsync(fixture, offer)));

        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(fixture.Panes.Current.Operation);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, completed.Outcome.Completion);
        Assert.AreSame(expected, completed.Notification);
        Assert.HasCount(1, fixture.Port.CopiedSources);
        Assert.AreEqual(1, offer.Notifications);
        Assert.AreEqual(1, offer.Disposals);
        await RecoverAsync(fixture);
    }

    /// <summary>Delayed teardown defects belong to the same paste as the failed advisory.</summary>
    [TestMethod]
    public async Task PasteAsyncWhenReleaseFaultsLaterIncludesBothFailuresAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer offer = await PrepareCopyAsync(fixture);
        InvalidOperationException notification = new("Notification failed.");
        InvalidOperationException release = new("Release failed.");
        offer.FaultNotification(notification);
        EnqueueRefresh(fixture);

        Task<DualPaneSnapshot> running = PasteAsync(fixture, offer);
        _ = await Task.WhenAny(offer.Disposing, running);
        Assert.IsTrue(offer.Disposing.IsCompletedSuccessfully);
        Assert.IsFalse(running.IsCompleted);
        Assert.IsFalse(fixture.Panes.Current.CanInteractWithPanes);
        offer.FaultRelease(release);

        AggregateException combined = await Assert.ThrowsExactlyAsync<AggregateException>(() => running);
        CollectionAssert.AreEqual(new[] { notification, release }, combined.Flatten().InnerExceptions);
        Assert.AreEqual(1, offer.Disposals);
        Assert.IsTrue(fixture.Panes.Current.CanInteractWithPanes);
    }

    /// <summary>Cancellation at the last progress callback preserves the copy without notifying its source.</summary>
    [TestMethod]
    public async Task PasteAsyncWhenCancelledAtLastProgressSkipsNotificationAsync()
    {
        using CancellationTokenSource stop = new();
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer offer = await PrepareCopyAsync(fixture);
        offer.Report(PasteNotification.Delivered);
        offer.Release();
        EnqueueRefresh(fixture);

        DualPaneSnapshot result = await fixture.Panes.PasteAsync(offer, new CancelOnProgress(stop), stop.Token);

        Assert.IsTrue(stop.IsCancellationRequested);
        Assert.HasCount(2, fixture.Left.Tokens);
        Assert.IsTrue(fixture.Left.Tokens[1].IsCancellationRequested);
        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(result.Operation);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, completed.Outcome.Completion);
        Assert.IsNull(completed.Notification);
        Assert.AreEqual(0, offer.Notifications);
        Assert.AreEqual(1, offer.Disposals);
        Assert.HasCount(1, fixture.Port.CopiedSources);
    }

    /// <summary>A new Escape during refresh still reaches the current provider and cannot undo the copy.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PasteAsyncWhenEscapeDuringRefreshCancelsOnlyThatReadAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer offer = await PrepareCopyAsync(fixture);
        offer.Report(PasteNotification.Delivered);
        offer.Release();
        TaskCompletionSource<DirectoryReadOutcome> pending = fixture.Left.EnqueuePending();

        Task<DualPaneSnapshot> running = PasteAsync(fixture, offer);
        try
        {
            Assert.HasCount(2, fixture.Left.Tokens);
            Assert.IsFalse(fixture.Left.Tokens[1].IsCancellationRequested);
            Assert.IsFalse(fixture.Panes.Current.CanInteractWithPanes);
            _ = await fixture.Panes.HandleAsync(UserIntent.Escape, RecordingDualPaneObserver.Create(), CancellationToken.None);
            Assert.IsTrue(fixture.Left.Tokens[1].IsCancellationRequested);
            Assert.AreEqual(0, offer.Disposals);
        }
        finally
        {
            pending.SetResult(DirectoryReadOutcome.Cancelled());
        }
        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>((await running).Operation);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, completed.Outcome.Completion);
        Assert.AreSame(PasteNotification.Delivered, completed.Notification);
        Assert.AreEqual(1, offer.Disposals);
        Assert.HasCount(1, fixture.Port.CopiedSources);
    }

    /// <summary>The second pane still reconciles committed effects after a provider defect on the first.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PasteAsyncWhenFirstRefreshFaultsStillReadsSecondPaneAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer offer = await PrepareBothAsync(fixture);
        offer.Report(PasteNotification.Delivered);
        offer.Release();
        InvalidOperationException failure = new("Left failed.");
        TaskCompletionSource<DirectoryReadOutcome> left = fixture.Left.EnqueuePending();
        DirectoryListing fresh = DualPaneSessionTestContext.Listing(@"D:\other", ("fresh.txt", DirectoryEntryKind.File));
        fixture.Right.Enqueue(DirectoryReadOutcome.Succeeded(fresh, null));

        Task<DualPaneSnapshot> paste = PasteAsync(fixture, offer);
        Assert.HasCount(1, fixture.Right.Requests);
        left.SetException(failure);

        Assert.AreSame(failure, await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => paste));
        Assert.HasCount(2, fixture.Right.Requests);
        Assert.AreSame(fresh, Assert.IsInstanceOfType<PaneContentListed>(fixture.Panes.Current.Right.Content).Listing);
        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(fixture.Panes.Current.Operation);
        Assert.AreSame(PasteNotification.Delivered, completed.Notification);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, completed.Outcome.Completion);
        Assert.AreEqual(1, offer.Disposals);
        Assert.HasCount(1, fixture.Port.CopiedSources);
        await RecoverAsync(fixture);
    }

    /// <summary>Independent failures retain phase order, with a repeated provider failure reported only once.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [DataRow("independent")]
    [DataRow("shared")]
    public async Task PasteAsyncWhenBothRefreshesFaultRetainsEveryDefectAsync(string faults)
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer offer = await PrepareBothAsync(fixture);
        InvalidOperationException notification = new("Advisory failed.");
        InvalidOperationException left = new("Left failed.");
        InvalidOperationException right = faults == "shared" ? left : new InvalidOperationException("Right failed.");
        InvalidOperationException release = new("Release failed.");
        offer.FaultNotification(notification);
        offer.FaultRelease(release);
        fixture.Left.EnqueuePending().SetException(left);
        TaskCompletionSource<DirectoryReadOutcome> second = fixture.Right.EnqueuePending();
        second.SetException(right);
        _ = second.Task.Exception;

        AggregateException combined = await Assert.ThrowsExactlyAsync<AggregateException>(() => PasteAsync(fixture, offer));

        Assert.HasCount(2, fixture.Right.Requests);
        Exception[] expected = faults == "shared" ? [notification, left, release] : [notification, left, right, release];
        CollectionAssert.AreEqual(expected, combined.Flatten().InnerExceptions);
        OperationCompleted completed = Assert.IsInstanceOfType<OperationCompleted>(fixture.Panes.Current.Operation);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, completed.Outcome.Completion);
        Assert.AreEqual(1, offer.Notifications);
        Assert.AreEqual(1, offer.Disposals);
        Assert.HasCount(1, fixture.Port.CopiedSources);
    }

    private static async Task<ScriptedPasteOffer> PrepareBothAsync(DualPaneSessionTestContext fixture)
    {
        ScriptedPasteOffer offer = await PrepareCopyAsync(fixture);
        DirectoryListing other = DualPaneSessionTestContext.Listing(@"D:\other");
        fixture.Right.Enqueue(DirectoryReadOutcome.Succeeded(other, null));
        _ = await fixture.Panes.NavigateAsync(PaneSide.Right, other.Location, CancellationToken.None);
        return offer;
    }

    private static async Task<ScriptedPasteOffer> PrepareCopyAsync(DualPaneSessionTestContext fixture)
    {
        DirectoryListing target = DualPaneSessionTestContext.Listing(@"D:\target");
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        _ = await fixture.Panes.NavigateAsync(PaneSide.Left, target.Location, CancellationToken.None);
        FileOperationRequestAccepted request = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            FilePasteRequest.Create([@"C:\item"], OperationKind.Copy, target.Location));
        ScriptedPasteOffer offer = new();
        offer.Supply(request);
        ProviderStepOutcome success = ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty);
        fixture.Port.EnqueueInspection(FileCutTestContext.Inspect(request.Request.Sources[0]));
        fixture.Port.EnqueuePreflight(success);
        fixture.Port.EnqueueCopy(success);
        fixture.Port.EnqueueVerification(success);
        return offer;
    }

    private static void EnqueueRefresh(DualPaneSessionTestContext fixture)
    {
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(DualPaneSessionTestContext.Listing(@"D:\target"), null));
    }

    private static Task<DualPaneSnapshot> PasteAsync(DualPaneSessionTestContext fixture, ScriptedPasteOffer offer)
    {
        return fixture.Panes.PasteAsync(offer, RecordingDualPaneObserver.Create(), CancellationToken.None);
    }

    private static async Task RecoverAsync(DualPaneSessionTestContext fixture)
    {
        _ = Assert.IsInstanceOfType<PaneLoading>(fixture.Panes.Current.Left.Activity);
        DualPaneSnapshot recovered = await fixture.Panes.HandleAsync(
            UserIntent.Escape, RecordingDualPaneObserver.Create(), CancellationToken.None);
        _ = Assert.IsInstanceOfType<PaneReadAbandoned>(recovered.Left.Activity);
        Assert.IsTrue(recovered.CanInteractWithPanes);
    }

    private sealed class CancelOnProgress : IDualPaneProgressObserver
    {
        private readonly CancellationTokenSource _stop;

        internal CancelOnProgress(CancellationTokenSource stop)
        {
            _stop = stop;
        }

        public void OperationProgressed(DualPaneSnapshot snapshot)
        {
            _stop.Cancel();
        }
    }
}
