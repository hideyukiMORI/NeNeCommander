using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves synchronous starting failures release captured Stop waiters and allocated resources.</summary>
[TestClass]
public sealed class AsyncWorkOwnerStartingFailureTests
{
    /// <summary>Supplies ordinary navigation and the sole allowed Escape interrupt.</summary>
    public static IEnumerable<object[]> StartIntents()
    {
        return [[UserIntent.MoveNext], [UserIntent.Escape]];
    }

    /// <summary>Proves a failed cancellation factory releases its reservation without false disposal.</summary>
    [TestMethod]
    [DynamicData(nameof(StartIntents))]
    public async Task StartWhenCancellationFactoryFailsAfterStopReleasesStartingRunFromThrownFactory(UserIntent intent)
    {
        bool interrupt = intent == UserIntent.Escape;
        Func<CancellationTokenSource> allocate = static () => new CancellationTokenSource();
        AsyncWorkOwnerStartingTestContext context = new(cancellationFactory: () => allocate());
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        if (interrupt)
        {
            Assert.IsTrue(context.Start(_ => ordinary.Task));
        }
        InvalidOperationException defect = new("Cancellation allocation defect.");
        Task stopping = Task.CompletedTask;
        bool pendingInside = false;
        allocate = () =>
        {
            stopping = context.Owner.StopAsync();
            pendingInside = !stopping.IsCompleted;
            throw defect;
        };
        bool Start()
        {
            return interrupt
                ? context.Interrupt(_ => Task.CompletedTask)
                : context.Start(_ => Task.CompletedTask);
        }
        InvalidOperationException thrown = Assert.ThrowsExactly<InvalidOperationException>(() => Start());
        ordinary.SetResult();
        await context.CompleteAsync(Task.WhenAll(stopping, context.Owner.StopAsync()));

        Assert.IsTrue(pendingInside);
        Assert.AreEqual(interrupt ? 1 : 0, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
        Assert.IsNull(context.Owner.Fault);
        Assert.AreSame(defect, thrown);
    }

    /// <summary>Proves the corresponding rejected factory result follows the same owned cleanup contract.</summary>
    [TestMethod]
    [DynamicData(nameof(StartIntents))]
    public async Task StartWhenCancellationFactoryFailsAfterStopReleasesStartingRunFromNullSource(UserIntent intent)
    {
        bool interrupt = intent == UserIntent.Escape;
        Func<CancellationTokenSource> allocate = static () => new CancellationTokenSource();
        AsyncWorkOwnerStartingTestContext context = new(cancellationFactory: () => allocate());
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        if (interrupt)
        {
            Assert.IsTrue(context.Start(_ => ordinary.Task));
        }
        Task stopping = Task.CompletedTask;
        bool pendingInside = false;
        allocate = () =>
        {
            stopping = context.Owner.StopAsync();
            pendingInside = !stopping.IsCompleted;
            return null!;
        };
        bool Start()
        {
            return interrupt
                ? context.Interrupt(_ => Task.CompletedTask)
                : context.Start(_ => Task.CompletedTask);
        }
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => Start());
        ordinary.SetResult();
        await context.CompleteAsync(Task.WhenAll(stopping, context.Owner.StopAsync()));

        Assert.IsTrue(pendingInside);
        Assert.AreEqual(interrupt ? 1 : 0, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
        Assert.IsNull(context.Owner.Fault);
    }

    /// <summary>Proves a failed work factory retains synchronous failure and disposes its owned token.</summary>
    [TestMethod]
    [DynamicData(nameof(StartIntents))]
    public async Task StartWhenWorkFactoryFailsAfterStopReleasesStartingRunFromThrownFactory(UserIntent intent)
    {
        bool interrupt = intent == UserIntent.Escape;
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        if (interrupt)
        {
            Assert.IsTrue(context.Start(_ => ordinary.Task));
        }
        InvalidOperationException defect = new("Work factory defect.");
        Task stopping = Task.CompletedTask;
        bool pendingInside = false;
        CancellationToken token = default;
        Task Work(CancellationToken cancellation)
        {
            token = cancellation;
            stopping = context.Owner.StopAsync();
            pendingInside = !stopping.IsCompleted;
            throw defect;
        }
        bool Start()
        {
            return interrupt ? context.Interrupt(Work) : context.Start(Work);
        }
        InvalidOperationException thrown = Assert.ThrowsExactly<InvalidOperationException>(() => Start());
        ordinary.SetResult();
        await context.CompleteAsync(Task.WhenAll(stopping, context.Owner.StopAsync()));

        Assert.IsTrue(pendingInside);
        Assert.IsTrue(token.IsCancellationRequested);
        Assert.AreEqual(interrupt ? 2 : 1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
        Assert.IsNull(context.Owner.Fault);
        Assert.AreSame(defect, thrown);
    }

    /// <summary>Proves the corresponding rejected factory result follows the same owned cleanup contract.</summary>
    [TestMethod]
    [DynamicData(nameof(StartIntents))]
    public async Task StartWhenWorkFactoryFailsAfterStopReleasesStartingRunFromNullTask(UserIntent intent)
    {
        bool interrupt = intent == UserIntent.Escape;
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        if (interrupt)
        {
            Assert.IsTrue(context.Start(_ => ordinary.Task));
        }
        Task stopping = Task.CompletedTask;
        bool pendingInside = false;
        CancellationToken token = default;
        Task Work(CancellationToken cancellation)
        {
            token = cancellation;
            stopping = context.Owner.StopAsync();
            pendingInside = !stopping.IsCompleted;
            return null!;
        }
        bool Start()
        {
            return interrupt ? context.Interrupt(Work) : context.Start(Work);
        }
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => Start());
        ordinary.SetResult();
        await context.CompleteAsync(Task.WhenAll(stopping, context.Owner.StopAsync()));

        Assert.IsTrue(pendingInside);
        Assert.IsTrue(token.IsCancellationRequested);
        Assert.AreEqual(interrupt ? 2 : 1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
        Assert.IsNull(context.Owner.Fault);
    }
}
