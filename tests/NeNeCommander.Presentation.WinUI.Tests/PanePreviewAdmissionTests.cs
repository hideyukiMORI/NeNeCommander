using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Checks explicit pane preview admission before the next dispatcher callback.</summary>
[TestClass]
public sealed class PanePreviewAdmissionTests
{
    /// <summary>A held first read is retired and only the latest pending side reaches the reader.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task ToggleFollowingPreviewWhenMovingAcrossPanesDiscardsStaleReadAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> held = new();
        context.Port.Read = (_, _) => held.Task;
        context.Invalidate = context.Host.RefreshFollowingPreview;
        Assert.IsTrue(Toggle(context));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        PanePreviewReceipt first = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Host.CurrentPanePreview);
        Assert.AreEqual("alpha.txt", first.Entry.Name);

        await MoveAsync(context, UserIntent.MoveNext);
        Assert.AreEqual("beta.txt", context.Host.CurrentPanePreview?.Entry.Name);
        Assert.IsTrue(context.Port.Tokens[0].IsCancellationRequested);
        await MoveAsync(context, UserIntent.ActivateOtherPane);
        PanePreviewReceipt final = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Host.CurrentPanePreview);
        Assert.AreEqual("other.txt", final.Entry.Name);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.DismissPanePreview(first)));
        Assert.IsNull(context.Host.CurrentPreview);
        Assert.HasCount(1, context.Port.Requests);
        context.Port.Read = static (_, _) => Task.FromResult(ContentPreviewReadOutcome.NotApplicable(ContentPreviewTargetReason.Directory));
        ContentPreviewReadOutcome late = context.ImageOutcome(context.Port.Requests[0], out PreviewImageLease pixels);
        using PreviewImageLease stale = pixels;
        held.SetResult(late);
        await context.Dispatcher.UntilAsync(() => context.Host.CurrentPreview is not null);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => stale.CopyTo(new byte[4]));
        Assert.HasCount(0, context.Renderer.Inputs);
        Assert.AreSame(final, context.Host.CurrentPanePreview);
        Assert.AreEqual(final.Entry.Path, context.Port.Requests[1].Location);
        Assert.IsFalse(Toggle(context));
        Assert.IsNull(context.Host.CurrentPanePreview);
        await MoveAsync(context, UserIntent.ActivateOtherPane);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(2, context.Port.Requests);
        Assert.HasCount(0, context.Launcher.Requests);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>Unrelated render passes retain the receipt and plain F4 replaces follow with a fixed preview.</summary>
    [TestMethod]
    public async Task RequestPanePreviewWhenFollowingRestoresSingleItemModeAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        context.Invalidate = context.Host.RefreshFollowingPreview;
        Assert.IsTrue(Toggle(context));
        PanePreviewReceipt first = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Host.CurrentPanePreview);
        Assert.AreSame(first, context.Dispatcher.Invoke(() =>
        {
            context.Host.RefreshFollowingPreview();
            return context.Host.CurrentPanePreview;
        }));
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        Assert.IsFalse(context.Host.FollowingPreview);
        Assert.AreNotSame(first, context.Host.CurrentPanePreview);
        await MoveAsync(context, UserIntent.MoveNext);
        Assert.IsNull(context.Host.CurrentPanePreview);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>F3 and shutdown revoke following before a queued callback can publish again.</summary>
    [TestMethod]
    public async Task OpenWhenFollowingYieldsPreviewToThePickerAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        Assert.IsTrue(Toggle(context));
        SelectionPickerOpen open = context.Open();
        Assert.IsFalse(Toggle(context));
        Assert.IsNull(context.Host.CurrentPanePreview);
        Assert.AreSame(open, context.Host.State);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsFalse(Toggle(context));
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>Empty listings retain the mode without reading the other pane until it becomes active.</summary>
    [TestMethod]
    public async Task ToggleFollowingPreviewWhenEmptyWaitsForAnActiveTargetAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        context.Invalidate = context.Host.RefreshFollowingPreview;
        context.EnqueueReveal(@"C:\selection-left", []);
        await MoveAsync(context, UserIntent.Refresh);
        Assert.IsTrue(Toggle(context));
        Assert.IsNull(context.Host.CurrentPanePreview);
        Assert.HasCount(0, context.Port.Requests);
        await MoveAsync(context, UserIntent.ActivateOtherPane);
        Assert.AreEqual("other.txt", context.Host.CurrentPanePreview?.Entry.Name);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsFalse(context.Host.FollowingPreview);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>The existing defect observer receives failures on the posted refresh turn.</summary>
    [TestMethod]
    public async Task ToggleFollowingPreviewWhenRepaintFailsStopsFollowingAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        InvalidOperationException failure = new("Repaint failed.");
        Assert.IsTrue(Toggle(context));
        context.Invalidate = () => throw failure;
        await MoveAsync(context, UserIntent.MoveNext);
        Assert.IsFalse(context.Host.FollowingPreview);
        Assert.AreSame(failure, Assert.IsInstanceOfType<AggregateException>(context.Defects[0]).InnerException);
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    private static bool Toggle(SelectionHostTestContext context)
    {
        return context.Dispatcher.Invoke(() =>
        {
            context.Host.ToggleFollowingPreview();
            return context.Host.FollowingPreview;
        });
    }

    private static async Task MoveAsync(SelectionHostTestContext context, UserIntent intent)
    {
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(intent,
            token => context.Commander.HandleAsync(intent, context, token))));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
    }

    /// <summary>Movement has returned successfully, but its posted cleanup has not run yet.</summary>
    [TestMethod]
    public async Task RequestPanePreviewWhenMovementCompletedReadsOnlyNewFocusAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        Task<CommanderSnapshot>? movement = null;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext,
            token => movement = context.Commander.HandleAsync(UserIntent.MoveNext, context, token))));
        Assert.IsTrue(movement is { IsCompletedSuccessfully: true });

        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        PanePreviewReceipt receipt = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Host.CurrentPanePreview);
        Assert.AreEqual("beta.txt", receipt.Entry.Name);
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count > 0);
        Assert.AreSame(receipt, context.Host.CurrentPanePreview);
        Assert.AreEqual(receipt.Entry.Path, context.Port.Requests[0].Location);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(1, context.Port.Requests);
        Assert.HasCount(0, context.Launcher.Requests);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>A pending move cannot authorize a read or queue one to run against a later focus.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task RequestPanePreviewWhenMovementHeldRejectsWithoutReplayAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource held = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext, _ => held.Task)));
        Assert.IsFalse(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        held.SetResult();
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        Assert.IsNull(context.Host.CurrentPanePreview);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Port.Requests);
    }

    /// <summary>A failed move stays owned through defect observation and never starts a read.</summary>
    [TestMethod]
    public async Task RequestPanePreviewWhenMovementFaultedPreservesFailureAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        InvalidOperationException failure = new("Movement failed.");
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext,
            _ => Task.FromException(failure))));
        Assert.IsFalse(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        Assert.IsTrue(context.Pane.HasOwnedWork);
        AggregateException observed = await SelectionDrainAssertions.ObserveHostAsync(context);
        Assert.AreSame(failure, observed.Flatten().InnerExceptions[0]);
        Assert.HasCount(0, context.Port.Requests);
    }

    /// <summary>Preview cannot enter the move factory or overtake its Escape interrupt.</summary>
    [TestMethod]
    public async Task RequestPanePreviewWhenInterruptHeldRejectsUntilCleanupAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource interrupt = new(TaskCreationOptions.RunContinuationsAsynchronously);
        bool reentered = true;
        bool interrupted = false;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext, _ =>
        {
            reentered = context.Host.RequestPanePreview();
            interrupted = context.Host.Escape(_ => interrupt.Task);
            return Task.CompletedTask;
        })));
        Assert.IsFalse(reentered);
        Assert.IsTrue(interrupted);
        Assert.IsFalse(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        interrupt.SetResult();
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Port.Requests);
    }
}
