using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves a pane preview's exact receipt governs dismissal without completing its worker.</summary>
[TestClass]
public sealed class PanePreviewDismissalTests
{
    /// <summary>Closing hides the current read immediately but keeps it owned until actual completion.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task DismissPanePreviewWhenReadHeldCancelsWithoutReleasingDrainAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> read = new();
        context.Port.Read = (_, _) => read.Task;
        CommanderSnapshot before = context.Commander.Current;
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        PanePreviewReceipt receipt = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Host.CurrentPanePreview);
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.DismissPanePreview(receipt)));
        Assert.IsNull(context.Host.CurrentPanePreview);
        _ = Assert.IsInstanceOfType<SelectionPreviewAbsent>(context.Dispatcher.Invoke(() => context.Host.Observe().Preview));
        Assert.IsTrue(context.Port.Tokens[0].IsCancellationRequested);
        CommanderSnapshot after = context.Commander.Current;
        Assert.AreSame(before.Panes.Left, after.Panes.Left);
        Assert.AreSame(before.Panes.Right, after.Panes.Right);
        Assert.AreSame(before.Panes.ActiveSide, after.Panes.ActiveSide);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.DismissPanePreview(receipt)));
        Task stopping = context.Stop();
        Assert.IsFalse(stopping.IsCompleted);
        Assert.AreEqual(0, context.Finalizations);
        read.SetResult(ContentPreviewReadOutcome.Cancelled());
        await context.Dispatcher.CompleteAsync(stopping);
        Assert.AreEqual(1, context.Finalizations);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>A same-target replacement still has a new receipt that the old view cannot dismiss.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task DismissPanePreviewWhenSameEntryReopenedRejectsOldReceiptAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        PanePreviewReceipt first = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Host.CurrentPanePreview);
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        PanePreviewReceipt replacement = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Host.CurrentPanePreview);
        Assert.AreNotSame(first, replacement);
        Assert.AreSame(first.Entry, replacement.Entry);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.DismissPanePreview(first)));
        Assert.AreSame(replacement, context.Host.CurrentPanePreview);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.DismissPanePreview(replacement)));
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>A delayed pane close cannot invalidate the new picker's content request.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task DismissPanePreviewWhenPickerReplacesPaneRetainsPickerAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        PanePreviewReceipt receipt = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Host.CurrentPanePreview);
        SelectionPickerOpen open = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        PaneSelectionCandidate candidate = Assert.IsInstanceOfType<PaneSelectionCandidate>(results.Candidates[0]);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.SelectPreview(open, results, candidate)));
        Assert.IsNull(context.Host.CurrentPanePreview);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.DismissPanePreview(receipt)));
        Assert.AreSame(open, context.Host.State);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>Ordinary movement retires the captured view and never follows the new entry automatically.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task CurrentPanePreviewWhenFocusMovesRetiresWithoutNewReadAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        PanePreviewReceipt receipt = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Host.CurrentPanePreview);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Forward(UserIntent.MoveNext)));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        Assert.IsNull(context.Host.CurrentPanePreview);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.DismissPanePreview(receipt)));
        Assert.HasCount(1, context.Port.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }
}
