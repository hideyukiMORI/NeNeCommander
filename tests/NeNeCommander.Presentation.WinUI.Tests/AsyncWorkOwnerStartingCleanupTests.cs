using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves Stop during cleanup closes admission and survives cleanup callback failures.</summary>
[TestClass]
public sealed class AsyncWorkOwnerStartingCleanupTests
{
    /// <summary>Supplies ordinary navigation and the sole allowed Escape interrupt.</summary>
    public static IEnumerable<object[]> StartIntents()
    {
        return [[UserIntent.MoveNext], [UserIntent.Escape]];
    }

    /// <summary>Proves disposal reentry cannot admit a replacement after Stop closes admission.</summary>
    [TestMethod]
    [DynamicData(nameof(StartIntents))]
    public async Task StartWhenPriorDisposalStopsOwnerRejectsReplacement(UserIntent intent)
    {
        bool interrupt = intent == UserIntent.Escape;
        Func<Task> stop = static () => Task.CompletedTask;
        Task stopping = Task.CompletedTask;
        bool pendingInside = false;
        AsyncWorkOwnerStartingTestContext context = new(cancellationDisposed: () =>
        {
            stopping = stop();
            pendingInside |= !stopping.IsCompleted;
        });
        stop = context.Owner.StopAsync;
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        if (interrupt)
        {
            Assert.IsTrue(context.Start(_ => ordinary.Task));
            Assert.IsTrue(context.Interrupt(_ => Task.CompletedTask));
        }
        else
        {
            Assert.IsTrue(context.Start(_ => Task.CompletedTask));
        }
        await context.Context.NextPosted;
        int calls = 0;
        Task replacement(CancellationToken _)
        {
            calls++;
            return Task.CompletedTask;
        }
        bool accepted = interrupt ? context.Interrupt(replacement) : context.Start(replacement);
        ordinary.SetResult();
        await context.CompleteAsync(Task.WhenAll(stopping, context.Owner.StopAsync()));

        Assert.IsFalse(accepted);
        Assert.IsTrue(pendingInside);
        Assert.AreEqual(0, calls);
        Assert.AreEqual(interrupt ? 2 : 1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }

    /// <summary>Proves a failed work factory still releases Stop if the disposal callback also fails.</summary>
    [TestMethod]
    public async Task StartWhenSynchronousCleanupThrowsStillReleasesStopWaiter()
    {
        InvalidOperationException factoryDefect = new("Factory defect.");
        NotSupportedException disposalDefect = new("Disposal callback defect.");
        using CancellationTokenSource cancellation = new();
        AsyncWorkOwnerStartingTestContext context = new(
            cancellationFactory: () => cancellation,
            cancellationDisposed: () => throw disposalDefect);
        Task stopping = Task.CompletedTask;
        bool pendingInside = false;

        NotSupportedException thrown = Assert.ThrowsExactly<NotSupportedException>(() => context.Start(_ =>
        {
            stopping = context.Owner.StopAsync();
            pendingInside = !stopping.IsCompleted;
            throw factoryDefect;
        }));
        await context.CompleteAsync(stopping);

        Assert.AreSame(disposalDefect, thrown);
        Assert.IsTrue(pendingInside);
        Assert.AreEqual(1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
        Assert.IsNull(context.Owner.Fault);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => _ = cancellation.Token);
    }

    /// <summary>Proves a starting cancellation callback defect reaches Stop only after work cleanup.</summary>
    [TestMethod]
    public async Task StartWhenStopCancellationThrowsDrainsStartingWorkBeforeFaulting()
    {
        InvalidOperationException defect = new("Cancellation callback defect.");
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Task stopping = Task.CompletedTask;
        bool pendingInside = false;
        CancellationToken token = default;
        bool accepted = context.Start(cancellation =>
        {
            token = cancellation;
            _ = cancellation.Register(() => throw defect);
            stopping = context.Owner.StopAsync();
            pendingInside = !stopping.IsCompleted;
            return work.Task;
        });
        work.SetResult();
        AggregateException thrown = await Assert.ThrowsExactlyAsync<AggregateException>(
            () => context.CompleteAsync(stopping));

        Assert.IsTrue(accepted);
        Assert.IsTrue(pendingInside);
        Assert.IsTrue(token.IsCancellationRequested);
        Assert.AreSame(defect, thrown.InnerException);
        Assert.AreEqual(1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }
}
