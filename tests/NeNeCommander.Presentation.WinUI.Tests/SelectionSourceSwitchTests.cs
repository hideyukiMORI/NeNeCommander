using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Exercises explicit source changes on the shared selection owner and workers.</summary>
[TestClass]
public sealed class SelectionSourceSwitchTests
{
    /// <summary>Even a return to the same source and text has fresh result authority.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task SwitchSourceWhenReturningRetainsTextButRejectsEarlierRowsAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen initial = context.Open();
        SelectionPickerOpen first = Assert.IsInstanceOfType<SelectionPickerOpen>(
            context.Dispatcher.Invoke(() => context.Host.Query(initial, "alpha")));
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults prior = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.IsNull(Change(context, initial, SelectionSourceKind.Commands));
        Assert.IsNull(Change(context, first, SelectionSourceKind.VisibleItems));
        Assert.AreSame(prior, context.Host.Results);

        SelectionPickerOpen next = first;
        foreach (SelectionSourceKind kind in new[] { SelectionSourceKind.Bookmarks, SelectionSourceKind.RecentLocations,
            SelectionSourceKind.Commands, SelectionSourceKind.VisibleItems })
        {
            next = Assert.IsInstanceOfType<SelectionPickerOpen>(Change(context, next, kind));
            Assert.AreEqual("alpha", next.Query.Text);
            Assert.AreSame(kind, next.Source.Kind);
            Assert.IsNull(context.Host.Results);
            await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
            Assert.AreSame(next.Query, context.Host.Results?.Query);
        }

        Assert.AreNotSame(first.Source, next.Source);
        Assert.HasCount(1, Assert.IsInstanceOfType<SelectionResults>(context.Host.Results).Candidates);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.Submit(first, prior, prior.Candidates[0], context)));
        Assert.IsNull(Change(context, first, SelectionSourceKind.Descendants));
        Assert.AreSame(next, context.Host.State);
        Assert.IsEmpty(context.Launcher.Requests);
        Assert.IsEmpty(context.Port.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>A late image cannot enter a non-file source or survive its drain.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task SwitchSourceWhenPreviewIsPendingReleasesLateImageAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen first = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        PaneSelectionCandidate file = Assert.IsInstanceOfType<PaneSelectionCandidate>(results.Candidates[0]);
        TaskCompletionSource<ContentPreviewReadOutcome> read = new();
        context.Port.Read = (_, _) => read.Task;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.SelectPreview(first, results, file)));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        SelectionPickerOpen next = Assert.IsInstanceOfType<SelectionPickerOpen>(Change(context, first, SelectionSourceKind.Commands));
        Assert.IsTrue(context.Port.Tokens[0].IsCancellationRequested);
        ContentPreviewReadOutcome late = context.ImageOutcome(context.Port.Requests[0], out PreviewImageLease pixels);
        using PreviewImageLease stale = pixels;
        read.SetResult(late);
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        Assert.AreSame(next.Query, context.Host.Results?.Query);
        Assert.IsNull(context.Host.CurrentPreview);
        await context.Dispatcher.CompleteAsync(context.Stop());
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => stale.CopyTo(new byte[4]));
        Assert.HasCount(1, context.Port.Requests);
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>Shutdown from the synchronous binding callback invalidates the new source.</summary>
    [TestMethod]
    public async Task SwitchSourceWhenBindingStopsTheHostDoesNotStartNewWorkAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen first = context.Open();
        Task stop = Task.CompletedTask;
        Assert.IsNull(context.Dispatcher.Invoke(() => context.Host.SwitchSource(first, SelectionSourceKind.Commands, source =>
        {
            stop = context.Stop();
            return new SelectionPickerProjection(source, PresentationResourceCatalog.English.Get).SearchText;
        })));
        await context.Dispatcher.CompleteAsync(stop);
        _ = Assert.IsInstanceOfType<SelectionStopped>(context.Host.State);
        Assert.IsNull(context.Host.Results);
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>Changing sources cancels an old walk and a later explicit visit captures again.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task SwitchSourceWhenCaptureIsPendingRetiresTheWalkAndRejectsLateRowsAsync()
    {
        DescendantPickerTests.ControlledPort port = new();
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen first = context.Open();
        SelectionPickerOpen walk = Assert.IsInstanceOfType<SelectionPickerOpen>(
            Change(context, first, SelectionSourceKind.Descendants));
        await context.Dispatcher.UntilAsync(() => port.Count == 1);
        Assert.IsNull(Change(context, walk, SelectionSourceKind.Descendants));
        Assert.IsFalse(port.Token.IsCancellationRequested);
        SelectionPickerOpen next = Assert.IsInstanceOfType<SelectionPickerOpen>(
            Change(context, walk, SelectionSourceKind.VisibleItems));
        Assert.IsTrue(port.Token.IsCancellationRequested);
        Assert.IsNull(context.Host.Results);
        port.Complete();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        Assert.AreSame(next.Query, context.Host.Results?.Query);
        Assert.AreEqual(1, port.Count);
        SelectionPickerOpen second = Assert.IsInstanceOfType<SelectionPickerOpen>(
            Change(context, next, SelectionSourceKind.Descendants));
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        Assert.AreSame(second.Query, context.Host.Results?.Query);
        Assert.AreEqual(2, port.Count);
        Assert.IsEmpty(context.Port.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsEmpty(context.Defects);
    }

    internal static SelectionPickerOpen? Change(SelectionHostTestContext context, SelectionPickerOpen expected, SelectionSourceKind kind)
    {
        return context.Dispatcher.Invoke(() => context.Host.SwitchSource(expected, kind,
            static source => new SelectionPickerProjection(source, PresentationResourceCatalog.English.Get).SearchText));
    }
}
