using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Tests;

/// <summary>Exercises caller-owned row streams before the session grants publication authority.</summary>
[TestClass]
public sealed class SelectionPublicationBoundaryTests
{
    /// <summary>An impossible publication must stop at its first excess row and retain the last accepted result.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task PublishSelectionWhenEnumerationExceedsSourceStopsAtFirstExtraAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        CommanderSelectionCommands commands = context.Session.Selection;
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(commands.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionCandidates source = open.Source.Candidates;
        SelectionResults accepted = Assert.IsInstanceOfType<SelectionResults>(commands.PublishSelection(open, open.Query, source, SelectionResultStatus.Complete));
        ProbeRows rows = new(source.Concat(source));

        Assert.IsNull(commands.PublishSelection(open, open.Query, rows, SelectionResultStatus.Complete));

        Assert.AreEqual(source.Count + 1, rows.Observed);
        Assert.IsTrue(rows.Disposed);
        Assert.AreSame(accepted, commands.CurrentSelectionResults);
        Assert.IsTrue(commands.CanBeginSelection(open, accepted, source[0]));
    }

    /// <summary>A refused query rejects any candidate without pulling the rest of the stream.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task PublishSelectionWhenRefusalContainsRowsStopsAfterOneAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        CommanderSelectionCommands commands = context.Session.Selection;
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(commands.OpenSelection(SelectionSourceKind.VisibleItems));
        ProbeRows rows = new(open.Source.Candidates);

        ArgumentException error = Assert.ThrowsExactly<ArgumentException>(() =>
            commands.PublishSelection(open, open.Query, rows, SelectionResultStatus.WorkLimitReached));

        Assert.AreEqual("candidates", error.ParamName);
        Assert.StartsWith("A refused whole query cannot contain candidates.", error.Message);
        Assert.AreEqual(1, rows.Observed);
        Assert.IsTrue(rows.Disposed);
        Assert.IsNull(commands.CurrentSelectionResults);
    }

    /// <summary>Only actual references count, even when the advertised length is smaller than a valid batch.</summary>
    [TestMethod]
    public async Task PublishSelectionWhenCountIsMisleadingRetainsExactRowsAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        CommanderSelectionCommands commands = context.Session.Selection;
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(commands.OpenSelection(SelectionSourceKind.VisibleItems));
        ProbeRows rows = new(open.Source.Candidates.Reverse());

        SelectionResults published = Assert.IsInstanceOfType<SelectionResults>(commands.PublishSelection(open, open.Query, rows, SelectionResultStatus.Complete));

        Assert.AreEqual(open.Source.Candidates.Count, rows.Observed);
        Assert.IsTrue(rows.Disposed);
        Assert.HasCount(open.Source.Candidates.Count, published.Candidates);
        Assert.AreSame(open.Source.Candidates[^1], published.Candidates[0]);
    }

    /// <summary>Reentrant query changes during disposal invalidate the caller before authority is checked.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task PublishSelectionWhenDisposalReplacesQueryRefusesStaleBatchAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        CommanderSelectionCommands commands = context.Session.Selection;
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(commands.OpenSelection(SelectionSourceKind.VisibleItems));
        ProbeRows rows = new(open.Source.Candidates) { OnDispose = () => commands.ChangeSelectionQuery(open, "next") };

        Assert.IsNull(commands.PublishSelection(open, open.Query, rows, SelectionResultStatus.Complete));

        Assert.IsTrue(rows.Disposed);
        Assert.IsNull(commands.CurrentSelectionResults);
        Assert.AreNotSame(open, context.Session.Current.Scopes.Selection);
    }

    /// <summary>Fixed-size and already owned batches obey the same source bound, including internal rankings.</summary>
    [TestMethod]
    public async Task PublishSelectionWhenFixedBatchExceedsSourceRejectsAllRowsAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        CommanderSelectionCommands commands = context.Session.Selection;
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(commands.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionCandidate[] rows = [.. open.Source.Candidates, open.Source.Candidates[0]];

        Assert.IsNull(commands.PublishSelection(open, open.Query, rows, SelectionResultStatus.Complete));
        Assert.IsNull(commands.PublishSelection(open, open.Query, SelectionCandidates.Capture(rows), SelectionResultStatus.Complete));
        ArgumentException error = Assert.ThrowsExactly<ArgumentException>(() =>
            SelectionResults.Create(open.Query, rows, SelectionResultStatus.Complete));
        Assert.AreEqual("candidates", error.ParamName);
        Assert.StartsWith("A ranking cannot contain more rows than its source.", error.Message);
        Assert.IsNull(commands.CurrentSelectionResults);
    }

    private sealed class ProbeRows : IReadOnlyList<SelectionCandidate>
    {
        private readonly IEnumerable<SelectionCandidate> _rows;

        internal ProbeRows(IEnumerable<SelectionCandidate> rows)
        {
            _rows = rows;
        }

        internal int Observed { get; private set; }
        internal bool Disposed { get; private set; }
        internal Action? OnDispose { get; init; }
        public int Count => 1;
        public SelectionCandidate this[int index] => throw new NotSupportedException();

        public IEnumerator<SelectionCandidate> GetEnumerator()
        {
            try
            {
                foreach (SelectionCandidate row in _rows)
                {
                    Observed++;
                    yield return row;
                }
            }
            finally
            {
                Disposed = true;
                OnDispose?.Invoke();
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
