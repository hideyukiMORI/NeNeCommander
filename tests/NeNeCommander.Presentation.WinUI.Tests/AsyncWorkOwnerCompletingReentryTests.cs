using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves absent work cannot be mistaken for running work during its final cleanup.</summary>
[TestClass]
public sealed class AsyncWorkOwnerCompletingReentryTests
{
    /// <summary>Proves Stop from failed-start disposal waits without cancelling an already disposed token.</summary>
    [TestMethod]
    public async Task StartWhenFailedFactoryDisposalStopsOwnerDrainsWithoutDisposedCancellationFromThrownFactory()
    {
        Func<Task> stop = static () => Task.CompletedTask;
        Task stopping = Task.CompletedTask;
        bool pendingInside = false;
        AsyncWorkOwnerStartingTestContext context = new(cancellationDisposed: () =>
        {
            stopping = stop();
            pendingInside = !stopping.IsCompleted;
        });
        stop = context.Owner.StopAsync;
        InvalidOperationException defect = new("Synchronous factory defect.");
        Task Work(CancellationToken _)
        {
            throw defect;
        }
        InvalidOperationException thrown = Assert.ThrowsExactly<InvalidOperationException>(() => context.Start(Work));
        await context.CompleteAsync(stopping);

        Assert.IsTrue(pendingInside);
        Assert.AreEqual(1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
        Assert.IsNull(context.Owner.Fault);
        Assert.AreSame(defect, thrown);
    }

    /// <summary>Proves the corresponding rejected factory result follows the same owned cleanup contract.</summary>
    [TestMethod]
    public async Task StartWhenFailedFactoryDisposalStopsOwnerDrainsWithoutDisposedCancellationFromNullTask()
    {
        Func<Task> stop = static () => Task.CompletedTask;
        Task stopping = Task.CompletedTask;
        bool pendingInside = false;
        AsyncWorkOwnerStartingTestContext context = new(cancellationDisposed: () =>
        {
            stopping = stop();
            pendingInside = !stopping.IsCompleted;
        });
        stop = context.Owner.StopAsync;
        static Task Work(CancellationToken _)
        {
            return null!;
        }
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => context.Start(Work));
        await context.CompleteAsync(stopping);

        Assert.IsTrue(pendingInside);
        Assert.AreEqual(1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
        Assert.IsNull(context.Owner.Fault);
    }

    /// <summary>Proves Stop repeated from an unstarted allocation's disposal has the same safe drain.</summary>
    [TestMethod]
    public async Task StartWhenAllocationStopsOwnerAndDisposalStopsAgainDrainsBothWaiters()
    {
        Func<Task> stop = static () => Task.CompletedTask;
        Task allocationStop = Task.CompletedTask;
        Task disposalStop = Task.CompletedTask;
        bool pendingAtDisposal = false;
        AsyncWorkOwnerStartingTestContext context = new(
            cancellationFactory: () =>
            {
                allocationStop = stop();
                return new CancellationTokenSource();
            },
            cancellationDisposed: () =>
            {
                disposalStop = stop();
                pendingAtDisposal = !disposalStop.IsCompleted;
            });
        stop = context.Owner.StopAsync;

        bool accepted = context.Start(_ => Task.CompletedTask);
        await context.CompleteAsync(Task.WhenAll(allocationStop, disposalStop));

        Assert.IsFalse(accepted);
        Assert.IsTrue(pendingAtDisposal);
        Assert.AreEqual(1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }

    /// <summary>Proves failed-start cleanup rejects both ordinary work and Escape until final release.</summary>
    [TestMethod]
    public async Task StartWhenFailedFactoryDisposesRejectsBothReentrantRoutesFromThrownFactory()
    {
        Func<bool> ordinary = static () => true;
        Func<bool> interrupt = static () => true;
        bool ordinaryAccepted = true;
        bool interruptAccepted = true;
        int callbacks = 0;
        AsyncWorkOwnerStartingTestContext context = new(cancellationDisposed: () =>
        {
            callbacks++;
            if (callbacks == 1)
            {
                ordinaryAccepted = ordinary();
                interruptAccepted = interrupt();
            }
        });
        ordinary = () => context.Start(_ => Task.CompletedTask);
        interrupt = () => context.Interrupt(_ => Task.CompletedTask);
        InvalidOperationException defect = new("Synchronous factory defect.");
        Task Work(CancellationToken _)
        {
            throw defect;
        }
        InvalidOperationException thrown = Assert.ThrowsExactly<InvalidOperationException>(() => context.Start(Work));
        await context.CompleteAsync(context.Owner.StopAsync());

        Assert.IsFalse(ordinaryAccepted);
        Assert.IsFalse(interruptAccepted);
        Assert.AreEqual(1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
        Assert.AreSame(defect, thrown);
    }

    /// <summary>Proves the corresponding rejected factory result follows the same owned cleanup contract.</summary>
    [TestMethod]
    public async Task StartWhenFailedFactoryDisposesRejectsBothReentrantRoutesFromNullTask()
    {
        Func<bool> ordinary = static () => true;
        Func<bool> interrupt = static () => true;
        bool ordinaryAccepted = true;
        bool interruptAccepted = true;
        int callbacks = 0;
        AsyncWorkOwnerStartingTestContext context = new(cancellationDisposed: () =>
        {
            callbacks++;
            if (callbacks == 1)
            {
                ordinaryAccepted = ordinary();
                interruptAccepted = interrupt();
            }
        });
        ordinary = () => context.Start(_ => Task.CompletedTask);
        interrupt = () => context.Interrupt(_ => Task.CompletedTask);
        static Task Work(CancellationToken _)
        {
            return null!;
        }
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => context.Start(Work));
        await context.CompleteAsync(context.Owner.StopAsync());

        Assert.IsFalse(ordinaryAccepted);
        Assert.IsFalse(interruptAccepted);
        Assert.AreEqual(1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }
}
