using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves exact cancellation, drain completion and permanent stop at the Application owner.</summary>
[TestClass]
public sealed class SelectionCancellationContractTests
{
    /// <summary>Picker input prevents underlying pane commands and Escape keeps the source until explicit completion.</summary>
    [TestMethod]
    public async Task EscapeWhilePickerOpenRetainsSourceUntilExactCancellationCompletesAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResults result = Publish(context, open);
        DualPaneSnapshot panes = context.Session.Current.Panes;
        _ = await context.HandleAsync(UserIntent.MoveNext);
        Assert.AreSame(panes.Left, context.Session.Current.Panes.Left);
        Assert.AreSame(result, context.Session.Selection.CurrentSelectionResults);
        _ = await context.HandleAsync(UserIntent.Escape);
        SelectionCancelling cancelling = Assert.IsInstanceOfType<SelectionCancelling>(context.Session.Current.Scopes.Selection);
        Assert.AreSame(open.Source, cancelling.Source);
        Assert.IsNull(context.Session.Selection.CurrentSelectionResults);
        context.Session.Selection.CompleteSelectionCancellation(cancelling with { });
        Assert.AreSame(cancelling, context.Session.Current.Scopes.Selection);
        _ = await context.HandleAsync(UserIntent.MoveNext);
        Assert.AreSame(panes.Left, context.Session.Current.Panes.Left);
        context.Session.Selection.CompleteSelectionCancellation(cancelling);

        _ = Assert.IsInstanceOfType<SelectionClosed>(context.Session.Current.Scopes.Selection);
        Assert.AreSame(open.Source.Side, Assert.IsInstanceOfType<SelectionClosed>(context.Session.Current.Scopes.Selection).FileListFocusSide);
        context.Session.Selection.CancelSelection(open);
        _ = Assert.IsInstanceOfType<SelectionClosed>(context.Session.Current.Scopes.Selection);
    }

    /// <summary>Cancellation after a pane revision closes without restoring the obsolete captured focus.</summary>
    [TestMethod]
    public async Task ReconcileAfterPaneChangeCancelsAndDropsOldFocusAuthorityAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        Assert.AreSame(open, context.Session.Selection.ReconcileSelection());
        _ = await context.Panes.Panes.HandleAsync(UserIntent.ActivateOtherPane, RecordingDualPaneObserver.Create(), CancellationToken.None);
        SelectionCancelling cancelling = Assert.IsInstanceOfType<SelectionCancelling>(context.Session.Selection.ReconcileSelection());
        context.Session.Selection.CompleteSelectionCancellation(cancelling);

        Assert.AreSame(SelectionState.Closed, context.Session.Current.Scopes.Selection);
        Assert.AreSame(PaneSide.Right, context.Session.Current.Panes.ActiveSide);
        Assert.AreSame(SelectionState.Closed, context.Session.Selection.ReconcileSelection());
    }

    /// <summary>A query change detects lost source ownership; stale cancellation cannot close its replacement.</summary>
    [TestMethod]
    public async Task QueryAfterPaneRevisionCancelsWithoutPublishingOldRowsAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResults result = Publish(context, open);
        _ = await context.Panes.Panes.HandleAsync(UserIntent.MoveNext, RecordingDualPaneObserver.Create(), CancellationToken.None);
        SelectionCancelling cancelling = Assert.IsInstanceOfType<SelectionCancelling>(context.Session.Selection.ChangeSelectionQuery(open, "next"));
        Assert.IsNull(context.Session.Selection.PublishSelection(open, open.Query, result.Candidates, SelectionResultStatus.Complete));
        context.Session.Selection.CompleteSelectionCancellation(cancelling);
        SelectionPickerOpen replacement = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        context.Session.Selection.CancelSelection(open);
        context.Session.Selection.CompleteSelectionCancellation(cancelling);

        Assert.AreSame(replacement, context.Session.Current.Scopes.Selection);
        Assert.AreSame(replacement, context.Session.Selection.ChangeSelectionQuery(open, "obsolete"));
    }

    /// <summary>Cancelled action completion consumes no candidate and permanently refuses duplicate completion.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task CompleteWithCancelledTokenRetiresPendingActionWithoutDispatchAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResults results = Publish(context, open);
        PendingSelectionAction pending = Assert.IsInstanceOfType<PendingSelectionAction>(context.Session.Selection.BeginSelection(open, results, results.Candidates[0]));
        DualPaneSnapshot panes = context.Session.Current.Panes;
        _ = await context.HandleAsync(UserIntent.MoveNext);
        Assert.AreSame(pending, context.Session.Current.Scopes.Selection);
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        CommanderSnapshot after = await context.Session.CompleteSelectionAsync(pending, new RecordingCommanderObserver(), cancellation.Token);
        CommanderSnapshot repeated = await context.Session.CompleteSelectionAsync(pending, new RecordingCommanderObserver(), CancellationToken.None);

        _ = Assert.IsInstanceOfType<SelectionClosed>(after.Scopes.Selection);
        Assert.AreSame(open.Source.Side, Assert.IsInstanceOfType<SelectionClosed>(after.Scopes.Selection).FileListFocusSide);
        Assert.AreSame(after.Scopes.Selection, repeated.Scopes.Selection);
        Assert.AreSame(panes.Left, after.Panes.Left);
        Assert.IsEmpty(context.Panes.Port.Calls);
    }

    /// <summary>Stop releases results and refuses later source opens, ordinary input and pending completion.</summary>
    [TestMethod]
    public async Task StopDuringPendingActionPermanentlyClosesAdmissionAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResults results = Publish(context, open);
        PendingSelectionAction pending = Assert.IsInstanceOfType<PendingSelectionAction>(context.Session.Selection.BeginSelection(open, results, results.Candidates[0]));
        context.Session.Selection.StopSelection();
        SelectionStopped stopped = Assert.IsInstanceOfType<SelectionStopped>(context.Session.Current.Scopes.Selection);
        _ = await context.HandleAsync(UserIntent.Escape);
        _ = await context.Session.CompleteSelectionAsync(pending, new RecordingCommanderObserver(), CancellationToken.None);
        context.Session.Selection.CancelSelection(stopped);

        Assert.AreSame(stopped, context.Session.Selection.OpenSelection(SelectionSourceKind.Commands));
        Assert.IsNull(context.Session.Selection.CurrentSelectionResults);
        Assert.IsFalse(context.Session.Selection.PanePreviewContextAvailable);
        Assert.IsNull(context.Session.Selection.CapturePanePreview());
        Assert.IsEmpty(context.Panes.Port.Calls);
    }

    private static SelectionResults Publish(CommanderContextTestContext context, SelectionPickerOpen open)
    {
        return Assert.IsInstanceOfType<SelectionResults>(context.Session.Selection.PublishSelection(open, open.Query, open.Source.Candidates, SelectionResultStatus.Complete));
    }
}
