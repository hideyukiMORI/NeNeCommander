using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves the shared view receives exact current facts without retaining resource ownership.</summary>
[TestClass]
public sealed class SelectionObservationTests
{
    /// <summary>Supplies every admitted resource-free interpreter refusal.</summary>
    public static IEnumerable<object[]> Refusals()
    {
        ContentPreviewContent[] contents = [ContentPreviewContent.IncompleteSignature, ContentPreviewContent.TextInvalid,
            ContentPreviewContent.TextBinary, ContentPreviewContent.TextUnsupportedEncoding, ContentPreviewContent.ImageInputLimit,
            ContentPreviewContent.ImageInvalid, ContentPreviewContent.ImageUnadmitted, ContentPreviewContent.ImageDimensionLimit,
            ContentPreviewContent.ImagePixelLimit, ContentPreviewContent.ImageChunkLimit, ContentPreviewContent.ImageDecoderRefused,
            ContentPreviewContent.ImageMismatch];
        foreach (ContentPreviewContent content in contents)
        {
            yield return [content];
        }
    }

    /// <summary>Preserves the refusal category and actual count/end facts without adding payload.</summary>
    [TestMethod]
    [DynamicData(nameof(Refusals))]
    public void FromReadWhenContentRefusedPreservesOnlyImmutableFacts(ContentPreviewContent content)
    {
        ContentPreviewObservation facts = Facts(content);
        SelectionPreviewRefused view = Assert.IsInstanceOfType<SelectionPreviewRefused>(
            SelectionPreviewObservation.FromRead(ContentPreviewReadOutcome.Observed(facts, content)));

        Assert.AreSame(content, view.Content);
        Assert.AreSame(facts, view.Read);
        Assert.AreSame(facts.End, view.Read.End);
    }

    /// <summary>Preserves exact text, encoding and display facts independently of resource retirement.</summary>
    [TestMethod]
    public void FromReadWhenTextObservedPreservesIndependentReadAndDisplayFacts()
    {
        ContentPreviewContent content = ContentPreviewContent.Text("abc", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full);
        ContentPreviewObservation facts = Facts(content);
        SelectionPreviewText view = Assert.IsInstanceOfType<SelectionPreviewText>(
            SelectionPreviewObservation.FromRead(ContentPreviewReadOutcome.Observed(facts, content)));

        Assert.AreSame(content, view.Text);
        Assert.AreSame(facts, view.Read);
        Assert.AreEqual("abc", view.Text.Text);
        _ = Assert.ThrowsExactly<ArgumentException>(() => SelectionPreviewRefused.Create(content, facts));
    }

