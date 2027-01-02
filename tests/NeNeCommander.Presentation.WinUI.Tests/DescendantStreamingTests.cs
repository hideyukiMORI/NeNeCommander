using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Interactive results before EOF, including exact authority and bounded retention.</summary>
[TestClass]
public sealed class DescendantStreamingTests
{
    /// <summary>Enter consumes the visible row while the provider is still waiting for cancellation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task SubmitWhenWalkStillRunningDrainsThenRevealsEarlyMatchAsync()
    {
        DescendantPickerTests.ControlledPort port = new() { ObservedIdentity = FileObjectIdentity.Create("early.txt") };
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen open = await OpenAsync(context, port);
        port.Report(["early.txt"]);
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.IsSearching == true);
        SelectionResults result = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        context.EnqueueReveal(@"C:\selection-left\one", ["early.txt"]);

        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(open, result, result.Candidates[0], context)));
        await context.Dispatcher.UntilAsync(() => port.Token.IsCancellationRequested);
        Assert.AreEqual(0, port.Checks);
        port.Complete();
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        PaneState state = Assert.IsInstanceOfType<PaneContentListed>(context.Commander.Current.Panes.Left.Content).State;
        Assert.AreEqual(@"C:\selection-left\one\early.txt", state.FocusItem?.CanonicalText);
        Assert.IsEmpty(context.Launcher.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>An edit ranks earlier names too. Replaced rows have no execution authority.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task QueryWhenEditedDuringWalkReplaysPrefixAndKeepsRowsOnReadFailureAsync()
    {
        DescendantPickerTests.ControlledPort port = new();
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen open = await OpenAsync(context, port);
        port.Report(["before-test", "alpha"]);
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.IsSearching == true);
        SelectionResults first = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        SelectionPickerOpen edited = Assert.IsInstanceOfType<SelectionPickerOpen>(
            context.Dispatcher.Invoke(() => context.Host.Query(open, "test")));
        port.Report(["test"]);
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.Query == edited.Query);
        SelectionResults changed = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.IsTrue(changed.IsSearching);
        Assert.HasCount(2, changed.Candidates);
        Assert.AreEqual("test", ((DescendantSelectionCandidate)changed.Candidates[0]).Entry.Name);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.Submit(open, first, first.Candidates[0], context)));
        port.Refuse(SelectionResultStatus.TraversalDenied);
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.IsSearching == false);
        SelectionResults final = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.AreSame(SelectionResultStatus.TraversalDenied, final.IncompleteReason);
        Assert.HasCount(2, final.Candidates);
        Assert.AreEqual(1, port.Count);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>A late exact match displaces lower ranked hits without retaining the tree.</summary>
    [TestMethod]
    public async Task QueryWhenMoreThanTenThousandEntriesRetainsBestLateMatchAsync()
    {
        DescendantPickerTests.ControlledPort port = new();
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen open = await OpenAsync(context, port);
        _ = context.Dispatcher.Invoke(() => context.Host.Query(open, "test"));
        for (int offset = 0; offset < 10240; offset += 512)
        {
            port.Report([.. Enumerable.Range(offset, 512).Select(index => "test" + index.ToString(CultureInfo.InvariantCulture))]);
        }
        port.Report(["test"]);
        port.Complete();
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.IsSearching == false);
        SelectionResults final = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.AreEqual("test", ((DescendantSelectionCandidate)final.Candidates[0]).Entry.Name);
        Assert.HasCount(128, final.Candidates);
        Assert.IsTrue(final.HasMoreMatches);
        Assert.AreEqual(1, port.Count);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>A replay after cache overflow finds rows outside the prefix, without another concurrent walk.</summary>
    [TestMethod]
    public async Task QueryWhenEditFollowsCacheOverflowRecoversUncachedPrefixAsync()
    {
        DescendantPickerTests.ControlledPort port = new();
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen open = await OpenAsync(context, port);
        for (int offset = 0; offset < 4608; offset += 512)
        {
            port.Report([.. Enumerable.Range(offset, 512).Select(index => "hit" + index.ToString(CultureInfo.InvariantCulture))]);
        }
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.IsSearching == true);
        _ = context.Dispatcher.Invoke(() => context.Host.Query(open, "hit4500"));
        port.Report(["suffix"]);
        port.OnReplay = () => port.Report(["hit4500"]);
        Assert.AreEqual(1, port.Count);
        port.Complete();

        await context.Dispatcher.UntilAsync(() => context.Host.Results?.IsSearching == false);
        Assert.AreEqual(2, port.Count);
        Assert.HasCount(1, Assert.IsInstanceOfType<SelectionResults>(context.Host.Results).Candidates);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>Keep an explicitly selected row as the ranking changes, but never its old authority.</summary>
    [TestMethod]
    public async Task ObserveWhenRankingChangesRetainsManualSelectionAndRefreshesAuthorityAsync()
    {
        DescendantPickerTests.ControlledPort port = new();
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen open = await OpenAsync(context, port);
        SelectionPickerViewState view = new(new SelectionPickerProjection(open.Source, PresentationResourceCatalog.English.Get));
        port.Report(["middle", "zulu"]);
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.IsSearching == true);
        view.Observe(context.Dispatcher.Invoke(context.Host.Observe));
        view.MoveNext();
        SelectionPickerRow old = Assert.IsInstanceOfType<SelectionPickerRow>(view.Selected);
        port.Report(["alpha"]);
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.Candidates.Count == 3);
        view.Observe(context.Dispatcher.Invoke(context.Host.Observe));

        Assert.AreEqual("zulu", view.Selected?.Name);
        Assert.AreNotSame(old, view.Selected);
        Assert.IsFalse(view.Select(old));
        port.Complete();
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.IsSearching == false);
        view.Observe(context.Dispatcher.Invoke(context.Host.Observe));
        Assert.AreEqual("zulu", view.Selected?.Name);
        SelectionPickerOpen edited = Assert.IsInstanceOfType<SelectionPickerOpen>(
            context.Dispatcher.Invoke(() => context.Host.Query(open, "same")));
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.Query == edited.Query);
        Assert.AreEqual(2, port.Count);
        Assert.HasCount(2, Assert.IsInstanceOfType<SelectionResults>(context.Host.Results).Candidates);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    private static async Task<SelectionPickerOpen> OpenAsync(SelectionHostTestContext context, DescendantPickerTests.ControlledPort port)
    {
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() =>
            context.Host.Open(SelectionSourceKind.Descendants, static _ => static row => ((DescendantSelectionCandidate)row).Entry.Name)));
        await context.Dispatcher.UntilAsync(() => port.Count == 1);
        return open;
    }
}
