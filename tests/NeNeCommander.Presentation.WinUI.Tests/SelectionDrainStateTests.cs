using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves terminal-state consumers suppress actions without repeating worker failures.</summary>
[TestClass]
public sealed class SelectionDrainStateTests
{
    /// <summary>A worker fault arriving during drain prevents the ordinary callback without a pane fault.</summary>
    [TestMethod]
    public async Task OrdinaryWhenPreviewFaultsDuringDrainPreventsDispatchWithoutRepublishAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> read = await HoldPreviewAsync(context);
        InvalidOperationException failure = new("Preview failed during ordinary drain.");
        int dispatches = 0;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.OpenFocused, _ =>
        {
            dispatches++;
            return Task.CompletedTask;
        })));
        Assert.AreEqual(0, dispatches);
        read.SetException(failure);
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        _ = await SelectionDrainAssertions.ObserveHostAsync(context);

        Assert.AreEqual(0, dispatches);
        Assert.IsNull(context.Pane.Fault);
        Assert.HasCount(1, context.Defects);
        Assert.AreSame(failure, Assert.IsInstanceOfType<AggregateException>(context.Defects[0]).Flatten().InnerExceptions.Single());
        Assert.AreEqual(1, context.Finalizations);
    }

    /// <summary>A worker fault during submission cancels the pending selection and never launches it.</summary>
    [TestMethod]
    public async Task SubmitWhenPreviewFaultsDuringDrainCancelsPendingWithoutRepublishAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> read = await HoldPreviewAsync(context);
        InvalidOperationException failure = new("Preview failed during submission.");
        SelectionPickerOpen open = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, results.Candidates[0], context)));
        _ = Assert.IsInstanceOfType<PendingSelectionAction>(context.Host.State);
        Assert.HasCount(0, context.Launcher.Requests);
        read.SetException(failure);
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        _ = Assert.IsInstanceOfType<SelectionClosed>(context.Host.State);
        _ = await SelectionDrainAssertions.ObserveHostAsync(context);

        _ = Assert.IsInstanceOfType<SelectionStopped>(context.Host.State);
        Assert.HasCount(0, context.Launcher.Requests);
        Assert.IsNull(context.Pane.Fault);
        Assert.HasCount(1, context.Defects);
        Assert.AreSame(failure, Assert.IsInstanceOfType<AggregateException>(context.Defects[0]).Flatten().InnerExceptions.Single());
        Assert.AreEqual(1, context.Finalizations);
    }

    /// <summary>Independent cancellation and finalization failures retain both originals after real drain.</summary>
    [TestMethod]
    public async Task StopAsyncWhenCancellationAndFinalizeFaultRetainsBothAndDrainsAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        InvalidOperationException cancellation = new("Pane cancellation callback failed.");
        OperationCanceledException finalization = new("Unexpected finalization cancellation.");
        TaskCompletionSource release = new();
        int finalizations = 0;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext, async token =>
        {
            using CancellationTokenRegistration registration = token.Register(() => throw cancellation);
            await release.Task;
        })));
        Task<WorkDrainState> stopping = context.Dispatcher.Invoke(() => context.Host.StopAsync(() =>
        {
            finalizations++;
            throw finalization;
        }));
        Assert.IsFalse(stopping.IsCompleted);
        Assert.AreEqual(0, finalizations);
        release.SetResult();
        AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(() =>
            context.Dispatcher.CompleteAsync(stopping));

        CollectionAssert.AreEquivalent(new Exception[] { cancellation, finalization }, actual.Flatten().InnerExceptions);
        Assert.AreEqual(1, finalizations);
        Assert.IsFalse(context.Pane.HasOwnedWork);
        Assert.IsNull(context.Pane.Fault);
        Assert.HasCount(0, context.Defects);
        Assert.AreSame(stopping, context.Stop());
    }

    private static async Task<TaskCompletionSource<ContentPreviewReadOutcome>> HoldPreviewAsync(SelectionHostTestContext context)
    {
        TaskCompletionSource<ContentPreviewReadOutcome> read = new();
        context.Port.Read = (_, _) => read.Task;
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        return read;
    }
}
