using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Checks explicit pane preview admission before the next dispatcher callback.</summary>
[TestClass]
public sealed class PanePreviewAdmissionTests
{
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
