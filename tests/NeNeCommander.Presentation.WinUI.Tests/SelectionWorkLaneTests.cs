using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves the migrated lane's exact request ownership and complete defect retirement.</summary>
[TestClass]
public sealed class SelectionWorkLaneTests
{
    /// <summary>Proves a cancelled active result retires and only the latest pending reference starts.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task OfferWhenRequestsReplaceHeldWorkPublishesOnlyLatestAsync()
    {
        SelectionTestDispatcher dispatcher = new();
        object first = new();
        object skipped = new();
        object latest = new();
        List<object> starts = [];
        TaskCompletionSource<SelectionWorkCompletion<object, SelectionTestPublication>> held = new();
        using SelectionTestPublication old = new();
        using SelectionTestPublication current = new();
        CancellationToken active = default;
        SelectionWorkLane<object, SelectionTestPublication> lane = dispatcher.Invoke(() =>
            new SelectionWorkLane<object, SelectionTestPublication>((request, token) =>
            {
                starts.Add(request);
                active = token;
                return ReferenceEquals(request, first) ? held.Task : Task.FromResult<SelectionWorkCompletion<object, SelectionTestPublication>>(
                    SelectionWorkCompleted<object, SelectionTestPublication>.Create(request, current));
            }, static () => { }, static () => Task.CompletedTask, static _ => Assert.Fail("No defect expected.")));
        Assert.IsTrue(dispatcher.Invoke(() => lane.Offer(first)));
        await dispatcher.UntilAsync(() => starts.Count == 1);
        Assert.IsTrue(dispatcher.Invoke(() => lane.Offer(skipped)));
        Assert.IsTrue(dispatcher.Invoke(() => lane.Offer(latest)));
        Assert.IsTrue(active.IsCancellationRequested);
        held.SetResult(SelectionWorkCompleted<object, SelectionTestPublication>.Create(first, old));
        await dispatcher.UntilAsync(() => ReferenceEquals(lane.Published, current));
        await dispatcher.CompleteAsync(dispatcher.Invoke(lane.StopAsync));

        CollectionAssert.AreEqual(new[] { first, latest }, starts);
        Assert.AreEqual(0, old.Publications);
        Assert.AreEqual(1, old.Disposals);
        Assert.AreEqual(1, current.Publications);
        Assert.AreEqual(1, current.Disposals);
        Assert.IsFalse(lane.Owner.HasOwnedWork);
    }

    /// <summary>Proves retirement reentry owns the replacement before the outer offer returns.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task OfferWhenRetirementReentersKeepsNestedRequestAsync()
    {
        SelectionTestDispatcher dispatcher = new();
        object first = new();
        object outer = new();
        object inner = new();
        List<object> starts = [];
        using SelectionTestPublication firstPublication = new();
        using SelectionTestPublication lastPublication = new();
        SelectionWorkLane<object, SelectionTestPublication> lane = dispatcher.Invoke(() =>
            new SelectionWorkLane<object, SelectionTestPublication>((request, _) =>
            {
                starts.Add(request);
                return Task.FromResult<SelectionWorkCompletion<object, SelectionTestPublication>>(
                    SelectionWorkCompleted<object, SelectionTestPublication>.Create(request,
                        ReferenceEquals(request, first) ? firstPublication : lastPublication));
            }, static () => { }, static () => Task.CompletedTask, static _ => Assert.Fail("No defect expected.")));
        firstPublication.Retire = () => Assert.IsTrue(lane.Offer(inner));
        Assert.IsTrue(dispatcher.Invoke(() => lane.Offer(first)));
        await dispatcher.UntilAsync(() => firstPublication.Publications == 1);
        Assert.IsTrue(dispatcher.Invoke(() => lane.Offer(outer)));
        Assert.AreSame(inner, lane.Current);
        await dispatcher.UntilAsync(() => lastPublication.Publications == 1);
        await dispatcher.CompleteAsync(dispatcher.Invoke(lane.StopAsync));

        CollectionAssert.AreEqual(new[] { first, inner }, starts);
        Assert.AreEqual(1, firstPublication.Disposals);
        Assert.AreEqual(1, lastPublication.Disposals);
    }

    /// <summary>Proves Stop cannot finish while an already-owned asynchronous publication is held.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task StopAsyncWhenPublicationReentersAndRemainsPendingWaitsForItAsync()
    {
        SelectionTestDispatcher dispatcher = new();
        TaskCompletionSource<bool> held = new();
        using SelectionTestPublication publication = new();
        SelectionWorkLane<object, SelectionTestPublication> lane = dispatcher.Invoke(() =>
            new SelectionWorkLane<object, SelectionTestPublication>((request, _) =>
                Task.FromResult<SelectionWorkCompletion<object, SelectionTestPublication>>(
                    SelectionWorkCompleted<object, SelectionTestPublication>.Create(request, publication)),
                static () => { }, static () => Task.CompletedTask, static _ => Assert.Fail("No defect expected.")));
        Task? stopping = null;
        publication.Publish = () =>
        {
            stopping = lane.StopAsync();
            return held.Task;
        };
        Assert.IsTrue(dispatcher.Invoke(() => lane.Offer(new object())));
        await dispatcher.UntilAsync(() => stopping is not null);
        Assert.IsNotNull(stopping);
        Assert.IsFalse(stopping.IsCompleted);
        Assert.AreEqual(1, publication.Disposals);
        Assert.AreSame(stopping, dispatcher.Invoke(lane.StopAsync));
        held.SetResult(false);
        await dispatcher.CompleteAsync(stopping);

        Assert.AreEqual(1, publication.Disposals);
        Assert.IsNull(lane.Published);
        Assert.IsFalse(lane.Owner.HasOwnedWork);
    }

