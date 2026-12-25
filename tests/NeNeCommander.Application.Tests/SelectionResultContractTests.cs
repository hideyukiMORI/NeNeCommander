using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves closed result outcomes and exact query/candidate identity after model migration.</summary>
[TestClass]
public sealed class SelectionResultContractTests
{
    /// <summary>Every closed outcome supports an empty owned snapshot, including successful no matches.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    public async Task PublishSelectionWhenOutcomeIsClosedRetainsExactOutcomeAsync(int index)
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResultStatus status = Statuses()[index];

        SelectionResults result = Assert.IsInstanceOfType<SelectionResults>(context.Session.Selection.PublishSelection(open, open.Query, [], status));

        Assert.AreSame(status, result.Status);
        Assert.AreSame(open.Query, result.Query);
        Assert.IsEmpty(result.Candidates);
        Assert.IsFalse(context.Session.Selection.CanBeginSelection(open, result, open.Source.Candidates[0]));
    }

    /// <summary>A limit refuses every partial result without replacing the current published snapshot.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    public async Task PublishSelectionWhenLimitHasCandidatesRejectsBeforePublicationAsync(int index)
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResults original = Publish(context.Session, open, open.Source.Candidates);

        _ = Assert.ThrowsExactly<ArgumentException>(() => context.Session.Selection.PublishSelection(open, open.Query, open.Source.Candidates, Statuses()[index]));

        Assert.AreSame(original, context.Session.Selection.CurrentSelectionResults);
        Assert.AreSame(open, context.Session.Current.Scopes.Selection);
    }

    /// <summary>Closed record copies retain equality and hashes without introducing new outcomes.</summary>
    [TestMethod]
    public void ResultStatusWhenCopiedRetainsEqualityAndDistinctOutcome()
    {
        IReadOnlyList<SelectionResultStatus> statuses = Statuses();
        foreach (SelectionResultStatus status in statuses)
        {
            SelectionResultStatus copy = status with { };
            Assert.AreEqual(status, copy);
            Assert.AreEqual(status.GetHashCode(), copy.GetHashCode());
            Assert.AreNotSame(status, copy);
        }
        for (int index = 1; index < statuses.Count; index++)
        {
            Assert.AreNotEqual(SelectionResultStatus.Complete, statuses[index]);
        }
    }

    /// <summary>Equal candidate record copies never gain membership in the original captured source.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task PublishSelectionWhenCandidateIsCopiedRejectsForeignReferenceAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        PaneSelectionCandidate original = Assert.IsInstanceOfType<PaneSelectionCandidate>(open.Source.Candidates[0]);
        PaneSelectionCandidate copy = original with { };

        SelectionResults? result = context.Session.Selection.PublishSelection(open, open.Query, [copy], SelectionResultStatus.Complete);

        Assert.AreEqual(original, copy);
        Assert.AreSame(original.Entry, copy.Entry);
        Assert.IsNull(result);
        Assert.IsNull(context.Session.Selection.CurrentSelectionResults);
    }

    /// <summary>Caller list mutation cannot change the exact references retained in a published result.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task PublishSelectionWhenCallerChangesListPreservesCapturedReferencesAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionCandidate first = open.Source.Candidates[0];
        SelectionCandidate second = open.Source.Candidates[1];
        List<SelectionCandidate> rows = [first];

        SelectionResults result = Publish(context.Session, open, rows);
        rows[0] = second;

        Assert.AreSame(first, result.Candidates[0]);
        Assert.IsFalse(context.Session.Selection.CanBeginSelection(open, result, second));
        Assert.IsTrue(context.Session.Selection.CanBeginSelection(open, result, first));
    }

    /// <summary>Returning to equal query text cannot revive an earlier query identity or result.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task ChangeSelectionQueryWhenTextReturnsToOriginalRefusesStaleResultAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen first = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResults original = Publish(context.Session, first, first.Source.Candidates);
        SelectionPickerOpen middle = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.ChangeSelectionQuery(first, "middle"));
        SelectionPickerOpen current = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.ChangeSelectionQuery(middle, first.Query.Text));

        SelectionResults? stale = context.Session.Selection.PublishSelection(current, first.Query, first.Source.Candidates, SelectionResultStatus.Complete);

        Assert.AreSame(first.Source, current.Source);
        Assert.AreNotSame(first.Query, current.Query);
        Assert.IsNull(stale);
        Assert.IsNull(context.Session.Selection.BeginSelection(current, original, first.Source.Candidates[0]));
        Assert.AreSame(current, context.Session.Current.Scopes.Selection);
    }

    /// <summary>Already owned rows can be shared while each publication issues fresh action authority.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task PublishSelectionWhenRankingIsOwnedReusesOnlyTheRowsAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionCandidate last = open.Source.Candidates[2];
        SelectionResults first = Publish(context.Session, open, [last, open.Source.Candidates[0]]);

        SelectionResults next = Publish(context.Session, open, first.Candidates);

        Assert.AreSame(first.Candidates, next.Candidates);
        Assert.AreNotSame(first, next);
        Assert.IsFalse(context.Session.Selection.CanBeginSelection(open, first, last));
        Assert.IsTrue(context.Session.Selection.CanBeginSelection(open, next, last));
    }

    /// <summary>Exact membership must precede ordinal lookup, including a failed publication after a valid one.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task PublishSelectionWhenOwnedRowsAreInvalidPreservesCurrentAuthorityAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        PaneSelectionCandidate first = Assert.IsInstanceOfType<PaneSelectionCandidate>(open.Source.Candidates[0]);
        SelectionCandidate last = open.Source.Candidates[2];
        SelectionResults accepted = Publish(context.Session, open, [last, first]);
        SelectionCandidate[][] invalid = [[last, null!], [first with { }], [last, first, last], [last, last],
            [PaneSelectionCandidate.Create(-1, first.Entry)], [PaneSelectionCandidate.Create(open.Source.Candidates.Count, first.Entry)]];
        foreach (SelectionCandidate[] rows in invalid)
        {
            SelectionCandidates captured = SelectionCandidates.Capture(rows);
            Assert.IsNull(context.Session.Selection.PublishSelection(open, open.Query, captured, SelectionResultStatus.Complete));
            Assert.AreSame(accepted, context.Session.Selection.CurrentSelectionResults);
        }
        Assert.IsTrue(context.Session.Selection.CanBeginSelection(open, accepted, last));
        SelectionResults repeated = Publish(context.Session, open, [last, first]);
        Assert.AreSame(repeated, context.Session.Selection.CurrentSelectionResults);
    }

    /// <summary>Reverse rank crosses every ordinal boundary and the final repetition must reject the entire batch.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task PublishSelectionWhenFullListingIsReversedChecksEveryPositionAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        (string, DirectoryEntryKind)[] entries = new (string, DirectoryEntryKind)[DirectoryListing.EntryBoundaryLimit];
        for (int index = 0; index < entries.Length; index++)
        {
            entries[index] = ($"item{index:D5}.txt", DirectoryEntryKind.File);
        }
        await context.Panes.ListBothAsync(DualPaneSessionTestContext.Listing("C:\\left", entries), CommanderContextTestContext.Listing("C:\\right"));
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionCandidate[] rows = new SelectionCandidate[entries.Length];
        for (int index = 0; index < rows.Length; index++)
        {
            rows[index] = open.Source.Candidates[rows.Length - index - 1];
        }

        SelectionResults accepted = Publish(context.Session, open, rows);

        Assert.HasCount(rows.Length, accepted.Candidates);
        for (int index = 0; index < rows.Length; index++)
        {
            Assert.AreSame(rows[index], accepted.Candidates[index]);
        }
        rows[^1] = rows[0];
        Assert.IsNull(context.Session.Selection.PublishSelection(open, open.Query, rows, SelectionResultStatus.Complete));
        Assert.AreSame(accepted, context.Session.Selection.CurrentSelectionResults);
        Assert.AreSame(open.Source.Candidates[0], accepted.Candidates[^1]);
    }

    private static SelectionResults Publish(CommanderSession session, SelectionPickerOpen open, IReadOnlyList<SelectionCandidate> rows)
    {
        return Assert.IsInstanceOfType<SelectionResults>(session.Selection.PublishSelection(open, open.Query, rows, SelectionResultStatus.Complete));
    }

    private static IReadOnlyList<SelectionResultStatus> Statuses()
    {
        return [SelectionResultStatus.Complete, SelectionResultStatus.WorkLimitReached,
            SelectionResultStatus.SourceCountLimit, SelectionResultStatus.LabelLengthLimit,
            SelectionResultStatus.TotalTextLimit, SelectionResultStatus.QueryLengthLimit];
    }
}