    /// <summary>Image snapshots and their record copies remain descriptive after their sole pixel owner retires.</summary>
    [TestMethod]
    public void FromReadWhenImageRetiresRetainsExtentWithoutLease()
    {
        PreviewImageExtent extent = Assert.IsInstanceOfType<PreviewImageExtentAccepted>(
            PreviewImageExtent.Create(Policy().Image, 1, 1)).Extent;
        using PreviewImageLease pixels = PreviewImageLease.Create(extent, [10, 20, 30, 255]);
        ContentPreviewContent content = ContentPreviewContent.Image(pixels);
        ContentPreviewObservation facts = Facts(content);
        SelectionPreviewImage view = Assert.IsInstanceOfType<SelectionPreviewImage>(
            SelectionPreviewObservation.FromRead(ContentPreviewReadOutcome.Observed(facts, content)));
        SelectionPreviewImage copy = view with { };
        _ = Assert.ThrowsExactly<ArgumentException>(() => SelectionPreviewRefused.Create(content, facts));

        pixels.Dispose();

        Assert.AreSame(extent, view.Extent);
        Assert.AreSame(extent, copy.Extent);
        Assert.AreSame(facts, copy.Read);
        Assert.AreEqual(1, copy.Extent.Width);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => pixels.CopyTo(new byte[4]));
    }

    /// <summary>Target/provider refusals stay distinct from pending work, cancellation and worker defects.</summary>
    [TestMethod]
    public void FromReadWhenNoObservedContentPreservesClosedOutcomeDistinctions()
    {
        ContentPreviewTargetReason[] reasons = [ContentPreviewTargetReason.Root,
            ContentPreviewTargetReason.Directory, ContentPreviewTargetReason.ExcludedPath];
        foreach (ContentPreviewTargetReason reason in reasons)
        {
            SelectionPreviewNotApplicable view = Assert.IsInstanceOfType<SelectionPreviewNotApplicable>(
                SelectionPreviewObservation.FromRead(ContentPreviewReadOutcome.NotApplicable(reason)));
            Assert.AreSame(reason, view.Reason);
        }
        SelectionPreviewRejected rejected = Assert.IsInstanceOfType<SelectionPreviewRejected>(
            SelectionPreviewObservation.FromRead(ContentPreviewReadOutcome.Failed(FileOperationFailureKind.AccessDenied)));
        Assert.AreSame(FileOperationFailureKind.AccessDenied, rejected.Failure);
        _ = Assert.IsInstanceOfType<SelectionPreviewWaiting>(SelectionPreviewObservation.FromRead(null));
        _ = Assert.ThrowsExactly<InvalidOperationException>(() =>
            SelectionPreviewObservation.FromRead(ContentPreviewReadOutcome.Cancelled()));
    }

    /// <summary>The current host snapshot distinguishes fresh query/content waits and drops stale resources on a new query.</summary>
    [TestMethod]
    public async Task ObserveWhenSelectionChangesProjectsOnlyCurrentAuthorityAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionObservation initial = context.Dispatcher.Invoke(context.Host.Observe);
        _ = Assert.IsInstanceOfType<SelectionQueryInactive>(initial.Query);
        _ = Assert.IsInstanceOfType<SelectionPreviewAbsent>(initial.Preview);
        SelectionPickerOpen open = context.Open();
        _ = Assert.IsInstanceOfType<SelectionQueryWaiting>(context.Dispatcher.Invoke(context.Host.Observe).Query);
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionQueryReady ready = Assert.IsInstanceOfType<SelectionQueryReady>(context.Dispatcher.Invoke(context.Host.Observe).Query);
        Assert.AreSame(open.Query, ready.Results.Query);
        PaneSelectionCandidate candidate = Assert.IsInstanceOfType<PaneSelectionCandidate>(ready.Results.Candidates[0]);
        TaskCompletionSource<ContentPreviewReadOutcome> read = new();
        context.Port.Read = (_, _) => read.Task;
        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.SelectPreview(open, ready.Results, candidate)));
        _ = Assert.IsInstanceOfType<SelectionPreviewWaiting>(context.Dispatcher.Invoke(context.Host.Observe).Preview);
        await context.Dispatcher.UntilAsync(() => context.Port.Requests.Count == 1);
        ContentPreviewReadRequest request = context.Port.Requests[0];
        read.SetResult(context.ImageOutcome(request, out PreviewImageLease pixels));
        using PreviewImageLease finalCleanup = pixels;
        await context.Dispatcher.UntilAsync(() => context.Host.CurrentPreview is not null);
        SelectionPreviewImage retained = Assert.IsInstanceOfType<SelectionPreviewImage>(context.Dispatcher.Invoke(context.Host.Observe).Preview);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.Ordinary(UserIntent.MoveNext, context)));
        SelectionPickerOpen changed = Assert.IsInstanceOfType<SelectionPickerOpen>(
            context.Dispatcher.Invoke(() => context.Host.Query(open, "beta")));
        _ = Assert.IsInstanceOfType<SelectionQueryWaiting>(context.Dispatcher.Invoke(context.Host.Observe).Query);
        _ = Assert.IsInstanceOfType<SelectionPreviewAbsent>(context.Dispatcher.Invoke(context.Host.Observe).Preview);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => pixels.CopyTo(new byte[4]));
        Assert.AreEqual(1, retained.Extent.Width);
        await context.Dispatcher.UntilAsync(() => ReferenceEquals(context.Host.Results?.Query, changed.Query));
        await context.Dispatcher.CompleteAsync(context.Stop());
        _ = Assert.IsInstanceOfType<SelectionPreviewAbsent>(context.Dispatcher.Invoke(context.Host.Observe).Preview);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>A terminal read defect has no exception payload in the view and Stop revokes its display.</summary>
    [TestMethod]
    public async Task ObserveWhenContentWorkerFailsProjectsDefectWithoutExceptionAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        InvalidOperationException original = new("projection defect");
        context.Port.Read = (_, _) => Task.FromException<ContentPreviewReadOutcome>(original);
        Assert.IsTrue(context.Dispatcher.Invoke(context.Host.RequestPanePreview));
        await context.Dispatcher.UntilAsync(() => context.Host.PreviewFailure is not null);
        _ = Assert.IsInstanceOfType<SelectionPreviewWorkerFailed>(context.Dispatcher.Invoke(context.Host.Observe).Preview);
        AggregateException failure = await Assert.ThrowsExactlyAsync<AggregateException>(() => context.Dispatcher.CompleteAsync(context.Stop()));
        CollectionAssert.Contains(failure.Flatten().InnerExceptions, original);
        _ = Assert.IsInstanceOfType<SelectionPreviewAbsent>(context.Dispatcher.Invoke(context.Host.Observe).Preview);
    }

    private static ContentPreviewPolicy Policy()
    {
        TextPreviewLimits text = Assert.IsInstanceOfType<TextPreviewLimitsAccepted>(TextPreviewLimits.Create(128, 16)).Limits;
        ImagePreviewLimits image = Assert.IsInstanceOfType<ImagePreviewLimitsAccepted>(ImagePreviewLimits.Create(16, 256, 16)).Limits;
        return Assert.IsInstanceOfType<ContentPreviewPolicyAccepted>(ContentPreviewPolicy.Create(1024, text, image)).Policy;
    }

    private static ContentPreviewObservation Facts(ContentPreviewContent content)
    {
        ContentPreviewPolicy policy = Policy();
        ContentPreviewReadRequest request = ContentPreviewReadRequest.Create(DualPaneTestContext.ParsePath(@"C:\preview.txt"), policy);
        int payload = content is ContentPreviewImageInputLimit ? policy.MaximumInputBytes : 3;
        ContentPreviewReadEnd end = content is ContentPreviewImageInputLimit ? ContentPreviewReadEnd.ByteCap : ContentPreviewReadEnd.Eof;
        int observed = content is ContentPreviewImageInputLimit ? payload + 1 : payload;
        return Assert.IsInstanceOfType<ContentPreviewObservationAccepted>(
            ContentPreviewObservation.Create(request, payload, observed, end)).Observation;
    }
}
