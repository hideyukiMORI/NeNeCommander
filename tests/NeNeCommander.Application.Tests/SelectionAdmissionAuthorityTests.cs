using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Commands;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves exact admission receipts and focus authority at the shared selection owner.</summary>
[TestClass]
public sealed class SelectionAdmissionAuthorityTests
{
    /// <summary>A listed pane does not grant the palette another scope's input authority.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task OpenWhenAnotherScopeOwnsInputRefusesPaletteAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();

        SelectionState result = context.Palette.Open(context.Session.Current.Panes,
            CommandSurface.Palette, InteractionOwnership.AnotherScopeOwnsInput);

        Assert.AreSame(SelectionState.Closed, result);
        Assert.AreSame(result, context.Palette.Current);
    }

    /// <summary>Palette admission cannot replace the picker even when selection owns input.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task OpenWhenPickerOwnsInputRefusesPaletteReplacementAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionState picker = context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems);
        _ = Assert.IsInstanceOfType<SelectionPickerOpen>(picker);

        SelectionState result = context.Palette.Open(context.Session.Current.Panes,
            CommandSurface.Palette, InteractionOwnership.ScopeOwnsInput);

        Assert.AreSame(picker, result);
        Assert.AreSame(picker, context.Palette.Current);
    }

    /// <summary>Cancellation loses its captured focus target when either pane authority changes.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task ValidateCancellationAfterPaneRevisionClosesWithoutFocusAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        CommandPaletteOpen open = Assert.IsInstanceOfType<CommandPaletteOpen>(context.Palette.Open(
            context.Session.Current.Panes, CommandSurface.Palette, InteractionOwnership.ScopeOwnsInput));
        _ = await context.Panes.Panes.HandleAsync(UserIntent.ActivateOtherPane,
            RecordingDualPaneObserver.Create(), CancellationToken.None);

        CommandPaletteValidation result = context.Palette.Validate(UserIntent.CancelCommandPalette(open),
            context.Session.Current.Panes, InteractionOwnership.ScopeOwnsInput);

        Assert.AreSame(CommandPaletteValidation.NothingToDispatch, result);
        Assert.AreSame(SelectionState.Closed, context.Palette.Current);
        Assert.IsNull(Assert.IsInstanceOfType<SelectionClosed>(context.Palette.Current).FileListFocusSide);
        Assert.AreSame(PaneSide.Right, context.Session.Current.Panes.ActiveSide);
    }

    /// <summary>Republishing the same query retires the previous result's submission authority.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task BeginRequiresCurrentPublishedResultReferenceAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResults previous = Publish(context, open);
        SelectionResults current = Publish(context, open);
        SelectionCandidate candidate = current.Candidates[0];

        Assert.AreSame(previous.Query, current.Query);
        Assert.AreNotSame(previous, current);
        Assert.IsFalse(context.Session.Selection.CanBeginSelection(open, previous, candidate));
        Assert.IsNull(context.Session.Selection.BeginSelection(open, previous, candidate));
        Assert.IsTrue(context.Session.Selection.CanBeginSelection(open, current, candidate));
        Assert.AreSame(current, context.Session.Selection.CurrentSelectionResults);
        Assert.AreSame(open, context.Palette.Current);
    }

    /// <summary>Preview requires exact current query, result and candidate references, including a valid positive control.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task PreviewRequiresCurrentQueryResultAndCandidateReferencesAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        Assert.AreEqual(string.Empty, open.Query.Text);
        SelectionResults previous = Publish(context, open);
        SelectionResults current = Publish(context, open);
        PaneSelectionCandidate candidate = Assert.IsInstanceOfType<PaneSelectionCandidate>(current.Candidates[0]);

        Assert.IsTrue(context.Session.Selection.CanPreviewSelection(open, current, candidate));
        Assert.IsFalse(context.Session.Selection.CanPreviewSelection(open, previous, candidate));
        Assert.IsFalse(context.Session.Selection.CanPreviewSelection(open, current, candidate with { }));
        SelectionPickerOpen replacement = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.ChangeSelectionQuery(open, "next"));
        Assert.IsFalse(context.Session.Selection.CanPreviewSelection(open, current, candidate));
        Assert.AreSame(replacement, context.Palette.Current);
        Assert.IsNull(context.Session.Selection.CurrentSelectionResults);
        Assert.IsEmpty(context.Panes.Port.Calls);
    }

    /// <summary>Cancelled action completion cannot restore a focus target from obsolete pane authority.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task CancelledPendingActionAfterPaneRevisionDropsCapturedFocusAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResults results = Publish(context, open);
        PendingSelectionAction pending = Assert.IsInstanceOfType<PendingSelectionAction>(context.Session.Selection.BeginSelection(open, results, results.Candidates[0]));
        context.Session.Selection.CancelSelection(pending);
        _ = Assert.IsInstanceOfType<SelectionCancelling>(context.Palette.Current);
        _ = await context.Panes.Panes.HandleAsync(UserIntent.ActivateOtherPane,
            RecordingDualPaneObserver.Create(), CancellationToken.None);

        CommanderSnapshot after = await context.Session.CompleteSelectionAsync(pending,
            new RecordingCommanderObserver(), CancellationToken.None);

        Assert.AreSame(SelectionState.Closed, after.Scopes.Selection);
        Assert.IsNull(Assert.IsInstanceOfType<SelectionClosed>(after.Scopes.Selection).FileListFocusSide);
        Assert.AreSame(PaneSide.Right, after.Panes.ActiveSide);
        Assert.IsEmpty(context.Panes.Port.Calls);
    }

    private static SelectionResults Publish(CommanderContextTestContext context, SelectionPickerOpen open)
    {
        return Assert.IsInstanceOfType<SelectionResults>(context.Session.Selection.PublishSelection(
            open, open.Query, open.Source.Candidates, SelectionResultStatus.Complete));
    }
}
