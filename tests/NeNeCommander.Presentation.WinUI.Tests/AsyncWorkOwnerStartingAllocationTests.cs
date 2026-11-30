using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves cancellation allocation remains inside starting ownership.</summary>
[TestClass]
public sealed class AsyncWorkOwnerStartingAllocationTests
{
    /// <summary>Supplies ordinary navigation and the sole allowed Escape interrupt.</summary>
    public static IEnumerable<object[]> StartIntents()
    {
        return [[UserIntent.MoveNext], [UserIntent.Escape]];
    }

    /// <summary>Proves Stop during cancellation allocation prevents calling the work factory.</summary>
    [TestMethod]
    [DynamicData(nameof(StartIntents))]
    public async Task StartWhenCancellationFactoryStopsOwnerRejectsUnstartedWork(UserIntent intent)
    {
        bool interrupt = intent == UserIntent.Escape;
        Func<CancellationTokenSource> allocate = static () => new CancellationTokenSource();
        AsyncWorkOwnerStartingTestContext context = new(cancellationFactory: () => allocate());
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        if (interrupt)
        {
            Assert.IsTrue(context.Start(_ => ordinary.Task));
        }
        using CancellationTokenSource cancellation = new();
        Task stopping = Task.CompletedTask;
        bool pendingInside = false;
        bool ownedInside = false;
        int calls = 0;
        allocate = () =>
        {
            ownedInside = context.Owner.HasOwnedWork;
            stopping = context.Owner.StopAsync();
            pendingInside = !stopping.IsCompleted;
            return cancellation;
        };
        Task work(CancellationToken _)
        {
            calls++;
            return Task.CompletedTask;
        }
        bool accepted = interrupt ? context.Interrupt(work) : context.Start(work);
        ordinary.SetResult();
        await context.CompleteAsync(Task.WhenAll(stopping, context.Owner.StopAsync()));

        Assert.IsFalse(accepted);
        Assert.IsTrue(ownedInside);
        Assert.IsTrue(pendingInside);
        Assert.AreEqual(0, calls);
        Assert.AreEqual(interrupt ? 2 : 1, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => _ = cancellation.Token);
    }

    /// <summary>Proves starting ordinary work admits only one Escape and no nested ordinary intent.</summary>
    [TestMethod]
    public async Task StartWhenFactoryReentersAllowsOnlyOneOwnedEscape()
    {
        AsyncWorkOwnerStartingTestContext context = new();
        TaskCompletionSource ordinary = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource interrupt = new(TaskCreationOptions.RunContinuationsAsynchronously);
        bool escapeAccepted = false;
        bool repeatedEscape = true;
        bool otherIntent = true;
        int refusedCalls = 0;
        Task refused(CancellationToken _)
        {
            refusedCalls++;
            return Task.CompletedTask;
        }
        bool accepted = context.Start(_ =>
        {
            otherIntent = context.Owner.TryStartIntent(UserIntent.MoveNext, refused);
            escapeAccepted = context.Interrupt(_ =>
            {
                repeatedEscape = context.Interrupt(refused);
                return interrupt.Task;
            });
            return ordinary.Task;
        });
        ordinary.SetResult();
        interrupt.SetResult();
        await context.CompleteAsync(context.Owner.StopAsync());

        Assert.IsTrue(accepted);
        Assert.IsTrue(escapeAccepted);
        Assert.IsFalse(repeatedEscape);
        Assert.IsFalse(otherIntent);
        Assert.AreEqual(0, refusedCalls);
        Assert.AreEqual(2, context.Disposals);
        Assert.IsFalse(context.Owner.HasOwnedWork);
    }
}
