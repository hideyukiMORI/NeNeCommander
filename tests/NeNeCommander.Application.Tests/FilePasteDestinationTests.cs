using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Checks paste capture against real session snapshots without clipboard input.</summary>
[TestClass]
public sealed class FilePasteDestinationTests
{
    /// <summary>An empty listed active folder suffices even when the passive pane is absent.</summary>
    [TestMethod]
    public async Task CaptureWhenOnlyActivePaneIsListedKeepsItsExactDestination()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        Assert.IsNull(FilePasteDestination.Capture(context.Panes.Current));
        DirectoryListing left = DualPaneSessionTestContext.Listing(@"C:\left");
        context.Left.Enqueue(DirectoryReadOutcome.Succeeded(left, null));
        DualPaneSnapshot listed = await context.Panes.NavigateAsync(PaneSide.Left, left.Location, CancellationToken.None);

        FilePasteDestination destination = Capture(listed);

        Assert.AreSame(PaneSide.Left, destination.Side);
        Assert.AreSame(left.Location, destination.Location);
        Assert.IsTrue(destination.Matches(context.Panes.Current, Request(OperationKind.Copy, destination.Location), CancellationToken.None));
        Assert.IsEmpty(context.Port.Calls);
    }

    /// <summary>Switching active sides changes future capture without redirecting earlier requests.</summary>
    [TestMethod]
    public async Task MatchesWhenActiveSideChangesRejectsLateRequestEvenAtSamePath()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        DirectoryListing left = DualPaneSessionTestContext.Listing(@"C:\same");
        DirectoryListing right = DualPaneSessionTestContext.Listing(@"C:\same");
        await context.ListBothAsync(left, right);
        FilePasteDestination original = Capture(context.Panes.Current);
        FileOperationRequest request = Request(OperationKind.Move, original.Location);

        DualPaneSnapshot changed = await context.Panes.HandleAsync(UserIntent.ActivateOtherPane, RecordingDualPaneObserver.Create(), CancellationToken.None);

        Assert.IsFalse(original.Matches(changed, request, CancellationToken.None));
        FilePasteDestination next = Capture(changed);
        Assert.AreSame(PaneSide.Right, next.Side);
        Assert.AreSame(right.Location, next.Location);
        Assert.IsFalse(next.Matches(changed, request, CancellationToken.None));
        Assert.IsTrue(next.Matches(changed, Request(OperationKind.Move, next.Location), CancellationToken.None));
    }

    /// <summary>A stale result cannot be revived by rereading the original listing object.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task MatchesWhenCancelledOrReloadedRejectsOriginalRequest()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        DirectoryListing left = DualPaneSessionTestContext.Listing(@"C:\left");
        await context.ListBothAsync(left, DualPaneSessionTestContext.Listing(@"C:\right"));
        FilePasteDestination destination = Capture(context.Panes.Current);
        FileOperationRequest request = Request(OperationKind.Copy, destination.Location);
        using CancellationTokenSource cancellation = new();
        await cancellation.CancelAsync();
        Assert.IsFalse(destination.Matches(context.Panes.Current, request, cancellation.Token));

        context.Left.Enqueue(DirectoryReadOutcome.Succeeded(left, null));
        DualPaneSnapshot refreshed = await context.Panes.NavigateAsync(PaneSide.Left, left.Location, CancellationToken.None);

        Assert.IsFalse(destination.Matches(refreshed, request, CancellationToken.None));
        Assert.IsEmpty(context.Port.Calls);
    }

    /// <summary>Shared operation and pending read ownership take precedence over paste.</summary>
    [TestMethod]
    public async Task CaptureWhenBusyDeclinesBeforeAcquisition()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        DirectoryListing left = DualPaneSessionTestContext.Listing(@"C:\left");
        await context.ListBothAsync(left, DualPaneSessionTestContext.Listing(@"C:\right"));
        DualPaneSnapshot before = context.Panes.Current;
        PaneSnapshot busy = before.Right.WithActivity(new PaneLoading(left.Location));
        Assert.IsNull(FilePasteDestination.Capture(new DualPaneSnapshot(before.Left, busy, PaneSide.Left, before.Operation)));

        DualPaneSnapshot naming = await context.Panes.HandleAsync(UserIntent.CreateDirectory, RecordingDualPaneObserver.Create(), CancellationToken.None);

        Assert.IsNull(FilePasteDestination.Capture(naming));
        Assert.IsEmpty(context.Port.Calls);
    }

    /// <summary>Even a successful unrelated operation cannot qualify for paste completion.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task MatchesWhenRequestIsNotTransferRejectsUnrelatedSuccess()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        await context.ListBothAsync(DualPaneSessionTestContext.Listing(@"C:\left"), DualPaneSessionTestContext.Listing(@"C:\right"));
        DualPaneSnapshot snapshot = context.Panes.Current;
        FilePasteDestination destination = Capture(snapshot);
        FileOperationRequest unrelated = Assert.IsInstanceOfType<FileOperationRequestAccepted>(
            DeleteRequest.Create([GatewayTestContext.ParsePath(@"D:\item")], null)).Request;

        Assert.IsFalse(destination.Matches(snapshot, unrelated, CancellationToken.None));
        Assert.IsFalse(FilePasteCompletion.IsComplete(unrelated, FileOperationOutcome.Succeeded(FileOperationEffectSummary.Empty)));
        Assert.IsEmpty(context.Port.Calls);
    }

    /// <summary>Missing state and request arguments are checked even before cancellation short-circuits matching.</summary>
    [TestMethod]
    public async Task MatchesWhenArgumentsAreMissingGuardsBeforeCancellation()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        await context.ListBothAsync(DualPaneSessionTestContext.Listing(@"C:\left"), DualPaneSessionTestContext.Listing(@"C:\right"));
        DualPaneSnapshot snapshot = context.Panes.Current;
        FilePasteDestination destination = Capture(snapshot);
        FileOperationRequest request = Request(OperationKind.Copy, destination.Location);
        CancellationToken cancelled = new(true);

        Assert.AreEqual("before", NullGuardAssertions.AssertInternalMethodNullGuard(
            typeof(FilePasteDestination), nameof(FilePasteDestination.Capture), null, [null]).ParamName);
        Assert.AreEqual("current", NullGuardAssertions.AssertInternalMethodNullGuard(
            typeof(FilePasteDestination), nameof(FilePasteDestination.Matches), destination, [null, request, cancelled]).ParamName);
        Assert.AreEqual("request", NullGuardAssertions.AssertInternalMethodNullGuard(
            typeof(FilePasteDestination), nameof(FilePasteDestination.Matches), destination, [snapshot, null, cancelled]).ParamName);
    }

    private static FilePasteDestination Capture(DualPaneSnapshot snapshot)
    {
        return Assert.IsInstanceOfType<FilePasteDestination>(FilePasteDestination.Capture(snapshot));
    }

    private static FileOperationRequest Request(OperationKind kind, FileSystemPath location)
    {
        return Assert.IsInstanceOfType<FileOperationRequestAccepted>(FilePasteRequest.Create([@"D:\item"], kind, location)).Request;
    }
}
