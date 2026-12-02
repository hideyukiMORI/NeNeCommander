using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves an injected prematurely disposed cancellation source cannot skip the other run or drain.</summary>
[TestClass]
public sealed class AsyncWorkOwnerStopDisposedSourceTests
{
    /// <summary>Proves the documented disposed-source failure and the interrupt callback failure are both retained.</summary>
    [TestMethod]
    public async Task StopAsyncWhenOrdinarySourceDisposedStillCancelsAndDrainsInterrupt()
    {
        using CancellationTokenSource ordinaryCancellation = new();
        int allocations = 0;
        int interruptCancellations = 0;
        AsyncWorkOwnerStartingTestContext context = new(cancellationFactory: () =>
        {
            allocations++;
            return allocations == 1 ? ordinaryCancellation : new CancellationTokenSource();
        });
        InvalidOperationException interruptDefect = new("Interrupt cancellation after disposed ordinary source.");
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource interrupt = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(context.Start(_ => ordinary.Task));
        Assert.IsTrue(context.Interrupt(token =>
        {
            _ = token.Register(() => { interruptCancellations++; throw interruptDefect; });
            return interrupt.Task;
        }));
        ordinaryCancellation.Dispose();

        Task stopping = context.Owner.StopAsync();
        bool initiallyPending = !stopping.IsCompleted;
        interrupt.SetResult();
        await context.CompleteAsync(context.FirstDisposal);
        bool pendingAfterInterrupt = !stopping.IsCompleted;
        ordinary.SetResult();
        AggregateException thrown = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => context.CompleteAsync(stopping));

        Assert.IsTrue(initiallyPending);
        Assert.IsTrue(pendingAfterInterrupt);
        Assert.HasCount(2, thrown.InnerExceptions);
        _ = Assert.IsInstanceOfType<ObjectDisposedException>(thrown.InnerExceptions[0]);
        AggregateException interruptFailure = Assert.IsInstanceOfType<AggregateException>(thrown.InnerExceptions[1]);
        Assert.AreSame(interruptDefect, interruptFailure.InnerException);
        Assert.AreEqual(1, interruptCancellations);
        Assert.AreEqual(2, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }
}
