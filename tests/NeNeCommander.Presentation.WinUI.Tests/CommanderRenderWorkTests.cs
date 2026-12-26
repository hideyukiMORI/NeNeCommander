using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves initial rendering cannot release or hide started coordinator work.</summary>
[TestClass]
public sealed class CommanderRenderWorkTests
{
    /// <summary>Proves initial rendering is synchronous while the exact work result remains pending.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenWorkHeldRendersOnceAndReturnsExactResultAsync()
    {
        CommanderSnapshot expected = CommanderRenderTestContext.CreateSnapshot();
        TaskCompletionSource<CommanderSnapshot> work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        int renders = 0;

        Task<CommanderSnapshot> pending = CommanderRenderWork.AwaitAsync(work.Task, () =>
            {
                renders++;
                return Task.CompletedTask;
            });
        Assert.AreEqual(1, renders);
        Assert.IsFalse(pending.IsCompleted);
        work.SetResult(expected);
        CommanderSnapshot actual = await pending;

        Assert.AreSame(expected, actual);
        Assert.AreEqual(1, renders);
    }

    /// <summary>Proves already-completed work does not omit initial rendering or delay completion.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenWorkAlreadyCompletedRendersAndCompletesSynchronouslyAsync()
    {
        CommanderSnapshot expected = CommanderRenderTestContext.CreateSnapshot();
        int renders = 0;

        Task<CommanderSnapshot> pending = CommanderRenderWork.AwaitAsync(Task.FromResult(expected), () =>
            {
                renders++;
                return Task.CompletedTask;
            });

        Assert.AreEqual(1, renders);
        Assert.IsTrue(pending.IsCompletedSuccessfully);
        Assert.AreSame(expected, await pending);
    }

    /// <summary>Proves a rendering defect waits for actual work and retains its original identity.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenRenderingFaultsWaitsAndPreservesExactErrorAsync()
    {
        InvalidOperationException failure = new("Initial render failed.");
        TaskCompletionSource<CommanderSnapshot> work = new(TaskCreationOptions.RunContinuationsAsynchronously);

        Task<CommanderSnapshot> pending = CommanderRenderWork.AwaitAsync(work.Task, () => throw failure);
        Assert.IsFalse(pending.IsCompleted);
        work.SetResult(CommanderRenderTestContext.CreateSnapshot());
        InvalidOperationException actual = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => pending);

