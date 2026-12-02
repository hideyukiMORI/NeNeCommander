using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves cancellation failures survive ordinary and interrupt drain, including Stop reentry.</summary>
[TestClass]
public sealed class AsyncWorkOwnerStopFailureTests
{
    /// <summary>Proves both cancellation failures survive after both real runs and token disposal finish.</summary>
    [TestMethod]
    public async Task StopAsyncWhenBothCancellationsThrowRetainsBothAfterDrain()
    {
        InvalidOperationException ordinaryDefect = new("Ordinary cancellation defect.");
        NotSupportedException interruptDefect = new("Interrupt cancellation defect.");
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource interrupt = new(TaskCreationOptions.RunContinuationsAsynchronously);
        int cancellations = 0;
        Assert.IsTrue(context.Start(token =>
        {
            _ = token.Register(() => { cancellations++; throw ordinaryDefect; });
            return ordinary.Task;
        }));
        Assert.IsTrue(context.Interrupt(token =>
        {
            _ = token.Register(() => { cancellations++; throw interruptDefect; });
            return interrupt.Task;
        }));

        Task stopping = context.Owner.StopAsync();
        bool pendingBeforeCompletion = !stopping.IsCompleted;
        ordinary.SetResult();
        await context.CompleteAsync(context.FirstDisposal);
        bool pendingAfterOrdinary = !stopping.IsCompleted;
        interrupt.SetResult();
        AggregateException thrown = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => context.CompleteAsync(stopping));

        Assert.AreEqual(2, cancellations);
        Assert.IsTrue(pendingBeforeCompletion);
        Assert.IsTrue(pendingAfterOrdinary);
        Assert.HasCount(2, thrown.Flatten().InnerExceptions);
        CollectionAssert.AreEquivalent(new Exception[] { ordinaryDefect, interruptDefect }, thrown.Flatten().InnerExceptions);
        Assert.AreEqual(2, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
        Assert.IsNull(context.Owner.Fault);
    }

    /// <summary>Proves callback reentry shares the same stop and cannot take another run's failure away.</summary>
    [TestMethod]
    public async Task StopAsyncWhenCancellationReentersRetainsOneSharedOutcome()
    {
        InvalidOperationException ordinaryDefect = new("Reentrant ordinary cancellation defect.");
        NotSupportedException interruptDefect = new("Reentrant interrupt cancellation defect.");
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource interrupt = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task nested = Task.CompletedTask;
        int cancellations = 0;
        Assert.IsTrue(context.Start(token =>
        {
            _ = token.Register(() =>
            {
                cancellations++;
                nested = context.Owner.StopAsync();
                throw ordinaryDefect;
            });
            return ordinary.Task;
        }));
        Assert.IsTrue(context.Interrupt(token =>
        {
            _ = token.Register(() => { cancellations++; throw interruptDefect; });
            return interrupt.Task;
        }));

        Task stopping = context.Owner.StopAsync();
        bool nestedPending = !nested.IsCompleted;
        ordinary.SetResult();
        interrupt.SetResult();
        AggregateException outerFailure = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => context.CompleteAsync(stopping));
        AggregateException nestedFailure = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => context.CompleteAsync(nested));

        Assert.IsTrue(nestedPending);
        Assert.AreSame(stopping, nested);
        Assert.AreSame(stopping, context.Owner.StopAsync());
        Assert.AreSame(outerFailure, nestedFailure);
        Assert.HasCount(2, outerFailure.Flatten().InnerExceptions);
        CollectionAssert.AreEquivalent(new Exception[] { ordinaryDefect, interruptDefect }, outerFailure.Flatten().InnerExceptions);
        Assert.AreEqual(2, cancellations);
        Assert.AreEqual(2, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }

    /// <summary>Proves every callback failure survives even when each run has more than one callback.</summary>
    [TestMethod]
    public async Task StopAsyncWhenEachRunHasMultipleFailuresRetainsEveryCallback()
    {
        InvalidOperationException first = new("Ordinary first.");
        InvalidOperationException second = new("Ordinary second.");
        InvalidOperationException third = new("Interrupt first.");
        InvalidOperationException fourth = new("Interrupt second.");
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource interrupt = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(context.Start(token =>
        {
            _ = token.Register(() => throw first);
            _ = token.Register(() => throw second);
            return ordinary.Task;
        }));
        Assert.IsTrue(context.Interrupt(token =>
        {
            _ = token.Register(() => throw third);
            _ = token.Register(() => throw fourth);
            return interrupt.Task;
        }));

        Task stopping = context.Owner.StopAsync();
        ordinary.SetResult();
        interrupt.SetResult();
        AggregateException thrown = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => context.CompleteAsync(stopping));

        Assert.HasCount(4, thrown.Flatten().InnerExceptions);
        CollectionAssert.AreEquivalent(new Exception[] { first, second, third, fourth }, thrown.Flatten().InnerExceptions);
        Assert.AreEqual(2, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }
}
