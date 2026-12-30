using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves one serialized painter preserves fresh state and every deferred rendering outcome.</summary>
[TestClass]
public sealed class CommanderRenderCycleTests
{
    /// <summary>Reconciliation may replace authority before the snapshot is captured for painting.</summary>
    [TestMethod]
    public void RenderWhenReconciliationChangesStateCapturesAfterIt()
    {
        CommanderRenderCycleTestContext context = new();
        CommanderSnapshot latest = CommanderRenderTestContext.CreateSnapshot();
        context.Reconcile = () => context.Current = latest;
        context.Cycle.Render();
        Assert.HasCount(1, context.Painted);
        Assert.AreSame(latest, context.Painted[0]);
        Assert.AreEqual(1, context.Reads);
    }

    /// <summary>Multiple synchronous requests inside painting coalesce into one later, fresh pass.</summary>
    [TestMethod]
    public void RenderWhenPaintingRequestsMoreNeverRecursivelyPaints()
    {
        CommanderRenderCycleTestContext context = new();
        CommanderSnapshot initial = context.Current;
        CommanderSnapshot latest = CommanderRenderTestContext.CreateSnapshot();
        int active = 0;
        int maximum = 0;
        context.Paint = _ =>
        {
            active++;
            maximum = Math.Max(maximum, active);
            if (context.Painted.Count == 1)
            {
                context.Current = latest;
                context.Cycle.Render();
                context.Cycle.Render();
                context.Cycle.Render();
            }
            active--;
        };
        context.Cycle.Render();
        Assert.AreEqual(1, maximum);
        Assert.HasCount(2, context.Painted);
        Assert.AreSame(initial, context.Painted[0]);
        Assert.AreSame(latest, context.Painted[1]);
        Assert.AreEqual(2, context.Reads);
    }

    /// <summary>Every nested asynchronous request stays pending through the final requested pass.</summary>
    [TestMethod]
    public async Task RenderWhenMultipleAsyncRequestsWaitsThroughLaterPaintingAsync()
    {
        CommanderRenderCycleTestContext context = new();
        List<Task> requests = [];
        context.Paint = _ =>
        {
            if (context.Painted.Count == 1)
            {
                requests.Add(context.Cycle.RenderAsync());
                requests.Add(context.Cycle.RenderAsync());
            }
            Assert.HasCount(2, requests);
            Assert.IsFalse(requests[0].IsCompleted);
            Assert.IsFalse(requests[1].IsCompleted);
        };
        context.Cycle.Render();
        await Task.WhenAll(requests);
        Assert.HasCount(2, context.Painted);
    }

