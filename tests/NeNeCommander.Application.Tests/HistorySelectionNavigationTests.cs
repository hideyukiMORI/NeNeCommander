using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves history visits preserve captured identity and single-dispatch authority through navigation.</summary>
[TestClass]
public sealed class HistorySelectionNavigationTests
{
    /// <summary>Repeated paths remain separate chronological visits and each selected visit dispatches exactly once.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    public async Task CompleteSelectionWhenVisitIsCurrentNavigatesExactCapturedPathOnceAsync(int ordinal)
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        foreach (string path in new[] { @"C:\next", @"C:\left" })
        {
            DirectoryListing listing = CommanderSessionTestValues.EmptyListing(path);
            context.Panes.Left.Enqueue(DirectoryReadOutcome.Succeeded(listing, null));
            _ = await context.Session.NavigateAsync(PaneSide.Left, listing.Location, CancellationToken.None);
        }
        PaneSnapshot passive = context.Session.Current.Panes.Right;
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.RecentLocations));
        Assert.HasCount(3, open.Source.Candidates);
        HistorySelectionCandidate candidate = Assert.IsInstanceOfType<HistorySelectionCandidate>(open.Source.Candidates[ordinal]);
        Assert.AreEqual(2 - ordinal, candidate.VisitIndex);
        Assert.AreEqual(ordinal == 1 ? @"C:\next" : @"C:\left", candidate.Path.CanonicalText);
        Assert.AreNotSame(open.Source.Candidates[0], open.Source.Candidates[2]);
        Assert.IsNull(context.Session.Selection.PublishSelection(open, open.Query, [candidate with { }], SelectionResultStatus.Complete));
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Session.Selection.PublishSelection(open, open.Query, [candidate], SelectionResultStatus.Complete));
        Assert.IsFalse(context.Session.Selection.CanPreviewSelection(open, results, candidate));
        PendingSelectionAction pending = Assert.IsInstanceOfType<PendingSelectionAction>(context.Session.Selection.BeginSelection(open, results, candidate));
        DirectoryListing target = CommanderSessionTestValues.EmptyListing(candidate.Path.CanonicalText);
        context.Panes.Left.Enqueue(DirectoryReadOutcome.Succeeded(target, null));

        CommanderSnapshot after = await context.Session.CompleteSelectionAsync(pending, new RecordingCommanderObserver(), CancellationToken.None);
        _ = await context.Session.CompleteSelectionAsync(pending, new RecordingCommanderObserver(), CancellationToken.None);

        Assert.AreSame(candidate.Path, context.Panes.Left.Requests[^1].Location);
        Assert.AreSame(target, Assert.IsInstanceOfType<PaneContentListed>(after.Panes.Left.Content).Listing);
        Assert.AreSame(passive, after.Panes.Right);
        Assert.HasCount(4, context.Panes.Left.Requests);
        Assert.HasCount(1, context.Panes.Right.Requests);
        _ = Assert.IsInstanceOfType<SelectionClosed>(after.Scopes.Selection);
    }

    /// <summary>A pane-owner replacement while action drain is pending invalidates the retained visit before dispatch.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task CompleteSelectionWhenPaneWasReplacedNeverNavigatesOldVisitAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.RecentLocations));
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Session.Selection.PublishSelection(open, open.Query, open.Source.Candidates, SelectionResultStatus.Complete));
        PendingSelectionAction pending = Assert.IsInstanceOfType<PendingSelectionAction>(context.Session.Selection.BeginSelection(open, results, open.Source.Candidates[0]));
        DirectoryListing replacement = CommanderSessionTestValues.EmptyListing(@"C:\replacement");
        context.Panes.Left.Enqueue(DirectoryReadOutcome.Succeeded(replacement, null));
        _ = await context.Panes.Panes.NavigateAsync(PaneSide.Left, replacement.Location, CancellationToken.None);
        PaneSnapshot retained = context.Session.Current.Panes.Left;

        _ = await context.Session.CompleteSelectionAsync(pending, new RecordingCommanderObserver(), CancellationToken.None);

        Assert.AreSame(retained, context.Session.Current.Panes.Left);
        Assert.HasCount(2, context.Panes.Left.Requests);
        Assert.HasCount(1, context.Panes.Right.Requests);
        _ = Assert.IsInstanceOfType<SelectionClosed>(context.Session.Current.Scopes.Selection);
    }
}
