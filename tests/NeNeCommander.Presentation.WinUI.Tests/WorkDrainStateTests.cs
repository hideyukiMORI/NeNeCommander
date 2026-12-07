using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Compares a drain-state contract against actual owned work and the normal-close consumer.</summary>
[TestClass]
public sealed class WorkDrainStateTests
{
    /// <summary>Proves an observed worker defect withholds close without a second fatal publication.</summary>
    [TestMethod]
    public async Task RequestCloseAfterWorkerDefectUsesDrainStateWithoutRepublishing()
    {
        InvalidOperationException defect = new("Worker defect.");
        List<Exception> observed = [];
        AsyncWorkOwnerStartingTestContext pane = new(defectObserver: observed.Add);
        TaskCompletionSource work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(pane.Start(_ => work.Task));
        Task<WorkDrainState> stopping = pane.Owner.StopAsync();
        work.SetException(defect);
        await pane.CompleteAsync(stopping);
        WorkDrainState state = await stopping;
        int closes = 0;
        WindowShutdownOwner shutdown = new(() => stopping, () => closes++, observed.Add);

        Assert.IsTrue(shutdown.RequestClose());
        Assert.IsFalse(shutdown.RequestClose());
        Assert.AreSame(WorkDrainState.TaskDefectObserved, state);
        Assert.AreSame(stopping, pane.Owner.StopAsync());
        Assert.HasCount(1, observed);
        Assert.AreSame(defect, observed[0]);
        Assert.AreEqual(0, closes);
        Assert.IsFalse(pane.Owner.HasOwnedWork);
    }

    /// <summary>Proves cancellation cleanup failures remain separate from the worker defect already observed.</summary>
    [TestMethod]
    public async Task RequestCloseWhenWorkAndCancellationFailReportsOnlyTheDrainFailureAgain()
    {
        InvalidOperationException workDefect = new("Worker defect.");
        NotSupportedException cancelDefect = new("Cancellation callback defect.");
        List<Exception> observed = [];
        AsyncWorkOwnerStartingTestContext pane = new(defectObserver: observed.Add);
        TaskCompletionSource work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(pane.Start(token =>
        {
            _ = token.Register(() => throw cancelDefect);
            return work.Task;
        }));
        Task<WorkDrainState> stopping = pane.Owner.StopAsync();
        Assert.IsFalse(stopping.IsCompleted);
        work.SetException(workDefect);
        AggregateException drainFailure = await Assert.ThrowsExactlyAsync<AggregateException>(() => pane.CompleteAsync(stopping));
        TaskCompletionSource<Exception> finalObservation = new(TaskCreationOptions.RunContinuationsAsynchronously);
        int closes = 0;
        WindowShutdownOwner shutdown = new(() => stopping, () => closes++, exception =>
        {
            observed.Add(exception);
            finalObservation.SetResult(exception);
        });

        Assert.IsTrue(shutdown.RequestClose());
        Exception finalDefect = await finalObservation.Task;
        Assert.HasCount(2, observed);
        Assert.AreSame(workDefect, observed[0]);
        Assert.AreSame(drainFailure, finalDefect);
        CollectionAssert.AreEqual(new Exception[] { cancelDefect }, drainFailure.Flatten().InnerExceptions);
        Assert.AreEqual(0, closes);
        Assert.IsFalse(pane.Owner.HasOwnedWork);
    }

    /// <summary>Proves cooperative task cancellation is not reclassified as an observed defect.</summary>
    [TestMethod]
    public async Task RequestCloseAfterCooperativeCancellationAcceptsCompletedCleanup()
    {
        AsyncWorkOwnerStartingTestContext pane = new();
        TaskCompletionSource work = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(pane.Start(token =>
        {
            _ = token.Register(() => work.SetCanceled(token));
            return work.Task;
        }));
        Task<WorkDrainState> stopping = pane.Owner.StopAsync();
        await pane.CompleteAsync(stopping);
        int closes = 0;
        WindowShutdownOwner shutdown = new(() => stopping, () => closes++, _ => Assert.Fail("No defect expected."));

        Assert.AreSame(WorkDrainState.NoObservedTaskDefect, await stopping);
        Assert.IsTrue(shutdown.RequestClose());
        Assert.AreEqual(1, closes);
        Assert.IsFalse(shutdown.RequestClose());
        Assert.IsTrue(work.Task.IsCanceled);
    }

    /// <summary>Proves a missing terminal state remains an unexpected defect rather than an implicit close refusal.</summary>
    [TestMethod]
    public async Task RequestCloseWhenDrainStateIsAbsentReportsTheBoundaryDefect()
    {
        TaskCompletionSource<Exception> observed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        int closes = 0;
        WindowShutdownOwner shutdown = new(
            static () => Task.FromResult<WorkDrainState>(null!), () => closes++, observed.SetResult);

        Assert.IsTrue(shutdown.RequestClose());
        Exception defect = await observed.Task;
        _ = Assert.IsInstanceOfType<ArgumentNullException>(defect);
        Assert.AreEqual(0, closes);
        Assert.IsFalse(shutdown.RequestClose());
    }
}
