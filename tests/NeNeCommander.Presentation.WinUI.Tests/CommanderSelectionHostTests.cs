using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves exact selection authority and resource drain through the real migrated host.</summary>
[TestClass]
public sealed class CommanderSelectionHostTests
{
    /// <summary>Proves query A-B-A creates new authority while retaining one captured source.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task QueryWhenTextReturnsToPriorValueRejectsOldResultsAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen initial = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults oldResults = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        PaneSelectionCandidate oldCandidate = Assert.IsInstanceOfType<PaneSelectionCandidate>(oldResults.Candidates[0]);
        SelectionPickerOpen changed = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() => context.Host.Query(initial, "beta")));
        SelectionPickerOpen returned = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() => context.Host.Query(changed, string.Empty)));
        Assert.AreSame(initial.Source, returned.Source);
        Assert.AreNotSame(initial.Query, returned.Query);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.SelectPreview(initial, oldResults, oldCandidate)));
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.AreSame(returned.Query, results.Query);
        Assert.AreSame(oldCandidate, results.Candidates[0]);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Port.Requests);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>A late image for the previous row must not enter the renderer ahead of its replacement.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task SelectPreviewWhenSupersededImageArrivesPreparesOnlyCurrentRowAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen open = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        PaneSelectionCandidate first = Assert.IsInstanceOfType<PaneSelectionCandidate>(results.Candidates[0]);
        PaneSelectionCandidate next = Assert.IsInstanceOfType<PaneSelectionCandidate>(results.Candidates[1]);
        TaskCompletionSource<ContentPreviewReadOutcome> pending = new();
        context.Port.Read = (_, _) => pending.Task;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.SelectPreview(open, results, first)));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        PreviewImageLease? current = null;
        context.Port.Read = (request, _) => Task.FromResult(context.ImageOutcome(request, out current));

        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.SelectPreview(open, results, next)));
        Assert.IsTrue(context.Port.Tokens[0].IsCancellationRequested);
        ContentPreviewReadOutcome late = context.ImageOutcome(context.Port.Requests[0], out PreviewImageLease pixels);
        using PreviewImageLease stale = pixels;
        pending.SetResult(late);
        await context.Dispatcher.UntilAsync(() => context.Host.CurrentPreview is not null);

        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => stale.CopyTo(new byte[4]));
        Assert.HasCount(2, context.Port.Requests);
        Assert.IsNotNull(current);
        Assert.HasCount(1, context.Renderer.Inputs);
        Assert.AreSame(current, context.Renderer.Inputs[0]);
        current.CopyTo(new byte[4]);
        await context.Dispatcher.CompleteAsync(context.Stop());
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => current.CopyTo(new byte[4]));
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>Closing during the read releases a late image without scheduling new native work.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task StopAsyncWhenCancelledReadReturnsImageRetiresWithoutPreparationAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> pending = new();
        context.Port.Read = (_, _) => pending.Task;
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);

        Task stopping = context.Stop();
        Assert.IsTrue(context.Port.Tokens[0].IsCancellationRequested);
        Assert.IsFalse(stopping.IsCompleted);
        ContentPreviewReadOutcome late = context.ImageOutcome(context.Port.Requests[0], out PreviewImageLease pixels);
        using PreviewImageLease stale = pixels;
        pending.SetResult(late);
        await context.Dispatcher.CompleteAsync(stopping);

        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => stale.CopyTo(new byte[4]));
        Assert.HasCount(0, context.Renderer.Inputs);
        Assert.IsNull(context.Host.CurrentPreview);
        Assert.AreEqual(1, context.Finalizations);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>Cancellation must not hide a failure while retiring a pane image superseded by the picker.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task StopAsyncWhenLateImageRetirementFailsReportsOriginalAfterReleaseAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> pending = new();
        context.Port.Read = (_, _) => pending.Task;
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        _ = context.Open();
        Assert.IsTrue(context.Port.Tokens[0].IsCancellationRequested);
        InvalidOperationException failure = new("Late image retirement failed.");
        context.Invalidate = () => throw failure;

        ContentPreviewReadOutcome late = context.ImageOutcome(context.Port.Requests[0], out PreviewImageLease pixels);
        using PreviewImageLease stale = pixels;
        pending.SetResult(late);
        await context.Dispatcher.UntilAsync(() => context.Host.PreviewFailure is not null);
        AggregateException observed = await SelectionDrainAssertions.ObserveHostAsync(context);

        Assert.AreSame(failure, observed.Flatten().InnerExceptions.Single());
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => stale.CopyTo(new byte[4]));
        Assert.HasCount(0, context.Renderer.Inputs);
        Assert.AreEqual(1, context.Finalizations);
    }

    /// <summary>Proves Stop waits for prepared native presentation before retirement and finalization.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task StopAsyncWhenImagePreparationHeldWaitsAndRetiresWithoutAttachmentAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        PreviewImageLease? pixels = null;
        context.Port.Read = (request, _) => Task.FromResult(context.ImageOutcome(request, out pixels));
        TaskCompletionSource<IPreviewImagePresentation> prepared = new();
        using SelectionTestImagePresentation presentation = new();
        context.Renderer.Prepare = _ => prepared.Task;
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Renderer.Inputs.Count == 1);
        Task stopping = context.Stop();
        Assert.AreSame(stopping, context.Stop());
        Assert.IsFalse(stopping.IsCompleted);
        Assert.AreEqual(0, context.Finalizations);
        Assert.IsTrue(context.Port.Tokens[0].IsCancellationRequested);
        prepared.SetResult(presentation);
        await context.Dispatcher.CompleteAsync(stopping);

        Assert.AreEqual(0, presentation.Attachments);
        Assert.AreEqual(1, presentation.Disposals);
        Assert.AreEqual(1, context.Finalizations);
        Assert.IsNotNull(pixels);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => pixels.CopyTo(new byte[4]));
        Assert.IsNull(context.Host.CurrentPreview);
        Assert.IsFalse(context.Pane.HasOwnedWork);
    }

    /// <summary>Proves an image is already owned when native attachment reenters movement.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task SelectPreviewWhenAttachmentMovesPaneRetiresBeforeReplacementAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        PreviewImageLease? pixels = null;
        context.Port.Read = (request, _) => Task.FromResult(context.ImageOutcome(request, out pixels));
        using SelectionTestImagePresentation presentation = new();
        context.Renderer.Prepare = _ => Task.FromResult<IPreviewImagePresentation>(presentation);
        presentation.Attached = () => Assert.IsTrue(context.Forward(UserIntent.MoveNext));
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => presentation.Disposals == 1);
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        Assert.IsNull(context.Host.CurrentPreview);
        Assert.IsNotNull(pixels);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => pixels.CopyTo(new byte[4]));
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.AreEqual(1, presentation.Attachments);
        Assert.AreEqual(1, presentation.Disposals);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>Retiring a published pane image may close admission before picker source preparation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task OpenWhenPreviewRetirementStopsHostRejectsBeforePreparingSourceAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        PreviewImageLease? pixels = null;
        context.Port.Read = (request, _) => Task.FromResult(context.ImageOutcome(request, out pixels));
        using SelectionTestImagePresentation presentation = new();
        context.Renderer.Prepare = _ => Task.FromResult<IPreviewImagePresentation>(presentation);
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Host.CurrentPreview is not null);
        Task stopping = Task.CompletedTask;
        presentation.Retired = () => stopping = context.Stop();
        int labelFactories = 0;

        SelectionPickerOpen? opened = context.Dispatcher.Invoke(() => context.Host.Open(
            SelectionSourceKind.VisibleItems, _ =>
            {
                labelFactories++;
                return static candidate => Assert.IsInstanceOfType<PaneSelectionCandidate>(candidate).Entry.Name;
            }));
        await context.Dispatcher.CompleteAsync(stopping);

        Assert.IsNull(opened);
        Assert.AreSame(stopping, context.Stop());
        Assert.AreEqual(0, labelFactories);
        Assert.AreEqual(1, presentation.Disposals);
        Assert.AreEqual(1, context.Finalizations);
        Assert.IsNotNull(pixels);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => pixels.CopyTo(new byte[4]));
        Assert.IsNull(context.Host.CurrentPreview);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>Proves selected dispatch stays behind an old pane read and consumes one exact candidate.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task SubmitWhenPriorPanePreviewHeldWaitsThenDispatchesOnceAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> read = new();
        context.Port.Read = (_, _) => read.Task;
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        SelectionPickerOpen open = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        SelectionCandidate candidate = results.Candidates[0];
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, candidate, context)));
        _ = Assert.IsInstanceOfType<PendingSelectionAction>(context.Host.State);
        Assert.HasCount(0, context.Launcher.Requests);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, candidate, context)));
        read.SetResult(ContentPreviewReadOutcome.Cancelled());
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        _ = Assert.IsInstanceOfType<SelectionClosed>(context.Host.State);
        Assert.HasCount(1, context.Launcher.Requests);
        Assert.AreSame(Assert.IsInstanceOfType<PaneSelectionCandidate>(candidate).Entry.Path, context.Launcher.Requests[0]);
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>Proves Escape revokes pending dispatch while both lanes finish their actual work.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task EscapeWhenSubmissionDrainingPreventsLaunchAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        TaskCompletionSource<ContentPreviewReadOutcome> read = new();
        context.Port.Read = (_, _) => read.Task;
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        SelectionPickerOpen open = context.Open();
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, results.Candidates[0], context)));
        Assert.IsTrue(context.Dispatcher.Invoke(context.Escape));
        read.SetResult(ContentPreviewReadOutcome.Cancelled());
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);

        _ = Assert.IsInstanceOfType<SelectionClosed>(context.Host.State);
        Assert.HasCount(0, context.Launcher.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
    }

    /// <summary>Proves content faults become terminal observations and do not skip finalization.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task StopAsyncWhenPreviewAndFinalizeFaultRetainsBothOriginalsAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        InvalidOperationException readFailure = new("Read defect.");
        OperationCanceledException finalizeFailure = new("Unexpected finalizer cancellation.");
        InvalidOperationException secondReadFailure = new("Second read defect.");
        TaskCompletionSource<ContentPreviewReadOutcome> reading = new();
        reading.SetException([readFailure, secondReadFailure]);
        context.Port.Read = (_, _) => reading.Task;
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Host.PreviewFailure is not null);
        int finalizations = 0;
        Task stopping = context.Dispatcher.Invoke(() => context.Host.StopAsync(() =>
        {
            finalizations++;
            throw finalizeFailure;
        }));
        AggregateException actual = await Assert.ThrowsExactlyAsync<AggregateException>(() => context.Dispatcher.CompleteAsync(stopping));

        Assert.AreSame(finalizeFailure, actual.Flatten().InnerExceptions.Single());
        AggregateException observed = Assert.IsInstanceOfType<AggregateException>(context.Defects[0]);
        CollectionAssert.AreEquivalent(new Exception[] { readFailure, secondReadFailure }, observed.Flatten().InnerExceptions);
        Assert.AreEqual(1, finalizations);
        Assert.HasCount(1, context.Defects);
        Assert.IsFalse(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
    }

    /// <summary>Proves a failing renderer releases producer pixels before its exact failure reaches Stop.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task StopAsyncWhenPreparationFaultsRetiresProvisionalPixelsAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        InvalidOperationException failure = new("Prepare defect.");
        PreviewImageLease? pixels = null;
        context.Port.Read = (request, _) => Task.FromResult(context.ImageOutcome(request, out pixels));
        context.Renderer.Prepare = _ => throw failure;
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Host.PreviewFailure is not null);
        AggregateException actual = await SelectionDrainAssertions.ObserveHostAsync(context);

        Assert.AreSame(failure, actual.Flatten().InnerExceptions.Single());
        Assert.IsNotNull(pixels);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => pixels.CopyTo(new byte[4]));
        Assert.AreEqual(1, context.Finalizations);
    }
}
