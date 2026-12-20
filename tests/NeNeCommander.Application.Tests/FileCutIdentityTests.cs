using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Bind a local Cut to the first inspection of the exact paste batch, before any conflict or effect.</summary>
[TestClass]
public sealed class FileCutIdentityTests
{
    /// <summary>The same pathname and apparent metadata do not establish the original object.</summary>
    [TestMethod]
    [DataRow("replacement")]
    [DataRow("rewrite")]
    [DataRow("missing")]
    [DataRow("wrong-path")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PasteAsyncWhenCutEvidenceChangesStopsBeforePreflightAndCannotReplayAsync(string change)
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer port = new();
        await FileCutTestContext.PublishAsync(fixture, port);
        DirectoryListing target = await NavigateAsync(fixture);
        FileSystemPath path = port.Sources[0];
        FileEntrySnapshot original = FileCutTestContext.Inspect(path).Snapshot;
        FileIdentity changed = Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("changed")).Identity;
        FileEntrySnapshot observed = FileEntrySnapshot.Create(
            change == "wrong-path" ? GatewayTestContext.ParsePath(@"C:\another") : path,
            change == "rewrite" ? changed : original.Identity, DeletionCapability.NotRequested,
            change switch
            {
                "replacement" => FileObjectIdentity.Create("another-object"),
                "missing" => null,
                _ => original.ObjectIdentity,
            });
        fixture.Port.EnqueueInspection(FileInspectionOutcome.Succeeded(observed));
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        port.Supply(MoveRequest.Create([path], target.Location));
        port.Release();
        DualPaneSnapshot result = await PasteAsync(fixture, port);
        OperationCompleted stopped = Assert.IsInstanceOfType<OperationCompleted>(result.Operation);
        Assert.AreSame(FileOperationFailureKind.IdentityChanged, stopped.Outcome.Failure);
        Assert.IsNull(stopped.Outcome.Continuation);
        Assert.IsEmpty(stopped.Outcome.Effects);
        Assert.IsEmpty(stopped.Outcome.ProviderSteps);
        Assert.IsNull(stopped.Notification);
        _ = Assert.IsInstanceOfType<OperationRequestRejected>((await PasteAsync(fixture, port)).Operation);
        Assert.HasCount(2, fixture.Port.Calls);
        Assert.IsEmpty(fixture.Port.DeletionModes);
        Assert.AreEqual(0, port.Notifications);
        Assert.AreEqual(2, port.Disposals);
    }

    /// <summary>A foreign or expanded offer cannot reuse the current session's binding.</summary>
    [TestMethod]
    [DataRow("unbound")]
    [DataRow("other-port")]
    [DataRow("missing-origin")]
    [DataRow("another-origin")]
    [DataRow("another-path")]
    [DataRow("extra")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PasteAsyncWhenCutDoesNotBelongToOfferRejectsBeforeInspectionAsync(string change)
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer port = new();
        if (change != "unbound")
        {
            ScriptedPasteOffer publisher = change == "other-port" ? new ScriptedPasteOffer() : port;
            await FileCutTestContext.PublishAsync(fixture, publisher);
            Assert.IsNotNull(publisher.Origin);
            port.Origin = change switch
            {
                "missing-origin" => null,
                "another-origin" => FileCutOrigin.Create(),
                _ => publisher.Origin,
            };
        }
        DirectoryListing target = await NavigateAsync(fixture);
        FileSystemPath item = GatewayTestContext.ParsePath(@"C:\item");
        FileSystemPath other = GatewayTestContext.ParsePath(@"C:\other");
        FileSystemPath[] sources = change switch
        {
            "extra" => [item, other],
            "another-path" => [other],
            _ => [item],
        };
        port.Supply(MoveRequest.Create(sources, target.Location));
        port.Release();
        OperationRequestRejected rejected = Assert.IsInstanceOfType<OperationRequestRejected>((await PasteAsync(fixture, port)).Operation);
        Assert.AreSame(FileOperationRequestFailureKind.InvalidOffer, rejected.Failure);
        Assert.HasCount(change == "unbound" ? 0 : 1, fixture.Port.Calls);
        Assert.AreEqual(1, port.Disposals);
        Assert.AreEqual(0, port.Notifications);
    }

    /// <summary>Re-cutting the same selection must invalidate the previous origin before any new inspection at paste.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PasteAsyncWhenEarlierCutOfSameSelectionReturnsRejectsReplayAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer port = new();
        await FileCutTestContext.PublishAsync(fixture, port);
        FileCutOrigin? earlier = port.Origin;
        Assert.IsNotNull(earlier);
        fixture.Port.EnqueueInspection(FileCutTestContext.Inspect(port.Sources[0]));
        Assert.AreSame(FileClipboardPublication.Published,
            await fixture.Panes.PublishAsync(port, OperationKind.Move, CancellationToken.None));
        Assert.IsNotNull(port.Origin);
        Assert.AreNotSame(earlier, port.Origin);
        DirectoryListing target = await NavigateAsync(fixture);
        port.Origin = earlier;
        port.Supply(MoveRequest.Create(port.Sources, target.Location));
        port.Release();
        _ = Assert.IsInstanceOfType<OperationRequestRejected>((await PasteAsync(fixture, port)).Operation);
        Assert.HasCount(2, fixture.Port.Calls);
        Assert.AreEqual(1, port.Disposals);
        Assert.AreEqual(0, port.Notifications);
    }

    /// <summary>Never publish an incomplete capture or a provider response for a different path.</summary>
    [TestMethod]
    [DataRow("missing")]
    [DataRow("different")]
    [DataRow("failure")]
    [DataRow("cancel")]
    public async Task PublishAsyncWhenProofIsIncompleteMakesNoClipboardCallAsync(string reason)
    {
        using CancellationTokenSource stop = new();
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create(ScriptedCallbackPoint.AfterInspection, () =>
        {
            if (reason == "cancel")
            {
                stop.Cancel();
            }
        });
        DirectoryListing source = DualPaneSessionTestContext.Listing(@"C:\", ("item", DirectoryEntryKind.File));
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(source, null));
        _ = await fixture.Panes.NavigateAsync(PaneSide.Left, source.Location, CancellationToken.None);
        fixture.Port.EnqueueInspection(reason switch
        {
            "missing" => TransferConflictTestContext.Inspection(source.Entries[0].Path),
            "different" => FileCutTestContext.Inspect(GatewayTestContext.ParsePath(@"C:\other")),
            "failure" => FileInspectionOutcome.Failed(FileOperationFailureKind.AccessDenied),
            _ => FileCutTestContext.Inspect(source.Entries[0].Path),
        });
        ScriptedPasteOffer port = new();
        FileClipboardPublication result = await fixture.Panes.PublishAsync(port, OperationKind.Move, stop.Token);
        Assert.AreSame(FileClipboardPublication.Refused, result);
        Assert.AreEqual(0, port.Publications);
        Assert.HasCount(1, fixture.Port.Calls);
        Assert.IsTrue(fixture.Panes.Current.CanInteractWithPanes);
    }

    /// <summary>The last root changing prevents even the first root from reaching provider preflight.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task ExecuteAsyncWhenLastRootIsReplacedRejectsWholeCutAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        FileSystemPath first = GatewayTestContext.ParsePath(@"C:\first");
        FileSystemPath last = GatewayTestContext.ParsePath(@"C:\last");
        FileSystemPath target = GatewayTestContext.ParsePath(@"D:\target");
        FileInspectionSucceeded one = FileCutTestContext.Inspect(first);
        FileInspectionSucceeded two = FileCutTestContext.Inspect(last);
        fixture.Port.EnqueueInspection(one);
        fixture.Port.EnqueueInspection(two);
        FileCutSnapshot cut = await fixture.Gateway.CaptureCutAsync([first, last], CancellationToken.None);
        Assert.IsFalse(cut.Covers([last, first]));
        Assert.IsFalse(cut.Covers([first]));
        Assert.IsFalse(cut.Matches([one.Snapshot]));
        Assert.IsTrue(cut.Covers([GatewayTestContext.ParsePath(@"C:\FIRST"), last]));
        MoveRequest move = Assert.IsInstanceOfType<MoveRequest>(
            Assert.IsInstanceOfType<FileOperationRequestAccepted>(MoveRequest.Create([first, last], target)).Request);
        FileOperationRequest bound = Assert.IsInstanceOfType<FileOperationRequestAccepted>(move.BindCut(cut)).Request;
        fixture.Port.EnqueueInspection(one);
        fixture.Port.EnqueueInspection(FileInspectionOutcome.Succeeded(FileEntrySnapshot.Create(last,
            two.Snapshot.Identity, DeletionCapability.NotRequested, FileObjectIdentity.Create("replacement"))));
        FileOperationOutcome outcome = await fixture.Gateway.ExecuteAsync(bound, RecordingFileOperationProgress.Create(), CancellationToken.None);
        Assert.AreSame(FileOperationFailureKind.IdentityChanged, outcome.Failure);
        Assert.HasCount(4, fixture.Port.Calls);
        Assert.IsEmpty(outcome.Effects);
        Assert.IsEmpty(outcome.ProviderSteps);
    }

    /// <summary>Root, network and oversized selections must not initiate even one local inspection.</summary>
    [TestMethod]
    public async Task CaptureCutAsyncWhenOutsideLocalScopeDoesNotInspectAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        FileOperationGateway gateway = fixture.Gateway;
        FileSystemPath local = GatewayTestContext.ParsePath(@"C:\item");
        Assert.IsTrue((await gateway.CaptureCutAsync([], CancellationToken.None)).IsEmpty);
        Assert.IsTrue((await gateway.CaptureCutAsync(new FileSystemPath[FilePasteRequest.MaximumItems + 1], CancellationToken.None)).IsEmpty);
        Assert.IsTrue((await gateway.CaptureCutAsync([local], new CancellationToken(true))).IsEmpty);
        Assert.IsTrue((await gateway.CaptureCutAsync([GatewayTestContext.ParsePath(@"C:\")], CancellationToken.None)).IsEmpty);
        Assert.IsTrue((await gateway.CaptureCutAsync([local, GatewayTestContext.ParsePath(@"\\server\share\x")], CancellationToken.None)).IsEmpty);
        Assert.IsEmpty(fixture.Port.Calls);
    }

    /// <summary>Cancellation thrown by the provider cannot publish a Cut or strand the gateway lease.</summary>
    [TestMethod]
    public async Task CaptureCutAsyncWhenInspectionThrowsAfterCancellationReleasesLeaseAsync()
    {
        using CancellationTokenSource stop = new();
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create(ScriptedCallbackPoint.AfterInspection, () =>
        {
            if (!stop.IsCancellationRequested)
            {
                stop.Cancel();
                stop.Token.ThrowIfCancellationRequested();
            }
        });
        FileSystemPath item = GatewayTestContext.ParsePath(@"C:\item");
        fixture.Port.EnqueueInspection(FileCutTestContext.Inspect(item));
        FileCutSnapshot cancelled = await fixture.Gateway.CaptureCutAsync([item], stop.Token);
        Assert.IsTrue(cancelled.IsEmpty);
        fixture.Port.EnqueueInspection(FileCutTestContext.Inspect(item));
        Assert.IsTrue((await fixture.Gateway.CaptureCutAsync([item], CancellationToken.None)).Covers([item]));
    }

    /// <summary>No nested publication may inspect a new batch while a provider owns the lease.</summary>
    [TestMethod]
    public async Task CaptureCutAsyncWhenReenteredDoesNotInspectAgainAsync()
    {
        FileSystemPath item = GatewayTestContext.ParsePath(@"C:\item");
        FileOperationGateway? gateway = null;
        Task<FileCutSnapshot>? nested = null;
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create(ScriptedCallbackPoint.AfterInspection,
            () => nested = gateway?.CaptureCutAsync([item], CancellationToken.None));
        gateway = fixture.Gateway;
        fixture.Port.EnqueueInspection(FileCutTestContext.Inspect(item));
        Assert.IsTrue((await gateway.CaptureCutAsync([item], CancellationToken.None)).Covers([item]));
        Assert.IsNotNull(nested);
        Assert.IsTrue((await nested).IsEmpty);
        Assert.HasCount(1, fixture.Port.Calls);
    }

    /// <summary>Preserve the provider failure when the source disappeared. Do not present a new Move.</summary>
    [TestMethod]
    public async Task PasteAsyncWhenOriginalIsMissingPreservesNotFoundAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer port = new();
        await FileCutTestContext.PublishAsync(fixture, port);
        DirectoryListing target = await NavigateAsync(fixture);
        fixture.Port.EnqueueInspection(FileInspectionOutcome.Failed(FileOperationFailureKind.NotFound));
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        port.Supply(MoveRequest.Create(port.Sources, target.Location));
        port.Release();
        OperationCompleted stopped = Assert.IsInstanceOfType<OperationCompleted>((await PasteAsync(fixture, port)).Operation);
        Assert.AreSame(FileOperationFailureKind.NotFound, stopped.Outcome.Failure);
        Assert.IsEmpty(stopped.Outcome.Effects);
        Assert.AreEqual(0, port.Notifications);
        Assert.AreEqual(1, port.Disposals);
    }

    private static Task<DualPaneSnapshot> PasteAsync(DualPaneSessionTestContext fixture, ScriptedPasteOffer port)
    {
        return fixture.Panes.PasteAsync(port, RecordingDualPaneObserver.Create(), CancellationToken.None);
    }

    private static async Task<DirectoryListing> NavigateAsync(DualPaneSessionTestContext fixture)
    {
        DirectoryListing target = DualPaneSessionTestContext.Listing(@"D:\target");
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));
        _ = await fixture.Panes.NavigateAsync(PaneSide.Left, target.Location, CancellationToken.None);
        return target;
    }
}
