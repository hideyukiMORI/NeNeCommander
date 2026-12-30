using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Search;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves bounded result access and exact preparation ownership at the ranking contracts.</summary>
[TestClass]
public sealed class SelectionRankingContractTests
{
    /// <summary>An invalid slice is rejected before it changes calculation state or logical work.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public async Task AdvanceWhenSliceBudgetIsInvalidRejectsWithoutAdvancingAsync(int budget)
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha");
        SelectionRankingPipeline pipeline = new(SelectionRankingTestValues.Request(source, "alpha"), SelectionWorkPolicy.Default);

        ArgumentOutOfRangeException failure = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => pipeline.Advance(budget));

        Assert.AreEqual("budget", failure.ParamName);
        Assert.AreEqual(SelectionCalculationState.Pending, pipeline.Status);
        Assert.AreEqual(0L, pipeline.Ticks);
        Assert.AreEqual(0, pipeline.CompletedCandidates);
        Assert.AreEqual(1, pipeline.Advance(1));
    }

    /// <summary>Only matched rows are addressable, even when the backing allocation has spare entries.</summary>
    [TestMethod]
    [DataRow(-1)]
    [DataRow(1)]
    [DataRow(2)]
    public async Task AtWhenIndexIsOutsideMatchedRowsRejectsAndPreservesAcceptedRowAsync(int index)
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha", "beta");
        SelectionRankingPipeline pipeline = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, "alpha"), SelectionWorkPolicy.Default);
        SelectionRankedResults results = pipeline.CompletedRanking;
        Assert.AreEqual(1, results.Count);

        ArgumentOutOfRangeException failure = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => results.At(index));

        Assert.AreEqual("index", failure.ParamName);
        Assert.AreSame(source.Items[0], results.At(0).Candidate);
    }

    /// <summary>A cursor exposes rank only after completion and revokes that access when reset.</summary>
    [TestMethod]
    public void RankWhenCursorIsPendingOrResetRejectsUnfinishedObservation()
    {
        SelectionPreparedText text = new("a", [0, 1], 1);
        SelectionMatchCursor cursor = new(new SelectionPreparedQuery(text));
        cursor.Reset(text);
        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => { _ = cursor.Rank; }).Message, "unfinished");
        while (!cursor.Done)
        {
            cursor.Tick();
        }
        Assert.IsNotNull(cursor.Rank);
        Assert.AreEqual(SelectionRankTier.Exact, cursor.Rank.Tier);
        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(cursor.Tick).Message, "unfinished");

        cursor.Reset(text);

        Assert.IsFalse(cursor.Done);
        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => { _ = cursor.Rank; }).Message, "unfinished");
    }

    /// <summary>The immutable preparation wrapper cannot be obtained before its producer finishes.</summary>
    [TestMethod]
    public async Task CreateWhenSourcePreparationIsIncompleteRefusesUntilAllLabelsFinishAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("a");
        SelectionSourcePreparation preparation = SelectionSourcePreparation.Create(source, SelectionWorkPolicy.Default);

        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => SelectionPreparedSource.Create(preparation)).Message, "complete source");
        SelectionMatchCursor cursor = new(new SelectionPreparedQuery(new SelectionPreparedText("a", [0, 1], 1)));
        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => preparation.ResetCursor(cursor, 0)).Message, "incomplete");
        preparation.StartLabel();
        Assert.IsTrue(preparation.NextUnit());
        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => SelectionPreparedSource.Create(preparation)).Message, "complete source");
        Assert.IsFalse(preparation.NextUnit());
        SelectionPreparedSource accepted = preparation.Finish();

        Assert.AreSame(source, accepted.Source);
        Assert.AreSame(accepted, preparation.Finish());
    }

    /// <summary>A current ticket refuses foreign preparation without poisoning its subsequent valid retention.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task RetainWhenPreparationBelongsToForeignSourceRejectsWithoutChangingSlotAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha");
        SelectionRankingSource foreign = await SelectionRankingTestValues.SourceAsync("alpha");
        SelectionPreparedSource own = Prepared(source);
        SelectionPreparedSource other = Prepared(foreign);
        SelectionPreparationSlot slot = new();
        SelectionPreparationTicket ticket = slot.Begin(source, SelectionWorkPolicy.Default);

        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => slot.Retain(ticket, other)).Message, "Foreign");

        Assert.IsNull(slot.Read(ticket));
        slot.Retain(ticket, own);
        Assert.AreSame(own, slot.Read(ticket));
    }

    /// <summary>One admitted source retains its exact immutable preparation and accepts idempotent retention only.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task RetainWhenSameTicketHasDifferentPreparationRejectsReplacementAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha");
        SelectionPreparedSource first = Prepared(source);
        SelectionPreparedSource second = Prepared(source);
        Assert.AreNotSame(first, second);
        SelectionPreparationSlot slot = new();
        SelectionPreparationTicket ticket = slot.Begin(source, SelectionWorkPolicy.Default);
        slot.Retain(ticket, first);

        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => slot.Retain(ticket, second)).Message, "replaced");

        Assert.AreSame(first, slot.Read(ticket));
        slot.Retain(ticket, first);
        Assert.AreSame(first, slot.Read(ticket));
    }

    private static SelectionPreparedSource Prepared(SelectionRankingSource source)
    {
        SelectionPreparedSource? prepared = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, "alpha"), SelectionWorkPolicy.Default).Preparation;
        Assert.IsNotNull(prepared);
        return prepared;
    }
}
