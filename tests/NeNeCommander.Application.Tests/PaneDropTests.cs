using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves file gestures take the existing guarded transfer path.</summary>
[TestClass]
public sealed class PaneDropTests
{
    /// <summary>The overlaid folder stays the destination and a native offer is Copy only.</summary>
    [TestMethod]
    public async Task DropAsyncWhenExternalCopiesToVisibleFolderOnceAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        DirectoryListing left = DualPaneSessionTestContext.Listing(@"C:\left", ("item", DirectoryEntryKind.File));
        DirectoryListing right = DualPaneSessionTestContext.Listing(@"C:\right", ("into", DirectoryEntryKind.Directory));
        await fixture.ListBothAsync(left, right);
        PaneDropTarget? target = PaneDropTarget.Capture(fixture.Panes.Current, PaneSide.Right, right.Entries[0]);
        Assert.IsNotNull(target);
        PaneDrop? drop = PaneDrop.External([@"C:\left\item"], target);
        Assert.IsNotNull(drop);
        Assert.AreSame(OperationKind.Copy, drop.Kind);
        fixture.Port.EnqueueInspection(DualPaneSessionTestContext.Inspection(left.Entries[0].Path));
        fixture.Port.EnqueuePreflight(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        fixture.Port.EnqueueCopy(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        fixture.Port.EnqueueVerification(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(left, null));
        fixture.Right.Enqueue(DirectoryReadOutcome.Succeeded(right, null));
        DualPaneSnapshot result = await fixture.Panes.HandleAsync(drop, RecordingDualPaneObserver.Create(), CancellationToken.None);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, Assert.IsInstanceOfType<OperationCompleted>(result.Operation).Outcome.Completion);
        Assert.AreEqual(@"Preflight:C:\right\into", fixture.Port.Calls[1]);
        Assert.IsNull(drop.Take(result));
        Assert.HasCount(4, fixture.Port.Calls);
        Assert.IsEmpty(fixture.Port.DeletionModes);
    }

