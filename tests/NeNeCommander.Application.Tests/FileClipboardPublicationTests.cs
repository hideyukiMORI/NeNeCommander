using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Application.Tests;

/// <summary>Copy and Cut reserve the existing pane operation without admitting a mutation.</summary>
[TestClass]
public sealed class FileClipboardPublicationTests
{
    /// <summary>Selection wins over focus and pending Cut blocks competing paste, transfer and side changes.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PublishAsyncWhenCutIsPendingHoldsOriginalSelectionAndAdmissionAsync()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        DirectoryListing left = await ListAsync(context);
        await HandleAsync(context, UserIntent.ToggleSelection);
        await HandleAsync(context, UserIntent.MoveNext);
        ScriptedPasteOffer port = new();
        context.Port.EnqueueInspection(FileCutTestContext.Inspect(left.Entries[0].Path));
        Task<FileClipboardPublication> pending = context.Panes.PublishAsync(port, OperationKind.Move, CancellationToken.None);
        Assert.IsFalse(context.Panes.Current.CanInteractWithPanes);
        Assert.AreSame(OperationKind.Move, port.Preference);
        Assert.HasCount(1, port.Sources);
        Assert.AreSame(left.Entries[0].Path, port.Sources[0]);
        await HandleAsync(context, UserIntent.ActivateOtherPane);
        await HandleAsync(context, UserIntent.Copy);
        _ = await context.Panes.PasteAsync(port, RecordingDualPaneObserver.Create(), CancellationToken.None);
        FileClipboardPublication competing = await context.Panes.PublishAsync(port, OperationKind.Copy, CancellationToken.None);
        Assert.AreSame(FileClipboardPublication.Refused, competing);
        Assert.AreSame(PaneSide.Left, context.Panes.Current.ActiveSide);
        Assert.AreEqual(1, port.Publications);
        Assert.AreEqual(0, port.Acquisitions);
        port.CompletePublication(FileClipboardPublication.Published);
        Assert.AreSame(FileClipboardPublication.Published, await pending);
        Assert.IsTrue(context.Panes.Current.CanInteractWithPanes);
        Assert.HasCount(1, context.Port.Calls);
        Assert.AreSame(FileInspectionPurpose.IdentityOnly, context.Port.InspectionPurposes[0]);
    }

    /// <summary>Escape targets this call and never compensates for a possibly delivered publication.</summary>
    [TestMethod]
    public async Task PublishAsyncWhenEscapeCancelsWaitsForPortAndPreservesUncertaintyAsync()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        DirectoryListing left = await ListAsync(context);
        ScriptedPasteOffer port = new();
        Task<FileClipboardPublication> pending = context.Panes.PublishAsync(port, OperationKind.Copy, CancellationToken.None);
        Assert.AreSame(OperationKind.Copy, port.Preference);
        Assert.AreSame(left.Entries[0].Path, port.Sources[0]);
        await HandleAsync(context, UserIntent.Escape);
        Assert.IsTrue(port.PublicationToken.IsCancellationRequested);
        Assert.IsFalse(context.Panes.Current.CanInteractWithPanes);
        Assert.IsFalse(pending.IsCompleted);
        port.CancelPublication();
        Assert.AreSame(FileClipboardPublication.Uncertain, await pending);
        Assert.IsTrue(context.Panes.Current.CanInteractWithPanes);
        Assert.AreEqual(1, port.Publications);
        Assert.IsEmpty(context.Port.Calls);
    }

    /// <summary>A confirmed marker after Escape cannot make the cancelled Cut available for Paste.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PublishAsyncWhenEscapePrecedesCutConfirmationRequiresNewCutAsync()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        DirectoryListing left = await ListAsync(context);
        context.Port.EnqueueInspection(FileCutTestContext.Inspect(left.Entries[0].Path));
        ScriptedPasteOffer port = new();
        Task<FileClipboardPublication> pending = context.Panes.PublishAsync(port, OperationKind.Move, CancellationToken.None);
        Assert.IsNotNull(port.Origin);
        await HandleAsync(context, UserIntent.Escape);
        Assert.IsTrue(port.PublicationToken.IsCancellationRequested);
        port.CompletePublication(FileClipboardPublication.Published);
        FileClipboardPublication publication = await pending;
        await HandleAsync(context, UserIntent.ActivateOtherPane);
        port.Supply(MoveRequest.Create(port.Sources, GatewayTestContext.ParsePath(@"C:\right")));
        port.Release();

        DualPaneSnapshot result = await context.Panes.PasteAsync(port, RecordingDualPaneObserver.Create(), CancellationToken.None);

        OperationRequestRejected rejected = Assert.IsInstanceOfType<OperationRequestRejected>(result.Operation);
        Assert.AreSame(FileOperationRequestFailureKind.InvalidOffer, rejected.Failure);
        Assert.HasCount(1, context.Port.Calls);
        Assert.AreEqual(1, port.Publications);
        Assert.AreEqual(1, port.Disposals);
        Assert.AreEqual(0, port.Notifications);
        Assert.AreSame(FileClipboardPublication.CutNotRetained, publication);
    }

    /// <summary>Copy has no session-local Cut binding to lose when the port confirms after Escape.</summary>
    [TestMethod]
    public async Task PublishAsyncWhenEscapePrecedesCopyConfirmationKeepsPublishedResultAsync()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        _ = await ListAsync(context);
        ScriptedPasteOffer port = new();
        Task<FileClipboardPublication> pending = context.Panes.PublishAsync(port, OperationKind.Copy, CancellationToken.None);
        await HandleAsync(context, UserIntent.Escape);
        Assert.IsTrue(port.PublicationToken.IsCancellationRequested);
        port.CompletePublication(FileClipboardPublication.Published);

        Assert.AreSame(FileClipboardPublication.Published, await pending);
        Assert.AreEqual(1, port.Publications);
        Assert.IsEmpty(context.Port.Calls);
    }

    /// <summary>Late cancellation does not turn a superseded publication into a new attempt.</summary>
    [TestMethod]
    public async Task PublishAsyncWhenReplacedKeepsPortResultAfterCancellationAsync()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        DirectoryListing left = await ListAsync(context);
        context.Port.EnqueueInspection(FileCutTestContext.Inspect(left.Entries[0].Path));
        ScriptedPasteOffer port = new();
        using CancellationTokenSource stop = new();
        Task<FileClipboardPublication> pending = context.Panes.PublishAsync(port, OperationKind.Move, stop.Token);
        stop.Cancel();
        port.CompletePublication(FileClipboardPublication.Replaced);
        Assert.AreSame(FileClipboardPublication.Replaced, await pending);
        Assert.AreEqual(1, port.Publications);
        Assert.AreSame(OperationActivity.Idle, context.Panes.Current.Operation);
        Assert.HasCount(1, context.Port.Calls);
        Assert.AreSame(FileInspectionPurpose.IdentityOnly, context.Port.InspectionPurposes[0]);
    }

    /// <summary>No provider work before admission, outside copy or move, or after cancellation.</summary>
    [TestMethod]
    public async Task PublishAsyncWhenIneligibleNeverCallsPortAsync()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        ScriptedPasteOffer port = new();
        Assert.AreSame(FileClipboardPublication.Refused,
            await context.Panes.PublishAsync(port, OperationKind.Copy, CancellationToken.None));
        _ = await ListAsync(context);
        Assert.AreSame(FileClipboardPublication.Refused,
            await context.Panes.PublishAsync(port, OperationKind.Delete, CancellationToken.None));
        using CancellationTokenSource stop = new();
        stop.Cancel();
        Assert.AreSame(FileClipboardPublication.Refused,
            await context.Panes.PublishAsync(port, OperationKind.Move, stop.Token));
        Assert.AreEqual(0, port.Publications);
        Assert.IsEmpty(context.Port.Calls);
    }

    private static async Task<DirectoryListing> ListAsync(DualPaneSessionTestContext context)
    {
        DirectoryListing left = DualPaneSessionTestContext.Listing(@"C:\left",
            ("a", DirectoryEntryKind.File), ("b", DirectoryEntryKind.File));
        await context.ListBothAsync(left, DualPaneSessionTestContext.Listing(@"C:\right"));
        return left;
    }

    private static async Task HandleAsync(DualPaneSessionTestContext context, UserIntent intent)
    {
        _ = await context.Panes.HandleAsync(intent, RecordingDualPaneObserver.Create(), CancellationToken.None);
    }
}
