using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves both cancel routes publish closed state while their existing work owner is retained.</summary>
[TestClass]
public sealed class SelectionCancellationPublicationTests
{
    /// <summary>A held final paint remains owned after cancellation has closed application state.</summary>
    [TestMethod]
    public async Task EscapeWhenFinalPaintWaitsRetainsOwnedWorkAsync()
    {
        await VerifyPaintWaitAsync(CancelWithEscape);
    }

    /// <summary>Source reconciliation has the same owned final-paint boundary.</summary>
    [TestMethod]
    public async Task ReconcileWhenFinalPaintWaitsRetainsOwnedWorkAsync()
    {
        await VerifyPaintWaitAsync(CancelWithReconciliation);
    }

    private static async Task VerifyPaintWaitAsync(Action<SelectionHostTestContext, SelectionPickerOpen> cancel)
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen open = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        TaskCompletionSource painted = new();
        bool closedPublished = false;
        context.Publish = () =>
        {
            if (context.Host.State is not SelectionClosed)
            {
                return Task.CompletedTask;
            }
            closedPublished = true;
            return painted.Task;
        };
        cancel(context, open);
        await context.Dispatcher.UntilAsync(() => closedPublished);
        Assert.IsTrue(context.Pane.HasOwnedWork);
        Assert.HasCount(0, context.Launcher.Requests);
        painted.SetResult();
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>A final-paint defect reaches the same owner and is not silently lost after cancellation.</summary>
    [TestMethod]
    public async Task EscapeWhenFinalPaintFailsRetainsExactDefectAsync()
    {
        await VerifyPaintFailureAsync(CancelWithEscape);
    }

    /// <summary>Source reconciliation retains its exact final-paint defect.</summary>
    [TestMethod]
    public async Task ReconcileWhenFinalPaintFailsRetainsExactDefectAsync()
    {
        await VerifyPaintFailureAsync(CancelWithReconciliation);
    }

    private static async Task VerifyPaintFailureAsync(Action<SelectionHostTestContext, SelectionPickerOpen> cancel)
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen open = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        InvalidOperationException original = new("Closed picker paint failed.");
        context.Publish = () => context.Host.State is SelectionClosed ? Task.FromException(original) : Task.CompletedTask;
        cancel(context, open);
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        _ = Assert.IsInstanceOfType<SelectionClosed>(context.Host.State);
        Assert.HasCount(1, context.Defects);
        CollectionAssert.Contains(Assert.IsInstanceOfType<AggregateException>(context.Defects[0]).Flatten().InnerExceptions, original);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Launcher.Requests);
    }

    /// <summary>The interrupt retains an unfinished cancellation paint and reports a late failure exactly once.</summary>
    [TestMethod]
    public async Task EscapeWhenPendingPaintOutlivesSubmissionRetainsItsDefectAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> read = new();
        context.Port.Read = (_, _) => read.Task;
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        SelectionPickerOpen open = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, results.Candidates[0], context)));
        TaskCompletionSource painting = new(TaskCreationOptions.RunContinuationsAsynchronously);
        context.Publish = () => context.Host.State is SelectionCancelling ? painting.Task : Task.CompletedTask;

        Assert.IsTrue(context.Dispatcher.Invoke(context.Escape));
        Assert.IsFalse(context.Dispatcher.Invoke(context.Escape));
        read.SetResult(ContentPreviewReadOutcome.Cancelled());
        await context.Dispatcher.UntilAsync(() => context.Host.State is SelectionClosed);
        Assert.IsTrue(context.Pane.HasOwnedWork);
        InvalidOperationException original = new("Pending cancellation paint failed.");
        painting.SetException(original);
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        Assert.HasCount(1, context.Defects);
        CollectionAssert.Contains(Assert.IsInstanceOfType<AggregateException>(context.Defects[0]).Flatten().InnerExceptions, original);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Launcher.Requests);
    }

    private static void CancelWithEscape(SelectionHostTestContext context, SelectionPickerOpen open)
    {
        _ = open;
        Assert.IsTrue(context.Dispatcher.Invoke(context.Escape));
    }

    private static void CancelWithReconciliation(SelectionHostTestContext context, SelectionPickerOpen open)
    {
        _ = context.Dispatcher.Invoke(() =>
        {
            context.Commander.Selection.CancelSelection(open);
            context.Host.Reconcile();
            return true;
        });
    }
}
