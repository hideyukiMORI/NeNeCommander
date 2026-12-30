using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves ordinary preview captures only focused entries under the exact pane and input authority.</summary>
[TestClass]
public sealed class PanePreviewAuthorityTests
{
    /// <summary>Preview follows focus while preserving marks, and capture itself performs no read or mutation.</summary>
    [TestMethod]
    public async Task CaptureWhenFocusMovesCapturesFocusedEntryWithoutChangingMarksAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        _ = await context.HandleAsync(UserIntent.ToggleSelection);
        _ = await context.HandleAsync(UserIntent.MoveNext);
        DualPaneSnapshot before = context.Session.Current.Panes;
        PaneState state = CommanderContextTestContext.StateOf(before.Left);
        PanePreviewReceipt receipt = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Session.Selection.CapturePanePreview());

        Assert.AreSame(state.VisibleEntries[1], receipt.Entry);
        Assert.AreSame(PaneSide.Left, receipt.Side);
        Assert.IsTrue(context.Session.Selection.CanPreviewPane(receipt));
        Assert.AreSame(before.Left, context.Session.Current.Panes.Left);
        Assert.AreSame(before.Right, context.Session.Current.Panes.Right);
        Assert.HasCount(1, state.Selection);
        Assert.AreSame(state.VisibleEntries[0].Path, state.Selection[0]);
        Assert.HasCount(1, context.Panes.Left.Requests);
        Assert.HasCount(1, context.Panes.Right.Requests);
        Assert.IsEmpty(context.Panes.Port.Calls);
    }

    /// <summary>Unlisted and empty panes cannot fabricate a target from a pathname or stale selection.</summary>
    [TestMethod]
    public async Task CaptureWithoutListedFocusedEntryReturnsNoReceiptAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        Assert.IsNull(context.Session.Selection.CapturePanePreview());
        await context.Panes.ListBothAsync(DualPaneSessionTestContext.Listing(@"C:\empty"), CommanderContextTestContext.Listing(@"C:\right"));
        Assert.IsNull(context.Session.Selection.CapturePanePreview());
        _ = await context.HandleAsync(UserIntent.ActivateOtherPane);
        PanePreviewReceipt receipt = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Session.Selection.CapturePanePreview());
        Assert.AreSame(PaneSide.Right, receipt.Side);
        Assert.IsTrue(context.Session.Selection.CanPreviewPane(receipt));
    }

    /// <summary>Supplies the actual transient owners that exclude ordinary preview.</summary>
    public static IEnumerable<object[]> ExcludingIntents()
    {
        return [[UserIntent.OpenHelp], [UserIntent.OpenWindowAdjustment], [UserIntent.OpenLocations],
            [UserIntent.OpenCommandPalette], [UserIntent.OpenPaneFilter]];
    }

    /// <summary>Current modal input ownership invalidates an earlier receipt and rejects new capture.</summary>
    [TestMethod]
    [DynamicData(nameof(ExcludingIntents))]
    public async Task CaptureWhenAnotherScopeOwnsInputRefusesOldAndNewReceiptAsync(UserIntent intent)
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        PanePreviewReceipt before = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Session.Selection.CapturePanePreview());
        _ = await context.HandleAsync(intent);

        Assert.IsFalse(context.Session.Selection.PanePreviewContextAvailable);
        Assert.IsFalse(context.Session.Selection.CanPreviewPane(before));
        Assert.IsNull(context.Session.Selection.CapturePanePreview());
    }

    /// <summary>Either pane revision, side changes and a different commander invalidate exact captured authority.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-028")]
    public async Task ReceiptRejectsForeignOwnerAndChangedPaneReferencesAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        using CommanderContextTestContext foreign = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        await foreign.ListBothAsync();
        PanePreviewReceipt receipt = Assert.IsInstanceOfType<PanePreviewReceipt>(context.Session.Selection.CapturePanePreview());
        DualPaneSnapshot panes = context.Session.Current.Panes;

        Assert.IsFalse(receipt.Retains(foreign.Session, panes));
        Assert.IsFalse(foreign.Session.Selection.CanPreviewPane(receipt));
        Assert.IsFalse(receipt.Retains(context.Session, new DualPaneSnapshot(panes.Left, panes.Right, PaneSide.Right, panes.Operation)));
        Assert.IsFalse(receipt.Retains(context.Session, new DualPaneSnapshot(panes.Left with { }, panes.Right, panes.ActiveSide, panes.Operation)));
        Assert.IsFalse(receipt.Retains(context.Session, new DualPaneSnapshot(panes.Left, panes.Right with { }, panes.ActiveSide, panes.Operation)));
        _ = await context.HandleAsync(UserIntent.MoveNext);
        Assert.IsFalse(context.Session.Selection.CanPreviewPane(receipt));
        Assert.IsTrue(context.Session.Selection.CanPreviewPane(Assert.IsInstanceOfType<PanePreviewReceipt>(context.Session.Selection.CapturePanePreview())));
    }

    /// <summary>A trusted malformed receipt still needs listed content and its exact focused path reference.</summary>
    [TestMethod]
    public async Task ReceiptRejectsUnlistedOrNonfocusedTrustedEntryAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        DualPaneSnapshot panes = context.Session.Current.Panes;
        PaneState state = CommanderContextTestContext.StateOf(panes.Left);
        PanePreviewReceipt otherEntry = new(context.Session, panes, state.VisibleEntries[1]);
        DualPaneSnapshot unlisted = new(PaneSnapshot.Initial, panes.Right, PaneSide.Left, panes.Operation);
        PanePreviewReceipt absent = new(context.Session, unlisted, state.VisibleEntries[0]);

        Assert.IsFalse(otherEntry.Retains(context.Session, panes));
        Assert.IsFalse(absent.Retains(context.Session, unlisted));
        Assert.AreEqual("receipt", Assert.ThrowsExactly<ArgumentNullException>(() => context.Session.Selection.CanPreviewPane(null!)).ParamName);
    }
}
