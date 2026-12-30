using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Presentation.WinUI.Lifecycle;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

// Deliberate adaptation of stop-exception assertions to the proposed typed terminal contract.
// Original cause identity assertions still run against the actual owner observations.
internal static class SelectionDrainAssertions
{
    internal static async Task<AggregateException> ObserveHostAsync(SelectionHostTestContext context)
    {
        Task<WorkDrainState> stopping = context.Stop();
        await context.Dispatcher.CompleteAsync(stopping);
        Assert.AreEqual(WorkDrainState.TaskDefectObserved, await stopping);
        Assert.IsGreaterThan(0, context.Defects.Count);
        return new AggregateException(context.Defects);
    }

    internal static async Task<AggregateException> ObserveLaneAsync(
        SelectionWorkLane<object, SelectionTestPublication> lane, SelectionTestDispatcher dispatcher)
    {
        Task<WorkDrainState> stopping = dispatcher.Invoke(lane.StopAsync);
        await dispatcher.CompleteAsync(stopping);
        Assert.AreEqual(WorkDrainState.TaskDefectObserved, await stopping);
        return Assert.IsInstanceOfType<AggregateException>(lane.Owner.Fault);
    }
}
