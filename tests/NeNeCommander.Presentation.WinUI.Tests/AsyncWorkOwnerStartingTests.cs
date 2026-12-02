using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves work is owned throughout synchronous factories and direct task completion.</summary>
[TestClass]
public sealed class AsyncWorkOwnerStartingTests
{
    /// <summary>Proves a Stop reentered by an ordinary factory waits for its admitted work.</summary>
    [TestMethod]
    public async Task TryStartWhenFactoryStopsOwnerRetainsStartingWorkUntilCleanup()
    {
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task stopping = Task.CompletedTask;
        CancellationToken token = default;
        bool ownedInsideFactory = false;
        bool pendingInsideFactory = false;

        bool accepted = context.Start(cancellation =>
        {
            token = cancellation;
            ownedInsideFactory = context.Owner.HasOwnedWork;
            stopping = context.Owner.StopAsync();
            pendingInsideFactory = !stopping.IsCompleted;
            return work.Task;
        });
        bool pendingAfterFactory = !stopping.IsCompleted;
        work.SetResult();
        await context.CompleteAsync(Task.WhenAll(stopping, context.Owner.StopAsync()));

        Assert.IsTrue(accepted);
        Assert.IsTrue(ownedInsideFactory);
        Assert.IsTrue(pendingInsideFactory);
        Assert.IsTrue(pendingAfterFactory);
        Assert.IsTrue(token.IsCancellationRequested);
        Assert.AreEqual(1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }

    /// <summary>Proves a nested ordinary start cannot replace the factory currently being admitted.</summary>
    [TestMethod]
    public async Task TryStartWhenFactoryReentersRejectsNestedOrdinaryWork()
    {
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource outer = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource inner = new(TaskCreationOptions.RunContinuationsAsynchronously);
        bool nestedAccepted = false;
        int nestedCalls = 0;

        bool accepted = context.Start(_ =>
        {
            nestedAccepted = context.Owner.TryStart(_ =>
            {
                nestedCalls++;
                return inner.Task;
            });
            return outer.Task;
        });
        outer.SetResult();
        inner.SetResult();
        await context.CompleteAsync(nestedAccepted ? context.SecondDisposal : context.FirstDisposal);
        await context.CompleteAsync(context.Owner.StopAsync());

        Assert.IsTrue(accepted);
        Assert.IsFalse(nestedAccepted);
        Assert.AreEqual(0, nestedCalls);
        Assert.AreEqual(1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }

    /// <summary>Proves a Stop reentered by an Escape factory also drains that starting interrupt.</summary>
    [TestMethod]
    public async Task TryStartIntentWhenInterruptFactoryStopsOwnerRetainsBothRuns()
    {
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource interrupt = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task stopping = Task.CompletedTask;
        CancellationToken interruptToken = default;
        Assert.IsTrue(context.Start(_ => ordinary.Task));

        bool accepted = context.Interrupt(token =>
        {
            interruptToken = token;
            stopping = context.Owner.StopAsync();
            return interrupt.Task;
        });
        ordinary.SetResult();
        await context.Context.NextPosted;
        context.ExecuteOne();
        await context.Context.NextPosted;
        context.ExecuteOne();
        bool pendingAfterOrdinary = !stopping.IsCompleted;
        interrupt.SetResult();
        await context.CompleteAsync(Task.WhenAll(stopping, context.Owner.StopAsync()));

        Assert.IsTrue(accepted);
        Assert.IsTrue(pendingAfterOrdinary);
        Assert.IsTrue(interruptToken.IsCancellationRequested);
        Assert.AreEqual(2, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }

    /// <summary>Proves an actual completed task is replaceable without waiting for its observer post.</summary>
    [TestMethod]
    public async Task TryStartWhenRealTaskJustCompletedAdmitsReplacementImmediately()
    {
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource original = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource replacement = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(context.Start(_ => original.Task));

        original.SetResult();
        bool accepted = context.Start(_ => replacement.Task);
        await context.Context.NextPosted;
        context.ExecuteOne();
        bool replacementOwned = context.Owner.HasOwnedWork;
        replacement.SetResult();
        await context.CompleteAsync(context.Owner.StopAsync());

        Assert.IsTrue(accepted);
        Assert.IsTrue(replacementOwned);
        Assert.AreEqual(2, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }
}
