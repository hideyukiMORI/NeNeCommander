using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Search;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Tests;

/// <summary>Exercises work accounting, stable ordering and capture boundaries of the ranking owner.</summary>
[TestClass]
public sealed class SelectionRankingWorkTests
{
    /// <summary>Reusing preparation cannot spend more than the granted slice, even across phase changes.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    [DataRow(1)]
    [DataRow(13)]
    [DataRow(2048)]
    public async Task AdvanceWhenPreparationSpansSlicesChargesOnlyGrantedWorkAsync(int budget)
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync(new string('a', 4096), "ba");
        SelectionRankingRequest request = SelectionRankingTestValues.Request(source, "ba");
        SelectionRankingPipeline cold = SelectionRankingTestValues.Complete(request, SelectionWorkPolicy.Default);
        Assert.IsNotNull(cold.Preparation);
        SelectionRankingPipeline warm = new(request, SelectionWorkPolicy.Default, cold.Preparation);

        while (warm.Status == SelectionCalculationState.Pending)
        {
            long before = warm.Ticks;
            int used = warm.Advance(budget);
            Assert.IsTrue(used > 0 && used <= budget);
            Assert.AreEqual(used, warm.Ticks - before);
            Assert.IsTrue(warm.Ticks <= cold.Ticks);
        }