        Assert.AreSame(failure, actual);
    }

    /// <summary>Proves a work-only defect reaches its caller without an aggregate wrapper.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenOnlyWorkFaultsPreservesExactErrorAsync()
    {
        InvalidOperationException failure = new("Coordinator failed.");
        TaskCompletionSource<CommanderSnapshot> work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        int renders = 0;

        Task<CommanderSnapshot> pending = CommanderRenderWork.AwaitAsync(work.Task, () =>
            {
                renders++;
                return Task.CompletedTask;
            });
        work.SetException(failure);
        InvalidOperationException actual = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => pending);

        Assert.AreSame(failure, actual);
        Assert.AreEqual(1, renders);
    }

    /// <summary>Proves both original faults survive the delayed coordinator completion.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenRenderingAndWorkFaultPreservesBothExactErrorsAsync()
    {
        InvalidOperationException renderFailure = new("Initial render failed.");
        InvalidOperationException workFailure = new("Coordinator failed.");
        TaskCompletionSource<CommanderSnapshot> work = new(TaskCreationOptions.RunContinuationsAsynchronously);

        Task<CommanderSnapshot> pending = CommanderRenderWork.AwaitAsync(work.Task, () => throw renderFailure);
        Assert.IsFalse(pending.IsCompleted);
        work.SetException(workFailure);
        AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(() => pending);

        Assert.HasCount(2, actual.InnerExceptions);
        Assert.Contains(renderFailure, actual.InnerExceptions);
        Assert.Contains(workFailure, actual.InnerExceptions);
    }

    /// <summary>Proves already-faulted work still renders and retains every original work fault.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenWorkHasMultipleFaultsPreservesAllErrorsAsync()
    {
        InvalidOperationException first = new("First coordinator failure.");
        InvalidOperationException second = new("Second coordinator failure.");
        TaskCompletionSource<CommanderSnapshot> work = new();
        work.SetException([first, second]);
        int renders = 0;

        AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => CommanderRenderWork.AwaitAsync(work.Task, () =>
            {
                renders++;
                return Task.CompletedTask;
            }));

        Assert.AreEqual(1, renders);
        Assert.HasCount(2, actual.InnerExceptions);
        Assert.AreSame(first, actual.InnerExceptions[0]);
        Assert.AreSame(second, actual.InnerExceptions[1]);
    }

    /// <summary>Proves aggregation retains an original nested aggregate instead of replacing its identity.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenOriginalWorkErrorIsAggregateRetainsExactAggregateAsync()
    {
        InvalidOperationException renderFailure = new("Initial render failed.");
        AggregateException workFailure = new(new InvalidOperationException("Nested coordinator failure."));

        AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => CommanderRenderWork.AwaitAsync(
                Task.FromException<CommanderSnapshot>(workFailure), () => throw renderFailure));

        Assert.HasCount(2, actual.InnerExceptions);
        Assert.Contains(renderFailure, actual.InnerExceptions);
        Assert.Contains(workFailure, actual.InnerExceptions);
    }

    /// <summary>Proves ordinary cancellation stays cancellation with the original token.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenWorkCancelledPreservesCancellationAsync()
    {
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        int renders = 0;
        Task<CommanderSnapshot> pending = CommanderRenderWork.AwaitAsync(
            Task.FromCanceled<CommanderSnapshot>(cancellation.Token), () =>
            {
                renders++;
                return Task.CompletedTask;
            });

        OperationCanceledException actual = await Assert.ThrowsAsync<OperationCanceledException>(() => pending);

        Assert.IsTrue(pending.IsCanceled);
        Assert.AreEqual(cancellation.Token, actual.CancellationToken);
        Assert.AreEqual(1, renders);
    }

    /// <summary>Proves render cancellation cannot mask a coordinator fault.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenRenderingCancelsAndWorkFaultsPreservesWorkFaultAsync()
    {
        OperationCanceledException renderCancellation = new("Rendering cancelled.");
        InvalidOperationException workFailure = new("Coordinator failed.");
        TaskCompletionSource<CommanderSnapshot> work = new(TaskCreationOptions.RunContinuationsAsynchronously);

        Task<CommanderSnapshot> pending = CommanderRenderWork.AwaitAsync(work.Task, () => throw renderCancellation);
        Assert.IsFalse(pending.IsCompleted);
        work.SetException(workFailure);
        InvalidOperationException actual = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => pending);

        Assert.AreSame(workFailure, actual);
        Assert.IsTrue(pending.IsFaulted);
    }

    /// <summary>Proves work cancellation cannot mask the original rendering defect.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenWorkCancelsAndRenderingFaultsPreservesRenderFaultAsync()
    {
        InvalidOperationException renderFailure = new("Initial render failed.");
        TaskCompletionSource<CommanderSnapshot> work = new(TaskCreationOptions.RunContinuationsAsynchronously);

        Task<CommanderSnapshot> pending = CommanderRenderWork.AwaitAsync(work.Task, () => throw renderFailure);
        Assert.IsFalse(pending.IsCompleted);
        work.SetCanceled();
        InvalidOperationException actual = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => pending);

        Assert.AreSame(renderFailure, actual);
        Assert.IsTrue(pending.IsFaulted);
    }

    /// <summary>Proves a cancelled renderer still awaits successful work before reporting cancellation.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenRenderingCancelsWaitsForWorkAsync()
    {
        OperationCanceledException failure = new("Rendering cancelled.");
        TaskCompletionSource<CommanderSnapshot> work = new(TaskCreationOptions.RunContinuationsAsynchronously);

        Task<CommanderSnapshot> pending = CommanderRenderWork.AwaitAsync(work.Task, () => throw failure);
        Assert.IsFalse(pending.IsCompleted);
        work.SetResult(CommanderRenderTestContext.CreateSnapshot());
        OperationCanceledException actual = await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => pending);

        Assert.AreSame(failure, actual);
        Assert.IsTrue(pending.IsCanceled);
    }

    /// <summary>Proves synchronous render reentry may finish work without losing either fault.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenRenderCompletesWorkThenFaultsPreservesBothAsync()
    {
        InvalidOperationException renderFailure = new("Initial render failed.");
        InvalidOperationException workFailure = new("Coordinator failed.");
        TaskCompletionSource<CommanderSnapshot> work = new();

        AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => CommanderRenderWork.AwaitAsync(work.Task, () =>
            {
                work.SetException(workFailure);
                throw renderFailure;
            }));

        Assert.HasCount(2, actual.InnerExceptions);
        Assert.Contains(renderFailure, actual.InnerExceptions);
        Assert.Contains(workFailure, actual.InnerExceptions);
    }

    /// <summary>Proves absent work is rejected before the rendering callback starts.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenWorkAbsentRejectsWithoutRenderingAsync()
    {
        int renders = 0;

        ArgumentNullException actual = await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            () => CommanderRenderWork.AwaitAsync(null!, () =>
            {
                renders++;
                return Task.CompletedTask;
            }));

        Assert.AreEqual("work", actual.ParamName);
        Assert.AreEqual(0, renders);
    }

    /// <summary>Proves the required initial rendering callback cannot be absent.</summary>
    [TestMethod]
    public async Task AwaitAsyncWhenRendererAbsentRejectsAsync()
    {
        ArgumentNullException actual = await Assert.ThrowsExactlyAsync<ArgumentNullException>(
            () => CommanderRenderWork.AwaitAsync(
                Task.FromResult(CommanderRenderTestContext.CreateSnapshot()), null!));

        Assert.AreEqual("renderStarted", actual.ParamName);
    }
}
