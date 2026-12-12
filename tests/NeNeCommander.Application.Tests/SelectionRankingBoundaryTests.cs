using System;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Search;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves admitted policy edges, literal malformed text and source preparation authority.</summary>
[TestClass]
public sealed class SelectionRankingBoundaryTests
{
    /// <summary>Count, label, total text and query limits accept equality in cold and retained preparation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task AdvanceWhenAllInputBoundsAreExactRetainsCompleteColdAndWarmResultsAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("ab", "ba");
        SelectionWorkPolicy policy = SelectionWorkPolicy.Create(SelectionSourceLimits.Create(2, 2, 4), 2, 50000000);
        SelectionRankingRequest request = SelectionRankingTestValues.Request(source, "ab");

        SelectionRankingPipeline cold = SelectionRankingTestValues.Complete(request, policy);

        Assert.AreEqual(SelectionCalculationState.Complete, cold.Status);
        Assert.AreEqual(4L, cold.CandidateUnits);
        Assert.AreEqual(2, cold.CompletedCandidates);
        Assert.AreEqual(1, cold.CompletedRanking.Count);
        Assert.AreSame(source.Items[0], cold.CompletedRanking.At(0).Candidate);
        Assert.IsNotNull(cold.Preparation);
        SelectionRankingTestValues.Equal(cold, SelectionRankingTestValues.Complete(request, policy, cold.Preparation));
    }

    /// <summary>Zero total text remains valid for an empty label and empty query.</summary>
    [TestMethod]
    public async Task AdvanceWhenSourceHasNoTextAcceptsZeroTotalLimitAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("");
        SelectionWorkPolicy policy = SelectionWorkPolicy.Create(SelectionSourceLimits.Create(1, 1, 0), 1, 100);

        SelectionRankingPipeline result = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, ""), policy);

        Assert.AreEqual(SelectionCalculationState.Complete, result.Status);
        Assert.AreEqual(0L, result.CandidateUnits);
        Assert.AreEqual(1, result.CompletedRanking.Count);
        Assert.AreSame(source.Items[0], result.CompletedRanking.At(0).Candidate);
    }

    /// <summary>Malformed UTF-16 stays literal and cannot consume its following unit or become a replacement character.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    public async Task AdvanceWhenTextContainsUnpairedSurrogatePreservesLiteralScalarBoundariesAsync(int index)
    {
        // Attribute strings use UTF-8 metadata; construct unpaired UTF-16 inside the test body.
        string[] labels = ["\uD800ab", "a\uDC00b", "\uD800ab", "\uD800ab", "😀ab", "ab\uD800"];
        string[] queries = ["\uD800b", "\uDC00b", "\uFFFDb", "\uDC00b", "\uD83D", "b\uD800"];
        string[] ranks = ["3:1:0:3", "2:0:1:3", "none", "none", "none", "2:0:1:3"];
        Assert.AreEqual('\uD800', labels[0][0]);
        Assert.AreEqual('\uDC00', labels[1][1]);
        string label = labels[index];
        string query = queries[index];
        string expected = ranks[index];
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync(label);
        SelectionRankingPipeline result = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, query), SelectionWorkPolicy.Default);

        Assert.AreEqual(SelectionCalculationState.Complete, result.Status);
        Assert.AreEqual(expected == "none" ? 0 : 1, result.CompletedRanking.Count);
        if (expected != "none")
        {
            SelectionRank rank = result.CompletedRanking.At(0).Rank;
            Assert.AreEqual(expected, string.Create(CultureInfo.InvariantCulture, $"{rank.Tier.SortOrder}:{rank.Gaps}:{rank.Start}:{rank.Length}"));
        }
    }

    /// <summary>Reading a retired ticket cannot expose preparation admitted under its replacement.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task ReadWhenTicketHasBeenReplacedCannotBorrowCurrentPreparationAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha");
        SelectionPreparedSource? prepared = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, "alpha"), SelectionWorkPolicy.Default).Preparation;
        Assert.IsNotNull(prepared);
        SelectionPreparationSlot slot = new();
        SelectionPreparationTicket old = slot.Begin(source, SelectionWorkPolicy.Default);
        slot.Retire();
        SelectionPreparationTicket current = slot.Begin(source, SelectionWorkPolicy.Default);
        slot.Retain(current, prepared);

        Assert.IsNull(slot.Read(old));
        Assert.AreSame(prepared, slot.Read(current));
    }

    /// <summary>Policy factories reject each invalid independent input before calculation.</summary>
    [TestMethod]
    [DataRow(0, 1, 0L)]
    [DataRow(10001, 1, 0L)]
    [DataRow(1, 0, 0L)]
    [DataRow(1, 32768, 0L)]
    [DataRow(1, 1, -1L)]
    public void CreateWhenSourceLimitIsOutsideSupportedRangeRejectsPolicy(int count, int label, long total)
    {
        _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => SelectionSourceLimits.Create(count, label, total));
    }

    /// <summary>Query and work budgets are positive with the fixed query upper bound.</summary>
    [TestMethod]
    [DataRow(0, 1L)]
    [DataRow(129, 1L)]
    [DataRow(1, 0L)]
    public void CreateWhenQueryOrWorkBudgetIsInvalidRejectsPolicy(int query, long ticks)
    {
        _ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => SelectionWorkPolicy.Create(SelectionWorkPolicy.Default.Source, query, ticks));
    }
    /// <summary>The smallest nontrivial result set still receives rank ordering.</summary>
    [TestMethod]
    public async Task AdvanceWhenExactlyTwoRowsMatchSortsBothAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("ab", "ba");

        SelectionRankingPipeline result = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, "b"), SelectionWorkPolicy.Default);

        Assert.AreEqual(2, result.CompletedRanking.Count);
        Assert.AreSame(source.Items[1], result.CompletedRanking.At(0).Candidate);
        Assert.AreSame(source.Items[0], result.CompletedRanking.At(1).Candidate);
    }

    /// <summary>Charging retained preparation cannot hide work beyond the current slice.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task AdvanceWhenPreparationIsRetainedChargesAtMostOneTickPerSingleTickSliceAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha", "beta");
        SelectionRankingRequest request = SelectionRankingTestValues.Request(source, "a");
        SelectionRankingPipeline cold = SelectionRankingTestValues.Complete(request, SelectionWorkPolicy.Default);
        Assert.IsNotNull(cold.Preparation);
        SelectionRankingPipeline warm = new(request, SelectionWorkPolicy.Default, cold.Preparation);

        while (warm.Status == SelectionCalculationState.Pending)
        {
            long before = warm.Ticks;
            int used = warm.Advance(1);
            Assert.AreEqual(1, used);
            Assert.AreEqual(1L, warm.Ticks - before);
        }

        SelectionRankingTestValues.Equal(cold, warm);
    }

    /// <summary>The preparation producer refuses cumulative text overflow even when every label fits.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task StartLabelWhenLaterLabelExceedsRemainingTotalRefusesPreparationAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("ab", "ba");
        SelectionWorkPolicy policy = SelectionWorkPolicy.Create(SelectionSourceLimits.Create(2, 2, 3), 2, 100);
        SelectionSourcePreparation preparation = SelectionSourcePreparation.Create(source, policy);
        preparation.StartLabel();
        while (preparation.NextUnit())
        {
            // Drain the first label before testing the remaining source-text budget.
        }

        _ = Assert.ThrowsExactly<InvalidOperationException>(preparation.StartLabel);
        Assert.IsFalse(preparation.Complete);
        _ = Assert.ThrowsExactly<InvalidOperationException>(preparation.Finish);
    }
    /// <summary>Contiguous success and impossible subsequences finish within a bound that excludes quadratic fallback.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow("abcdefgh", 1)]
    [DataRow("yyyyyyyy", 0)]
    public async Task AdvanceWhenLinearMatchDecisionSufficesCompletesWithinLinearWorkBoundAsync(string query, int count)
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("abcdefgh" + new string('x', 128));
        SelectionWorkPolicy policy = SelectionWorkPolicy.Create(SelectionSourceLimits.Create(1, 136, 136), 8, 800);

        SelectionRankingPipeline result = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, query), policy);

        Assert.AreEqual(SelectionCalculationState.Complete, result.Status);
        Assert.AreEqual(count, result.CompletedRanking.Count);
        Assert.IsTrue(result.Ticks <= 800);
        if (count > 0)
        {
            Assert.AreSame(source.Items[0], result.CompletedRanking.At(0).Candidate);
        }
    }
}
