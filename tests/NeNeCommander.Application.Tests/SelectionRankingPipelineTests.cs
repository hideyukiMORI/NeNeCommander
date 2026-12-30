using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Search;

namespace NeNeCommander.Application.Tests;

/// <summary>Migrates the established bounded ranking cases to the owning Application implementation.</summary>
[TestClass]
public sealed class SelectionRankingPipelineTests
{
    /// <summary>Exact, prefix, substring and minimum-gap ranks preserve scalar and ordinal rules.</summary>
    [TestMethod]
    [DataRow("report.txt", "report.txt", "0:0:0:10")]
    [DataRow("report.txt", "REP", "1:0:0:10")]
    [DataRow("x-report.txt", "report", "2:0:2:12")]
    [DataRow("a---b-ab", "ab", "2:0:6:8")]
    [DataRow("a---b", "ab", "3:3:0:5")]
    [DataRow("anything", "", "0:0:0:0")]
    [DataRow("文書検索.txt", "文検", "3:1:0:8")]
    [DataRow("文件预览.png", "预览", "2:0:2:8")]
    [DataRow("x😀y", "😀", "2:0:1:3")]
    [DataRow("xe\u0301y", "e\u0301", "2:0:1:4")]
    [DataRow("e\u0301", "e", "1:0:0:2")]
    [DataRow("x👨‍👩‍👧y", "👩", "2:0:3:7")]
    public async Task AdvanceWhenKnownMatchPreservesRankAsync(string label, string query, string expected)
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync(label);
        SelectionRankingPipeline pipeline = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, query), SelectionWorkPolicy.Default);

        Assert.AreEqual(SelectionCalculationState.Complete, pipeline.Status);
        Assert.AreEqual(1, pipeline.CompletedRanking.Count);
        SelectionRank rank = pipeline.CompletedRanking.At(0).Rank;
        Assert.AreEqual(expected, string.Create(CultureInfo.InvariantCulture, $"{rank.Tier.SortOrder}:{rank.Gaps}:{rank.Start}:{rank.Length}"));
        Assert.AreSame(source.Source.Candidates[0], pipeline.CompletedRanking.At(0).Candidate.Target);
    }

    /// <summary>Order, length and literal Unicode comparison cannot manufacture a match.</summary>
    [TestMethod]
    [DataRow("ab", "ba")]
    [DataRow("aaaa", "aaaaa")]
    [DataRow("", "a")]
    [DataRow("e\u0301", "é")]
    [DataRow("ß", "SS")]
    public async Task AdvanceWhenQueryDoesNotMatchReturnsCompleteEmptyResultAsync(string label, string query)
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync(label);
        SelectionRankingPipeline pipeline = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, query), SelectionWorkPolicy.Default);

        Assert.AreEqual(SelectionCalculationState.Complete, pipeline.Status);
        Assert.AreEqual(0, pipeline.CompletedRanking.Count);
    }

    /// <summary>Equal ranks retain original candidate identity and source order.</summary>
    [TestMethod]
    public async Task AdvanceWhenRanksTiePreservesSourceOrderAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("a---lpha", "x-alpha", "ALPHA", "alpha", "alphabet", "absent");
        SelectionRankingPipeline pipeline = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, "alpha"), SelectionWorkPolicy.Default);

        int[] expected = [2, 3, 4, 1, 0];
        Assert.AreEqual(expected.Length, pipeline.CompletedRanking.Count);
        for (int index = 0; index < expected.Length; index++)
        {
            Assert.AreSame(source.Source.Candidates[expected[index]], pipeline.CompletedRanking.At(index).Candidate.Target);
        }
    }

    /// <summary>Every whole-query limit is explicit and exposes no partial ranking.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    public async Task AdvanceWhenBoundIsExceededRefusesPartialResultAsync(int index)
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha", "beta");
        SelectionWorkPolicy[] policies = [
            SelectionWorkPolicy.Create(SelectionSourceLimits.Create(1, 32767, 4194304), 128, 50000000),
            SelectionWorkPolicy.Create(SelectionSourceLimits.Create(10000, 4, 4194304), 128, 50000000),
            SelectionWorkPolicy.Create(SelectionSourceLimits.Create(10000, 32767, 8), 128, 50000000),
            SelectionWorkPolicy.Create(SelectionSourceLimits.Create(10000, 32767, 4194304), 1, 50000000),
            SelectionWorkPolicy.Create(SelectionSourceLimits.Create(10000, 32767, 4194304), 128, 1)];
        SelectionCalculationState[] expected = [SelectionCalculationState.SourceCountLimit, SelectionCalculationState.LabelLengthLimit,
            SelectionCalculationState.TotalTextLimit, SelectionCalculationState.QueryLengthLimit, SelectionCalculationState.WorkLimitReached];

        SelectionRankingPipeline pipeline = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, "alpha"), policies[index]);

        Assert.AreEqual(expected[index], pipeline.Status);
        SelectionCalculationPhase[] stopped = [SelectionCalculationPhase.Start, SelectionCalculationPhase.Admission,
            SelectionCalculationPhase.Admission, SelectionCalculationPhase.Start, SelectionCalculationPhase.Admission];
        Assert.AreEqual(stopped[index], pipeline.Phase);
        Assert.AreEqual(index == 2 ? 5L : 0L, pipeline.CandidateUnits);
        Assert.IsNull(pipeline.Preparation);
        Assert.AreEqual(0, pipeline.Advance(1));
        _ = Assert.ThrowsExactly<InvalidOperationException>(() => { _ = pipeline.CompletedRanking; });
    }

    /// <summary>The exact final work tick publishes; one fewer tick retains no result.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task AdvanceWhenBudgetEndsAtPublicationKeepsExactBoundaryAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha", "beta");
        SelectionRankingRequest request = SelectionRankingTestValues.Request(source, "");
        SelectionRankingPipeline original = SelectionRankingTestValues.Complete(request, SelectionWorkPolicy.Default);
        SelectionWorkPolicy exact = SelectionWorkPolicy.Create(SelectionWorkPolicy.Default.Source, 128, original.Ticks);
        SelectionWorkPolicy shortBudget = SelectionWorkPolicy.Create(SelectionWorkPolicy.Default.Source, 128, original.Ticks - 1);

        SelectionRankingTestValues.Equal(original, SelectionRankingTestValues.Complete(request, exact));
        SelectionRankingPipeline limited = SelectionRankingTestValues.Complete(request, shortBudget);

        Assert.AreEqual(SelectionCalculationState.WorkLimitReached, limited.Status);
        Assert.AreEqual(original.Ticks - 1, limited.Ticks);
        _ = Assert.ThrowsExactly<InvalidOperationException>(() => { _ = limited.CompletedRanking; });
    }

    /// <summary>Cancellation takes authority before another tick and cannot expose unfinished results.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task AdvanceWhenCancellationArrivesStopsWithoutPublicationAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync(new string('q', 32767));
        SelectionRankingPipeline pipeline = new(SelectionRankingTestValues.Request(source, "q"), SelectionWorkPolicy.Default);
        _ = pipeline.Advance(17);
        long ticks = pipeline.Ticks;
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();

        Assert.AreEqual(0, pipeline.Advance(17, cancellation.Token));

        Assert.AreEqual(SelectionCalculationState.Cancelled, pipeline.Status);
        Assert.AreEqual(ticks, pipeline.Ticks);
        _ = Assert.ThrowsExactly<InvalidOperationException>(() => { _ = pipeline.CompletedRanking; });
    }

    /// <summary>The maximum supported label is admitted in full and the next unit is rejected.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow(32767)]
    [DataRow(32768)]
    public async Task AdvanceWhenLabelMeetsBoundaryKeepsWholeSourceAdmissionAsync(int length)
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync(new string('q', length));
        SelectionRankingPipeline pipeline = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, new string('q', 128)), SelectionWorkPolicy.Default);

        Assert.AreEqual(length == 32767 ? SelectionCalculationState.Complete : SelectionCalculationState.LabelLengthLimit, pipeline.Status);
        if (length == 32767) { Assert.AreSame(source.Source.Candidates[0], pipeline.CompletedRanking.At(0).Candidate.Target); }
        else { _ = Assert.ThrowsExactly<InvalidOperationException>(() => { _ = pipeline.CompletedRanking; }); }
    }
}
