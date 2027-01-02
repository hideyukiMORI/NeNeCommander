using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Whole-volume searches require a query and retain provider-specific entry identity.</summary>
[TestClass]
public sealed class DescendantRootTests
{
    /// <summary>Blanking the field cancels an active traversal and drains its late response.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow(@"C:\")]
    [DataRow(@"\\wsl.localhost\Sample\")]
    public async Task QueryWhenRootClearedCancelsAndRetiresResultsAsync(string location)
    {
        DescendantPickerTests.ControlledPort port = new();
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen open = await OpenAsync(context, location);
        Assert.IsTrue(open.AwaitingRootQuery);
        Assert.AreEqual(0, port.Count);
        Assert.AreEqual("SelectionRootQuery", context.Dispatcher.Invoke(() =>
            SelectionQueryPresenter.Status(context.Host.Observe(), static key => key)));
        SelectionPickerOpen changed = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() => context.Host.Query(open, "item")));
        await context.Dispatcher.UntilAsync(() => port.Count == 1);
        DescendantEntry entry = port.PublishNested();
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.Candidates.Count == 1);
        Assert.AreEqual(@"home\item.txt", entry.RelativePath);
        Assert.AreEqual(!open.Source.IsWsl, entry.SupportsPreview);
        SelectionPickerOpen empty = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() => context.Host.Query(changed, " ")));
        Assert.IsTrue(empty.AwaitingRootQuery);
        Assert.IsTrue(port.Token.IsCancellationRequested);
        port.Refuse(SelectionResultStatus.TraversalSkipped);
        Assert.IsNull(context.Host.Results);
        Assert.IsTrue(context.Dispatcher.Invoke(context.Escape));
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>Incomplete traversal retains the WSL result for reveal and never starts a local preview.</summary>
    [TestMethod]
    public async Task SubmitWhenWslHasSkippedItemsRevealsWithTwoChecksAsync()
    {
        DescendantPickerTests.ControlledPort port = new() { ObservedIdentity = FileObjectIdentity.Create("item") };
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen initial = await OpenAsync(context, @"\\wsl.localhost\Sample\");
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() => context.Host.Query(initial, "item")));
        await context.Dispatcher.UntilAsync(() => port.Count == 1);
        DescendantEntry entry = port.PublishNested();
        port.Refuse(SelectionResultStatus.TraversalSkipped);
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.IncompleteReason == SelectionResultStatus.TraversalSkipped);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        SelectionCandidate row = results.Candidates[0];
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.SelectPreview(open, results, row)));
        context.EnqueueReveal(@"\\wsl.localhost\Sample\home", ["item.txt"]);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, row, context)));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        PaneState state = Assert.IsInstanceOfType<PaneContentListed>(context.Commander.Current.Panes.Left.Content).State;
        Assert.AreEqual(entry.Path, state.FocusItem);
        Assert.AreEqual(2, port.Checks);
        Assert.IsEmpty(context.Port.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    private static async Task<SelectionPickerOpen> OpenAsync(SelectionHostTestContext context, string location)
    {
        context.EnqueueReveal(location, []);
        _ = await context.Commander.NavigateAsync(PaneSide.Left, DualPaneTestContext.ParsePath(location), CancellationToken.None);
        return Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() => context.Host.Open(
            SelectionSourceKind.Descendants, static _ => static row => ((DescendantSelectionCandidate)row).Entry.Name)));
    }
}
