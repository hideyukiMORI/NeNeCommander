using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves rejected preparation and publication retain the serialized owner and exact retirement contract.</summary>
[TestClass]
public sealed class SelectionPublicationBoundaryTests
{
    /// <summary>A failing label callback closes the attempted source, preserves the original defect and permits a fresh open.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    [DataRow("factory")]
    [DataRow("label")]
    public async Task OpenWhenLabelPreparationThrowsClosesAttemptAndAllowsRecoveryAsync(string stage)
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        InvalidOperationException original = new("Label preparation failed.");
        int labels = 0;

        string FailLabel(SelectionCandidate _)
        {
            labels++;
            throw original;
        }

        Func<SelectionCandidate, string> PrepareLabels(SelectionSource _)
        {
            return stage == "factory" ? throw original : FailLabel;
        }

        InvalidOperationException observed = Assert.ThrowsExactly<InvalidOperationException>(() => context.Dispatcher.Invoke(() =>
            context.Host.Open(SelectionSourceKind.VisibleItems, PrepareLabels)));
        await context.Dispatcher.UntilAsync(() => context.Host.State is SelectionClosed && !context.Pane.HasOwnedWork);

        Assert.AreSame(original, observed);
        Assert.AreEqual(stage == "factory" ? 0 : 1, labels);
        Assert.IsNull(context.Host.Results);
        SelectionPickerOpen recovered = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        Assert.AreSame(recovered.Query, context.Host.Results!.Query);
        Assert.IsEmpty(context.Port.Requests);
        Assert.IsEmpty(context.Launcher.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>A caller outside the captured dispatcher cannot mutate selection or initiate a preview read.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task RequestPanePreviewWhenContextIsForeignRefusesBeforeWorkAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionState original = context.Host.State;

        _ = Assert.ThrowsExactly<InvalidOperationException>(() => context.Host.RequestPanePreview());

        Assert.AreSame(original, context.Host.State);
        Assert.IsEmpty(context.Port.Requests);
        Assert.IsFalse(context.Pane.HasOwnedWork);
        _ = Assert.IsInstanceOfType<SelectionPreviewAbsent>(context.Dispatcher.Invoke(context.Host.Observe).Preview);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>A normal false publication is retired exactly once and leaves the lane able to accept its successor.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task PublishWhenRefusedRetiresWithoutFaultAndAcceptsNextRequestAsync()
    {
        SelectionTestDispatcher dispatcher = new();
        object first = new();
        object second = new();
        using SelectionTestPublication refused = new() { Publish = static () => Task.FromResult(false) };
        using SelectionTestPublication accepted = new();
        SelectionWorkLane<object, SelectionTestPublication> lane = dispatcher.Invoke(() =>
            new SelectionWorkLane<object, SelectionTestPublication>((request, _) =>
                Task.FromResult<SelectionWorkCompletion<object, SelectionTestPublication>>(
                    SelectionWorkCompleted<object, SelectionTestPublication>.Create(request,
                        ReferenceEquals(request, first) ? refused : accepted)),
                static () => { }, static () => Task.CompletedTask, static _ => Assert.Fail("No defect expected.")));
        Assert.IsTrue(dispatcher.Invoke(() => lane.Offer(first)));
        await dispatcher.UntilAsync(() => refused.Disposals == 1);
        Assert.IsNull(lane.Published);
        Assert.IsNull(lane.Failure);
        Assert.IsFalse(lane.Stopped);
        Assert.AreEqual(1, refused.Publications);

        Assert.IsTrue(dispatcher.Invoke(() => lane.Offer(second)));
        await dispatcher.UntilAsync(() => accepted.Publications == 1);
        Assert.AreSame(accepted, lane.Published);
        await dispatcher.CompleteAsync(dispatcher.Invoke(lane.StopAsync));

        Assert.AreEqual(1, refused.Disposals);
        Assert.AreEqual(1, accepted.Disposals);
        Assert.IsNull(lane.Published);
        Assert.IsFalse(lane.Owner.HasOwnedWork);
    }
}
