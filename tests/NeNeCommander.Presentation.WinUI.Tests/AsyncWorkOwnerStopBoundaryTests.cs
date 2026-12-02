using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves successful, single-failure, and exception-shape boundaries of terminal Stop.</summary>
[TestClass]
public sealed class AsyncWorkOwnerStopBoundaryTests
{
    /// <summary>Proves an interrupt-only failure keeps the original callback aggregate shape.</summary>
    [TestMethod]
    public async Task StopAsyncWhenOnlyInterruptCancellationFailsKeepsItsException()
    {
        InvalidOperationException defect = new("Interrupt cancellation only.");
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource interrupt = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(context.Start(_ => ordinary.Task));
        Assert.IsTrue(context.Interrupt(token =>
        {
            _ = token.Register(() => throw defect);
            return interrupt.Task;
        }));

        Task stopping = context.Owner.StopAsync();
        ordinary.SetResult();
        interrupt.SetResult();
        AggregateException thrown = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => context.CompleteAsync(stopping));

        Assert.HasCount(1, thrown.InnerExceptions);
        Assert.AreSame(defect, thrown.InnerException);
        Assert.AreEqual(2, context.Disposals);
        Assert.AreSame(stopping, context.Owner.StopAsync());
        Assert.IsFalse(context.Owner.TryStart(_ => Task.CompletedTask));
    }

    /// <summary>Proves idle Stop closes admission synchronously and shares its successful terminal task.</summary>
    [TestMethod]
    public async Task StopAsyncWhenIdleSharesTaskAndClosesBothAdmissionRoutesImmediately()
    {
        int allocations = 0;
        AsyncWorkOwnerStartingTestContext context = new(cancellationFactory: () =>
        {
            allocations++;
            return new CancellationTokenSource();
        });

        Task first = context.Owner.StopAsync();
        Task second = context.Owner.StopAsync();
        bool ordinary = context.Start(_ => Task.CompletedTask);
        bool interrupt = context.Owner.TryStartIntent(UserIntent.Escape, _ => Task.CompletedTask);
        await first;

        Assert.AreSame(first, second);
        Assert.AreSame(first, context.Owner.StopAsync());
        Assert.IsFalse(ordinary);
        Assert.IsFalse(interrupt);
        Assert.AreEqual(0, allocations);
        Assert.AreEqual(0, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }

    /// <summary>Proves interrupt cancellation can reenter after an ordinary failure without replacing it.</summary>
    [TestMethod]
    public async Task StopAsyncWhenInterruptCallbackReentersKeepsBothFailures()
    {
        InvalidOperationException ordinaryDefect = new("Ordinary defect before reentry.");
        NotSupportedException interruptDefect = new("Interrupt defect after reentry.");
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource interrupt = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task nested = Task.CompletedTask;
        Assert.IsTrue(context.Start(token =>
        {
            _ = token.Register(() => throw ordinaryDefect);
            return ordinary.Task;
        }));
        Assert.IsTrue(context.Interrupt(token =>
        {
            _ = token.Register(() =>
            {
                nested = context.Owner.StopAsync();
                throw interruptDefect;
            });
            return interrupt.Task;
        }));

        Task stopping = context.Owner.StopAsync();
        ordinary.SetResult();
        interrupt.SetResult();
        AggregateException thrown = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => context.CompleteAsync(stopping));

        Assert.AreSame(stopping, nested);
        Assert.HasCount(2, thrown.Flatten().InnerExceptions);
        CollectionAssert.AreEquivalent(new Exception[] { ordinaryDefect, interruptDefect }, thrown.Flatten().InnerExceptions);
        Assert.AreEqual(2, context.Disposals);
    }

    /// <summary>Proves an empty aggregate callback defect remains present rather than flattening to success.</summary>
    [TestMethod]
    public async Task StopAsyncWhenCallbackThrowsEmptyAggregatePreservesTheExactException()
    {
        AggregateException defect = new();
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(context.Start(token =>
        {
            _ = token.Register(() => throw defect);
            return ordinary.Task;
        }));

        Task stopping = context.Owner.StopAsync();
        ordinary.SetResult();
        AggregateException thrown = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => context.CompleteAsync(stopping));

        Assert.HasCount(1, thrown.InnerExceptions);
        Assert.AreSame(defect, thrown.InnerException);
        Assert.AreEqual(1, context.Disposals);
        Assert.IsNull(context.Owner.Fault);
    }

    /// <summary>Proves callback OperationCanceledException remains a failure of Stop after actual cleanup.</summary>
    [TestMethod]
    public async Task StopAsyncWhenCallbackThrowsCancellationExceptionDoesNotReportSuccess()
    {
        OperationCanceledException defect = new("Cancellation callback defect.");
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(context.Start(token =>
        {
            _ = token.Register(() => throw defect);
            return ordinary.Task;
        }));

        Task stopping = context.Owner.StopAsync();
        ordinary.SetResult();
        AggregateException thrown = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => context.CompleteAsync(stopping));

        Assert.AreSame(defect, thrown.InnerException);
        Assert.IsTrue(stopping.IsFaulted);
        Assert.IsFalse(stopping.IsCanceled);
        Assert.AreEqual(1, context.Disposals);
    }
}
