using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves the shared selection host owns the original window dispatch callback.</summary>
[TestClass]
public sealed class SelectionOrdinaryDispatchTests
{
    /// <summary>Ordinary dispatch waits for actual content drain and invokes its original callback once.</summary>
    [TestMethod]
    public async Task OrdinaryWhenPreviewHeldInvokesOriginalAfterDrainAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> read = await HoldPreviewAsync(context);
        int calls = 0;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.OpenFocused, token =>
        {
            calls++;
            return context.Commander.HandleAsync(UserIntent.OpenFocused, context, token);
        })));
        Assert.AreEqual(0, calls);
        Assert.IsTrue(context.Pane.HasOwnedWork);
        Assert.IsTrue(context.Port.Tokens[0].IsCancellationRequested);
        read.SetResult(ContentPreviewReadOutcome.Cancelled());
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        Assert.AreEqual(1, calls);
        Assert.HasCount(1, context.Launcher.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>A changed captured pane suppresses the original callback after the held read retires.</summary>
    [TestMethod]
    public async Task OrdinaryWhenContextChangesDuringDrainSuppressesCallbackAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> read = await HoldPreviewAsync(context);
        int calls = 0;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.OpenFocused, _ =>
        {
            calls++;
            return Task.CompletedTask;
        })));
        Task change = context.Dispatcher.Invoke(() => context.Commander.HandleAsync(
            UserIntent.ActivateOtherPane, context, CancellationToken.None));
        await context.Dispatcher.CompleteAsync(change);
        read.SetResult(ContentPreviewReadOutcome.Cancelled());
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        Assert.AreEqual(0, calls);
        Assert.AreSame(PaneSide.Right, context.Commander.Current.Panes.ActiveSide);
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>Escape invokes its original interrupt while revoking the dispatch waiting for drain.</summary>
    [TestMethod]
    public async Task OrdinaryWhenEscapeDuringDrainInvokesOnlyInterruptAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> read = await HoldPreviewAsync(context);
        int ordinary = 0;
        int interrupts = 0;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.OpenFocused, _ =>
        {
            ordinary++;
            return Task.CompletedTask;
        })));
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.Escape, token =>
        {
            interrupts++;
            return context.Commander.HandleAsync(UserIntent.Escape, context, token);
        })));
        Assert.AreEqual(1, interrupts);
        Assert.AreEqual(0, ordinary);
        Assert.IsTrue(context.Pane.HasOwnedWork);
        read.SetResult(ContentPreviewReadOutcome.Cancelled());
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        Assert.AreEqual(0, ordinary);
        Assert.AreEqual(1, interrupts);
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>Pane movement invalidates content without waiting for its blocked read.</summary>
    [TestMethod]
    public async Task OrdinaryWhenMovementDuringReadInvokesBeforeDrainAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> read = await HoldPreviewAsync(context);
        int calls = 0;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext, token =>
        {
            calls++;
            return context.Commander.HandleAsync(UserIntent.MoveNext, context, token);
        })));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        Assert.AreEqual(1, calls);
        Assert.IsFalse(read.Task.IsCompleted);
        Assert.IsTrue(context.Port.Tokens[0].IsCancellationRequested);
        read.SetResult(ContentPreviewReadOutcome.Cancelled());
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>Stop cancels but still owns the supplied callback through actual completion.</summary>
    [TestMethod]
    public async Task StopAsyncWhenCallbackHeldRetainsOwnershipThroughCancellationAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource completion = new();
        CancellationToken token = default;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext, captured =>
        {
            token = captured;
            return completion.Task;
        })));
        Task stopping = context.Stop();
        Assert.AreSame(stopping, context.Stop());
        Assert.IsTrue(token.IsCancellationRequested);
        Assert.IsFalse(stopping.IsCompleted);
        Assert.AreEqual(0, context.Finalizations);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Forward(UserIntent.MoveNext)));
        completion.SetCanceled(token);
        await context.Dispatcher.CompleteAsync(stopping);

        Assert.AreEqual(1, context.Finalizations);
        Assert.IsFalse(context.Pane.HasOwnedWork);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>A synchronous callback defect is observed by the sole pane owner and retained at Stop.</summary>
    [TestMethod]
    public async Task OrdinaryWhenCallbackThrowsRetainsExactFailureAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        InvalidOperationException expected = new("Original window callback failed.");
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext, _ => throw expected)));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(() => context.Dispatcher.CompleteAsync(context.Stop()));

        CollectionAssert.AreEqual(new Exception[] { expected }, actual.Flatten().InnerExceptions);
        Assert.HasCount(1, context.Defects);
        Assert.AreEqual(1, context.Finalizations);
    }

    /// <summary>Every exception on a raw callback task survives asynchronous dispatch ownership.</summary>
    [TestMethod]
    public async Task OrdinaryWhenCallbackTaskHasMultipleFaultsRetainsEveryOriginalAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        InvalidOperationException first = new("First window callback failure.");
        InvalidOperationException second = new("Second window callback failure.");
        TaskCompletionSource completion = new();
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext, _ => completion.Task)));
        completion.SetException([first, second]);
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(() => context.Dispatcher.CompleteAsync(context.Stop()));

        CollectionAssert.AreEquivalent(new Exception[] { first, second }, actual.Flatten().InnerExceptions);
        Assert.HasCount(1, context.Defects);
        Assert.AreEqual(1, context.Finalizations);
    }

    /// <summary>Reentrant ordinary work cannot enter while the original callback is starting.</summary>
    [TestMethod]
    public async Task OrdinaryWhenCallbackReentersRejectsCompetingWorkAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        int calls = 0;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext, _ =>
        {
            calls++;
            Assert.IsFalse(context.Forward(UserIntent.MovePrevious));
            return Task.CompletedTask;
        })));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        Assert.AreEqual(1, calls);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>Existing typed palette open, submit and cancel remain inside the supplied dispatch.</summary>
    [TestMethod]
    public async Task OrdinaryWhenPaletteSubmitsUsesOriginalTypedRouteAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Forward(UserIntent.OpenCommandPalette)));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        CommandPaletteOpen open = Assert.IsInstanceOfType<CommandPaletteOpen>(context.Host.State);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Forward(UserIntent.SubmitCommand(open, UserIntent.SelectAll))));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        _ = Assert.IsInstanceOfType<SelectionClosed>(context.Host.State);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Forward(UserIntent.OpenCommandPalette)));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        CommandPaletteOpen reopened = Assert.IsInstanceOfType<CommandPaletteOpen>(context.Host.State);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Forward(UserIntent.CancelCommandPalette(reopened))));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        _ = Assert.IsInstanceOfType<SelectionClosed>(context.Host.State);
        Assert.HasCount(0, context.Defects);
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>Absent callbacks cannot reserve pane ownership or alter the current selection scope.</summary>
    [TestMethod]
    public async Task OrdinaryWhenCallbackAbsentRejectsBeforeAdmissionAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionState before = context.Host.State;
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext, null!)));
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => context.Dispatcher.Invoke(() => context.Host.Escape(null!)));

        Assert.AreSame(before, context.Host.State);
        Assert.IsFalse(context.Pane.HasOwnedWork);
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>External pane work admits only the supplied Escape interrupt and keeps the original task owned.</summary>
    [TestMethod]
    public async Task EscapeWhenExternalPaneWorkHeldInvokesOriginalInterruptAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource completion = new();
        int interrupts = 0;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Pane.TryStart(_ => completion.Task)));
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Escape(_ =>
        {
            interrupts++;
            return Task.CompletedTask;
        })));
        Assert.AreEqual(1, interrupts);
        Assert.IsTrue(context.Pane.HasOwnedWork);
        completion.SetResult();
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>Picker cancellation retires its own scope without calling an unrelated ordinary callback.</summary>
    [TestMethod]
    public async Task EscapeWhenPickerOpenRetiresWithoutOrdinaryDispatchAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        _ = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        int calls = 0;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Escape(_ =>
        {
            calls++;
            return Task.CompletedTask;
        })));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        Assert.AreEqual(0, calls);
        _ = Assert.IsInstanceOfType<SelectionClosed>(context.Host.State);
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>An idle Escape still invokes exactly the original ordinary callback.</summary>
    [TestMethod]
    public async Task EscapeWhenIdleInvokesOriginalCallbackAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        int calls = 0;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Escape(_ =>
        {
            calls++;
            return Task.CompletedTask;
        })));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        Assert.AreEqual(1, calls);
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>A callback without its required task becomes an observed defect without stranding ownership.</summary>
    [TestMethod]
    public async Task OrdinaryWhenCallbackReturnsNoTaskObservesDefectAndDrainsAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext, static _ => null!)));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(() => context.Dispatcher.CompleteAsync(context.Stop()));

        Assert.HasCount(1, actual.Flatten().InnerExceptions);
        _ = Assert.IsInstanceOfType<ArgumentNullException>(actual.Flatten().InnerExceptions[0]);
        Assert.AreEqual(1, context.Finalizations);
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