        SelectionRankingTestValues.Equal(cold, warm);
        Assert.AreSame(source.Items[1], warm.CompletedRanking.At(0).Candidate);
    }

    /// <summary>Exhaustion during reuse cannot publish a partial result or consume the remaining slice.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task AdvanceWhenTotalBudgetEndsDuringReuseStopsAtCapAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync(new string('a', 128));
        SelectionRankingRequest request = SelectionRankingTestValues.Request(source, "a");
        SelectionPreparedSource? seed = SelectionRankingTestValues.Complete(request, SelectionWorkPolicy.Default).Preparation;
        Assert.IsNotNull(seed);
        SelectionWorkPolicy policy = SelectionWorkPolicy.Create(SelectionWorkPolicy.Default.Source, 128, 32);
        SelectionRankingPipeline warm = new(request, policy, seed);

        int used = warm.Advance(2048);

        Assert.AreEqual(32, used);
        Assert.AreEqual(32L, warm.Ticks);
        Assert.AreEqual(SelectionCalculationState.WorkLimitReached, warm.Status);
        Assert.AreEqual(0, warm.CompletedCandidates);
        Assert.IsNull(warm.Preparation);
        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => { _ = warm.CompletedRanking; }).Message, "unfinished");
        Assert.AreEqual(0, warm.Advance(1));
    }

    /// <summary>Two matches require sorting even when an unmatched row lies between them.</summary>
    [TestMethod]
    public async Task AdvanceWhenOnlyTwoRowsMatchOrdersExactBeforePrefixAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("ab", "x", "a");

        SelectionRankingPipeline result = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, "a"), SelectionWorkPolicy.Default);

        Assert.AreEqual(2, result.CompletedRanking.Count);
        Assert.AreSame(source.Items[2], result.CompletedRanking.At(0).Candidate);
        Assert.AreSame(source.Items[0], result.CompletedRanking.At(1).Candidate);
    }

    /// <summary>The comparison itself breaks ties by captured ordinal in either argument order.</summary>
    [TestMethod]
    public async Task CompareWhenRanksTieOrdersByCapturedOrdinalAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("a", "A");
        SelectionRank rank = SelectionRank.Create(SelectionRankTier.Exact, 0, 0, 1);
        SelectionRankedCandidate first = SelectionRankedCandidate.Create(source.Items[0], rank);
        SelectionRankedCandidate second = SelectionRankedCandidate.Create(source.Items[1], rank);

        Assert.IsTrue(SelectionRankedCandidate.Compare(first, second) < 0);
        Assert.IsTrue(SelectionRankedCandidate.Compare(second, first) > 0);
        Assert.AreEqual(0, SelectionRankedCandidate.Compare(first, first));
    }

    /// <summary>Capture rejects absent inputs and a missing projected label at the source boundary.</summary>
    [TestMethod]
    public async Task CreateWhenCaptureInputIsMissingRejectsBeforeRankingAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("a");
        Func<SelectionCandidate, string> label = static _ => "a";

        NullGuardAssertions.AssertStaticNullGuard(typeof(SelectionRankingSource), nameof(SelectionRankingSource.Create), [null, label]);
        NullGuardAssertions.AssertStaticNullGuard(typeof(SelectionRankingSource), nameof(SelectionRankingSource.Create), [source.Source, null]);
        Func<SelectionCandidate, string?> missing = static _ => null;
        ArgumentNullException failure = NullGuardAssertions.AssertInternalMethodNullGuard(typeof(SelectionRankingSource), nameof(SelectionRankingSource.Create), null, [source.Source, missing]);
        Assert.AreEqual("text", failure.ParamName);
    }

    /// <summary>Absent work policy and scheduling inputs cannot start a calculation.</summary>
    [TestMethod]
    public void CreateWhenRequiredWorkInputsAreAbsentRejectsConstruction()
    {
        NullGuardAssertions.AssertInternalConstructorNullGuard(typeof(SelectionRankingSession), [null]);
        Func<Task> schedule = static () => Task.CompletedTask;
        NullGuardAssertions.AssertInternalConstructorNullGuard(typeof(SelectionRankingSession), [schedule, null]);
        ArgumentNullException failure = NullGuardAssertions.AssertInternalMethodNullGuard(typeof(SelectionWorkPolicy), nameof(SelectionWorkPolicy.Create), null, [null, 1, 1L]);
        Assert.AreEqual("source", failure.ParamName);
    }

    /// <summary>Missing request inputs fail before a slice is scheduled.</summary>
    [TestMethod]
    public async Task RankAsyncWhenCaptureOrSelectionIsMissingRejectsBeforeSchedulingAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("a");
        SelectionPickerOpen selection = SelectionPickerOpen.Create(source.Source, "a");
        SelectionRankingSession session = new(static () => throw new AssertFailedException("Unexpected scheduling."));

        await AssertMissingInputAsync(session, null, selection, "source");
        await AssertMissingInputAsync(session, source, null, "selection");
    }

    /// <summary>After ranking, publish without redundant merge passes even at exact powers of two.</summary>
    [TestMethod]
    [DataRow("z", 0, 2)]
    [DataRow("ab", 1, 2)]
    [DataRow("a", 2, 7)]
    public async Task AdvanceWhenMatchingEndsPublishesWithinMinimalSortBudgetAsync(string query, int count, int budget)
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("ab", "a");
        SelectionRankingPipeline pipeline = new(SelectionRankingTestValues.Request(source, query), SelectionWorkPolicy.Default);
        while (pipeline.Phase != SelectionCalculationPhase.SortStart)
        {
            Assert.AreEqual(1, pipeline.Advance(1));
        }

        Assert.AreEqual(budget, pipeline.Advance(budget));
        Assert.AreEqual(SelectionCalculationState.Complete, pipeline.Status);
        Assert.AreEqual(count, pipeline.CompletedRanking.Count);
    }

    /// <summary>Later equal or wider windows must not displace the earliest shortest subsequence.</summary>
    [TestMethod]
    public async Task AdvanceWhenLaterWindowsWidenKeepsFirstShortestSpanAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("a-b-b-a-b-a---b");
        SelectionRankingPipeline result = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, "ab"), SelectionWorkPolicy.Default);

        SelectionRank rank = result.CompletedRanking.At(0).Rank;
        Assert.AreEqual(SelectionRankTier.Subsequence, rank.Tier);
        Assert.AreEqual(1, rank.Gaps);
        Assert.AreEqual(0, rank.Start);
    }

    private static async Task AssertMissingInputAsync(SelectionRankingSession session, SelectionRankingSource? source, SelectionPickerOpen? selection, string parameter)
    {
        object? pending = NullGuardAssertions.GetSinglePublicStaticOrInstanceMethod(typeof(SelectionRankingSession), nameof(SelectionRankingSession.RankAsync))
            .Invoke(session, [source, selection, CancellationToken.None]);
        Task<SelectionRankingOutcome> task = Assert.IsInstanceOfType<Task<SelectionRankingOutcome>>(pending);
        ArgumentNullException error = await Assert.ThrowsExactlyAsync<ArgumentNullException>(() => task);
        Assert.AreEqual(parameter, error.ParamName);
    }
}