    /// <summary>Reject mixed providers, self, cycles and stale rows before any effects.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task DropAsyncWhenInvalidOrStaleRejectsEntireOfferAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        DirectoryListing left = DualPaneSessionTestContext.Listing(@"C:\left", ("item", DirectoryEntryKind.File));
        await fixture.ListBothAsync(left, DualPaneSessionTestContext.Listing(@"C:\right\child"));
        DualPaneSnapshot before = fixture.Panes.Current;
        Assert.IsNull(PaneDropTarget.Capture(before, PaneSide.Left, left.Entries[0]));
        PaneDropTarget? target = PaneDropTarget.Capture(before, PaneSide.Right, null);
        Assert.IsNotNull(target);
        Assert.IsNull(PaneDrop.External([@"C:\left\item", @"\\host\share\other"], target));
        Assert.IsNull(PaneDrop.External([@"C:\left\item", @"C:\LEFT\ITEM"], target));
        Assert.IsNull(PaneDrop.External([@"C:\right\child\item"], target));
        Assert.IsNull(PaneDrop.External([@"C:\right"], target));
        PaneDrag? drag = PaneDrag.Capture(before, PaneSide.Left, left.Entries[0]);
        Assert.IsNotNull(drag);
        Assert.IsNull(PaneDrop.Local(drag, target, OperationKind.Move));
        PaneDrop? drop = PaneDrop.Local(drag, target, OperationKind.Copy);
        Assert.IsNotNull(drop);
        drag.Retire();
        Assert.IsNull(drop.Take(before));
        PaneDrop? foreign = PaneDrop.External([@"C:\left\item"], target);
        Assert.IsNotNull(foreign);
        DirectoryListing other = DualPaneSessionTestContext.Listing(@"C:\other");
        fixture.Right.Enqueue(DirectoryReadOutcome.Succeeded(other, null));
        DualPaneSnapshot changed = await fixture.Panes.NavigateAsync(PaneSide.Right, other.Location, CancellationToken.None);
        Assert.IsNull(foreign.Take(changed));
        Assert.IsNull(foreign.Take(before));
        Assert.IsEmpty(fixture.Port.Calls);
    }

    /// <summary>A local Move uses the gateway once after stable identity verification.</summary>
    [TestMethod]
    public async Task DropAsyncWhenLocalSourceUnchangedMovesOnceAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        DirectoryListing left = DualPaneSessionTestContext.Listing(@"C:\left", ("item", DirectoryEntryKind.File));
        await fixture.ListBothAsync(left, DualPaneSessionTestContext.Listing(@"C:\right"));
        DualPaneSnapshot before = fixture.Panes.Current;
        PaneDrag? drag = PaneDrag.Capture(before, PaneSide.Left, left.Entries[0]);
        Assert.IsNotNull(drag);
        fixture.Port.EnqueueInspection(FileCutTestContext.Inspect(left.Entries[0].Path));
        await fixture.Panes.PrepareDragAsync(drag, CancellationToken.None);
        PaneDropTarget? target = PaneDropTarget.Capture(before, PaneSide.Right, null);
        Assert.IsNotNull(target);
        PaneDrop? drop = PaneDrop.Local(drag, target, OperationKind.Move);
        Assert.IsNotNull(drop);
        fixture.Port.EnqueueInspection(FileCutTestContext.Inspect(left.Entries[0].Path));
        fixture.Port.EnqueuePreflight(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        fixture.Port.EnqueueCopy(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        fixture.Port.EnqueueVerification(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        fixture.Port.EnqueueDeletion(ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded, ProviderStepReceipt.Empty));
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(DualPaneSessionTestContext.Listing(@"C:\left"), null));
        fixture.Right.Enqueue(DirectoryReadOutcome.Succeeded(DualPaneSessionTestContext.Listing(@"C:\right", ("item", DirectoryEntryKind.File)), null));
        DualPaneSnapshot result = await fixture.Panes.HandleAsync(drop, RecordingDualPaneObserver.Create(), CancellationToken.None);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, Assert.IsInstanceOfType<OperationCompleted>(result.Operation).Outcome.Completion);
        Assert.IsNull(drop.Take(before));
        Assert.HasCount(6, fixture.Port.Calls);
        Assert.HasCount(1, fixture.Port.DeletionModes);
    }

    /// <summary>Identity lost after drag start rejects a Move before the first transfer step.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task DropAsyncWhenLocalSourceReplacedRejectsMoveAndReplayAsync()
    {
        using DualPaneSessionTestContext fixture = DualPaneSessionTestContext.Create();
        DirectoryListing left = DualPaneSessionTestContext.Listing(@"C:\left", ("item", DirectoryEntryKind.File));
        await fixture.ListBothAsync(left, DualPaneSessionTestContext.Listing(@"C:\right"));
        DualPaneSnapshot before = fixture.Panes.Current;
        PaneDrag? drag = PaneDrag.Capture(before, PaneSide.Left, left.Entries[0]);
        Assert.IsNotNull(drag);
        fixture.Port.EnqueueInspection(FileCutTestContext.Inspect(left.Entries[0].Path));
        await fixture.Panes.PrepareDragAsync(drag, CancellationToken.None);
        PaneDropTarget? target = PaneDropTarget.Capture(before, PaneSide.Right, null);
        Assert.IsNotNull(target);
        PaneDrop? drop = PaneDrop.Local(drag, target, OperationKind.Move);
        Assert.IsNotNull(drop);
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(left, null));
        fixture.Right.Enqueue(DirectoryReadOutcome.Succeeded(DualPaneSessionTestContext.Listing(@"C:\right"), null));
        fixture.Port.EnqueueInspection(DualPaneSessionTestContext.Inspection(left.Entries[0].Path));
        DualPaneSnapshot result = await fixture.Panes.HandleAsync(drop, RecordingDualPaneObserver.Create(), CancellationToken.None);
        Assert.AreSame(FileOperationFailureKind.IdentityChanged, Assert.IsInstanceOfType<OperationCompleted>(result.Operation).Outcome.Failure);
        Assert.IsNull(drop.Take(before));
        Assert.IsFalse(drag.Matches(before));
        Assert.HasCount(2, fixture.Port.Calls);
        Assert.IsEmpty(fixture.Port.DeletionModes);
    }
}