    /// <summary>Proves cancellation, work and terminal-notice defects all survive actual work drain.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task StopAsyncWhenCallbacksAndWorkFaultPreservesAllOriginalsAsync()
    {
        SelectionTestDispatcher dispatcher = new();
        InvalidOperationException cancellation = new("Cancellation callback.");
        OperationCanceledException work = new("Unexpected producer cancellation.");
        InvalidOperationException notice = new("Terminal notification.");
        TaskCompletionSource released = new();
        List<Exception> observed = [];
        bool started = false;
        SelectionWorkLane<object, SelectionTestPublication> lane = dispatcher.Invoke(() =>
            new SelectionWorkLane<object, SelectionTestPublication>(async (_, token) =>
            {
                using CancellationTokenRegistration registration = token.Register(() => throw cancellation);
                started = true;
                await released.Task;
                throw work;
            }, static () => { }, () => throw notice, observed.Add));
        Assert.IsTrue(dispatcher.Invoke(() => lane.Offer(new object())));
        await dispatcher.UntilAsync(() => started);
        Task stopping = dispatcher.Invoke(lane.StopAsync);
        Assert.IsFalse(stopping.IsCompleted);
        released.SetResult();
        Assert.AreSame(stopping, dispatcher.Invoke(lane.StopAsync));
        AggregateException failures = await SelectionDrainAssertions.ObserveLaneAsync(lane, dispatcher);

        CollectionAssert.AreEquivalent(new Exception[] { cancellation, work, notice }, failures.Flatten().InnerExceptions);
        Assert.HasCount(1, observed);
        Assert.AreSame(lane.Owner.Fault, observed[0]);
        Assert.IsFalse(lane.Owner.HasOwnedWork);
        Assert.IsFalse(dispatcher.Invoke(() => lane.Offer(new object())));
    }

    /// <summary>Proves a foreign completion retires its resource and never publishes it.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task CompleteWhenRequestIsForeignRetiresAndFaultsAsync()
    {
        SelectionTestDispatcher dispatcher = new();
        using SelectionTestPublication publication = new();
        SelectionWorkLane<object, SelectionTestPublication> lane = dispatcher.Invoke(() =>
            new SelectionWorkLane<object, SelectionTestPublication>((_, _) =>
                Task.FromResult<SelectionWorkCompletion<object, SelectionTestPublication>>(
                    SelectionWorkCompleted<object, SelectionTestPublication>.Create(new object(), publication)),
                static () => { }, static () => Task.CompletedTask, static _ => { }));
        Assert.IsTrue(dispatcher.Invoke(() => lane.Offer(new object())));
        await dispatcher.UntilAsync(() => lane.Failure is not null);
        _ = await SelectionDrainAssertions.ObserveLaneAsync(lane, dispatcher);

        Assert.AreEqual(0, publication.Publications);
        Assert.AreEqual(1, publication.Disposals);
        Assert.IsFalse(lane.Owner.HasOwnedWork);
    }
    /// <summary>Proves awaiting a producer task does not collapse its multiple original exceptions.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task CompleteWhenProducerTaskHasMultipleFaultsPreservesEveryOriginalAsync()
    {
        SelectionTestDispatcher dispatcher = new();
        InvalidOperationException first = new("First producer defect.");
        InvalidOperationException second = new("Second producer defect.");
        TaskCompletionSource<SelectionWorkCompletion<object, SelectionTestPublication>> work = new();
        work.SetException([first, second]);
        SelectionWorkLane<object, SelectionTestPublication> lane = dispatcher.Invoke(() =>
            new SelectionWorkLane<object, SelectionTestPublication>((_, _) => work.Task,
                static () => { }, static () => Task.CompletedTask, static _ => { }));
        Assert.IsTrue(dispatcher.Invoke(() => lane.Offer(new object())));
        await dispatcher.UntilAsync(() => lane.Failure is not null);
        AggregateException actual = await SelectionDrainAssertions.ObserveLaneAsync(lane, dispatcher);
        CollectionAssert.AreEquivalent(new[] { first, second }, actual.Flatten().InnerExceptions);
        Assert.IsFalse(lane.Owner.HasOwnedWork);
    }
}