    /// <summary>The synchronous caller and both deferred requests receive the same paint failure; a later cycle is clean.</summary>
    [TestMethod]
    public async Task RenderWhenPaintingFailsPreservesFailureForAllRequestsAsync()
    {
        CommanderRenderCycleTestContext context = new();
        InvalidOperationException failure = new("Paint failed.");
        List<Task> requests = [];
        context.Paint = _ =>
        {
            requests.Add(context.Cycle.RenderAsync());
            requests.Add(context.Cycle.RenderAsync());
            throw failure;
        };
        Assert.AreSame(failure, Assert.ThrowsExactly<InvalidOperationException>(context.Cycle.Render));
        foreach (Task request in requests)
        {
            Assert.AreSame(failure, await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => request));
        }
        Assert.HasCount(2, requests);
        context.Paint = static _ => { };
        await context.Cycle.RenderAsync();
        Assert.HasCount(2, context.Painted);
    }

    /// <summary>A later reconciliation failure belongs to an earlier deferred render request too.</summary>
    [TestMethod]
    public async Task RenderWhenLaterReconciliationFailsRetainsItsExactFailureAsync()
    {
        CommanderRenderCycleTestContext context = new();
        InvalidOperationException failure = new("Reconciliation failed.");
        int reconciliations = 0;
        Task? deferred = null;
        context.Reconcile = () =>
        {
            if (++reconciliations == 2)
            {
                throw failure;
            }
        };
        context.Paint = _ => deferred = context.Cycle.RenderAsync();
        Assert.AreSame(failure, Assert.ThrowsExactly<InvalidOperationException>(context.Cycle.Render));
        Assert.IsNotNull(deferred);
        Assert.AreSame(failure, await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => deferred));
        Assert.HasCount(1, context.Painted);
        Assert.AreEqual(1, context.Reads);
    }

    /// <summary>Stop during reconciliation prevents even snapshot capture and suppresses later render requests.</summary>
    [TestMethod]
    public void RenderWhenReconciliationStopsDoesNotCaptureOrPaint()
    {
        CommanderRenderCycleTestContext context = new();
        int reconciliations = 0;
        context.Reconcile = () =>
        {
            reconciliations++;
            context.Stopped = true;
        };
        context.Cycle.Render();
        context.Cycle.Render();
        Assert.HasCount(0, context.Painted);
        Assert.AreEqual(0, context.Reads);
        Assert.AreEqual(1, reconciliations);
    }

    /// <summary>Stop during a frame completes its deferred waiter after that frame and does not start another.</summary>
    [TestMethod]
    public async Task RenderWhenPaintingStopsCompletesPendingFrameWithoutRestartAsync()
    {
        CommanderRenderCycleTestContext context = new();
        Task? deferred = null;
        context.Paint = _ =>
        {
            deferred = context.Cycle.RenderAsync();
            context.Stopped = true;
            context.Cycle.Render();
            Assert.IsFalse(deferred.IsCompleted);
        };
        context.Cycle.Render();
        Assert.IsNotNull(deferred);
        await deferred;
        await context.Cycle.RenderAsync();
        Assert.HasCount(1, context.Painted);
        Assert.AreEqual(1, context.Reads);
    }

    /// <summary>The asynchronous entry returns its exact initial painting failure through its task.</summary>
    [TestMethod]
    public async Task RenderAsyncWhenInitialPaintFailsReturnsFaultedTaskAsync()
    {
        CommanderRenderCycleTestContext context = new();
        InvalidOperationException failure = new("Initial paint failed.");
        context.Paint = _ => throw failure;
        Task rendering = context.Cycle.RenderAsync();
        Assert.AreSame(failure, await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => rendering));
        Assert.HasCount(1, context.Painted);
    }

    /// <summary>Both the synchronous caller and a deferred caller keep the exact cancellation object.</summary>
    [TestMethod]
    public async Task RenderWhenPaintingCancelsPreservesOriginalAndClearsItAsync()
    {
        CommanderRenderCycleTestContext context = new();
        OperationCanceledException cancellation = new("Painting cancelled.");
        Task? deferred = null;
        context.Paint = _ =>
        {
            deferred = context.Cycle.RenderAsync();
            throw cancellation;
        };
        Assert.AreSame(cancellation, Assert.ThrowsExactly<OperationCanceledException>(context.Cycle.Render));
        Assert.IsNotNull(deferred);
        Assert.AreSame(cancellation, await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => deferred));
        Assert.IsTrue(deferred.IsCanceled);
        context.Paint = static _ => { };
        await context.Cycle.RenderAsync();
        Assert.HasCount(2, context.Painted);
    }

    /// <summary>The real render join preserves the existing cancellation classification and original token.</summary>
    [TestMethod]
    public async Task RenderAsyncWhenPaintingCancelsPreservesExistingJoinContractAsync()
    {
        CommanderRenderCycleTestContext context = new();
        using CancellationTokenSource source = new();
        source.Cancel();
        OperationCanceledException cancellation = new("Painting cancelled.", null, source.Token);
        context.Paint = _ => throw cancellation;
        Task rendering = context.Cycle.RenderAsync();
        Task<CommanderSnapshot> joined = CommanderRenderWork.AwaitAsync(Task.FromResult(context.Current), () => rendering);
        Assert.AreSame(cancellation, await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => joined));
        Assert.IsTrue(rendering.IsCanceled);
        Assert.IsTrue(joined.IsCanceled);
        Assert.AreEqual(source.Token, cancellation.CancellationToken);
        Assert.HasCount(1, context.Painted);
    }
}
