using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Selection is exact even when streaming results and owned pixels complete out of order.</summary>
[TestClass]
public sealed class DescendantPreviewTests
{
    /// <summary>A different ranking can retain the same observation, never a new read from a retired row.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task SelectPreviewWhenSameEntryReranksRetainsOneReadAndRejectsStaleRowAsync()
    {
        DescendantPickerTests.ControlledPort port = new();
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen open = await OpenAsync(context, port);
        TaskCompletionSource<ContentPreviewReadOutcome> read = new();
        context.Port.Read = (_, _) => read.Task;
        port.Report(["middle.png"]);
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.IsSearching == true);
        SelectionResults first = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        DescendantSelectionCandidate file = Assert.IsInstanceOfType<DescendantSelectionCandidate>(first.Candidates.Single());
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.SelectPreview(open, first, file with { })));
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.SelectPreview(open, first, file)));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        Assert.AreSame(file.Entry, context.Port.Requests[0].Descendant);
        Assert.AreSame(file.Entry.Path, context.Port.Requests[0].Location);

        port.Report(["alpha.txt"]);
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.Candidates.Count == 2);
        SelectionResults next = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.SelectPreview(open, first, file)));
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.SelectPreview(open, next, next.Candidates[1])));
        Assert.IsFalse(context.Port.Tokens[0].IsCancellationRequested);
        read.SetResult(context.ImageOutcome(context.Port.Requests[0], out PreviewImageLease pixels));
        using PreviewImageLease owned = pixels;
        await context.Dispatcher.UntilAsync(() => context.Host.CurrentPreview is not null);
        Assert.HasCount(1, context.Port.Requests);
        Assert.IsTrue(context.Dispatcher.Invoke(context.Escape));
        port.Complete();
        await context.Dispatcher.CompleteAsync(context.Stop());
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => owned.CopyTo(new byte[4]));
        Assert.IsEmpty(context.Defects);
    }

    /// <summary>A folder cancels the previous file and cannot cause a path-only read.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    [DataRow("directory")]
    [DataRow("query")]
    public async Task SelectPreviewWhenSelectionChangesRetiresLatePixelsAsync(string scenario)
    {
        DescendantPickerTests.ControlledPort port = new();
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync(port);
        SelectionPickerOpen open = await OpenAsync(context, port);
        TaskCompletionSource<ContentPreviewReadOutcome> read = new();
        context.Port.Read = (_, _) => read.Task;
        port.Report(["a.png", "folder"]);
        await context.Dispatcher.UntilAsync(() => context.Host.Results?.Candidates.Count == 2);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.SelectPreview(open, results, results.Candidates[0])));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);

        if (scenario == "directory")
        {
            Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.SelectPreview(open, results, results.Candidates[1])));
            Assert.IsTrue(context.Commander.Selection.CanBeginSelection(open, results, results.Candidates[1]));
        }
        else
        {
            _ = context.Dispatcher.Invoke(() => context.Host.Query(open, "folder"));
        }
        Assert.IsTrue(context.Port.Tokens[0].IsCancellationRequested);
        read.SetResult(context.ImageOutcome(context.Port.Requests[0], out PreviewImageLease pixels));
        using PreviewImageLease stale = pixels;
        port.Complete();
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.IsNull(context.Host.CurrentPreview);
        Assert.HasCount(1, context.Port.Requests);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => stale.CopyTo(new byte[4]));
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
