using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Search;

namespace NeNeCommander.Application.Tests;

/// <summary>Migrates closed-source preparation, exact reuse and retirement cases without diagnostic instrumentation.</summary>
[TestClass]
public sealed class SelectionSourcePreparationTests
{
    /// <summary>Cold and warm requests retain identical ranks, identity, admission volume and logical work.</summary>
    [TestMethod]
    public async Task AdvanceWhenPreparedSourceIsReusedPreservesEveryResultAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha", "ALPHA", "x-alpha", "a---lpha", "文書検索", "😀x", "e\u0301", "\uD800x", "x\uDC00", "");
        SelectionRankingPipeline seed = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, ""), SelectionWorkPolicy.Default);
        Assert.IsNotNull(seed.Preparation);

        foreach (string query in new[] { "", "alpha", "ALP", "alh", "文検", "😀", "\uD800", "\uDC00", "e\u0301", "absent" })
        {
            SelectionRankingRequest request = SelectionRankingTestValues.Request(source, query);
            SelectionRankingPipeline warm = SelectionRankingTestValues.Complete(request, SelectionWorkPolicy.Default, seed.Preparation);
            SelectionRankingTestValues.Equal(SelectionRankingTestValues.Complete(request, SelectionWorkPolicy.Default), warm);
            Assert.AreSame(seed.Preparation, warm.Preparation);
        }
    }

    /// <summary>Reusing preparation preserves whole-query limits as well as complete publication.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task AdvanceWhenBudgetChangesPreservesWarmBoundaryAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha", "beta");
        SelectionRankingRequest request = SelectionRankingTestValues.Request(source, "alpha");
        SelectionRankingPipeline seed = SelectionRankingTestValues.Complete(request, SelectionWorkPolicy.Default);
        Assert.IsNotNull(seed.Preparation);
        long[] limits = [1, 5, 10, seed.Preparation.PreparationTicks, seed.Ticks - 1, seed.Ticks, seed.Ticks + 1];

        foreach (long limit in limits)
        {
            SelectionWorkPolicy policy = SelectionWorkPolicy.Create(SelectionWorkPolicy.Default.Source, 128, limit);
            SelectionRankingTestValues.Equal(SelectionRankingTestValues.Complete(request, policy), SelectionRankingTestValues.Complete(request, policy, seed.Preparation));
        }
        SelectionRankingRequest oversized = SelectionRankingTestValues.Request(source, new string('x', 129));
        SelectionRankingTestValues.Equal(SelectionRankingTestValues.Complete(oversized, SelectionWorkPolicy.Default), SelectionRankingTestValues.Complete(oversized, SelectionWorkPolicy.Default, seed.Preparation));
    }

    /// <summary>Changed source limits and equal labels in a different source cannot reuse preparation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task AdvanceWhenSourceContractChangesRejectsOldPreparationAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha", "beta");
        SelectionRankingRequest request = SelectionRankingTestValues.Request(source, "alpha");
        SelectionRankingPipeline seed = SelectionRankingTestValues.Complete(request, SelectionWorkPolicy.Default);
        Assert.IsNotNull(seed.Preparation);
        SelectionSourceLimits[] limits = [SelectionSourceLimits.Create(1, 32767, 4194304), SelectionSourceLimits.Create(10000, 4, 4194304), SelectionSourceLimits.Create(10000, 32767, 8)];
        foreach (SelectionSourceLimits limit in limits)
        {
            SelectionWorkPolicy policy = SelectionWorkPolicy.Create(limit, 128, 50000000);
            StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => new SelectionRankingPipeline(request, policy, seed.Preparation)).Message, "source policy");
            SelectionPreparationSlot slot = new();
            slot.Retain(slot.Begin(source, SelectionWorkPolicy.Default), seed.Preparation);
            Assert.IsNull(slot.Read(slot.Begin(source, policy)));
            Assert.IsNull(SelectionRankingTestValues.Complete(request, policy).Preparation);
        }
        SelectionRankingSource other = await SelectionRankingTestValues.SourceAsync("alpha", "beta");
        _ = Assert.ThrowsExactly<InvalidOperationException>(() => new SelectionRankingPipeline(SelectionRankingTestValues.Request(other, "alpha"), SelectionWorkPolicy.Default, seed.Preparation));
    }

    /// <summary>A retired ticket cannot recapture data even when the new source has the same identity.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task RetainWhenTicketIsRetiredRejectsLatePreparationAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha");
        SelectionPreparedSource? prepared = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, "alpha"), SelectionWorkPolicy.Default).Preparation;
        Assert.IsNotNull(prepared);
        SelectionPreparationSlot slot = new();
        SelectionPreparationTicket original = slot.Begin(source, SelectionWorkPolicy.Default);
        Assert.AreSame(original, slot.Begin(source, SelectionWorkPolicy.Create(SelectionWorkPolicy.Default.Source, 1, 2)));
        slot.Retire();
        SelectionPreparationTicket fresh = slot.Begin(source, SelectionWorkPolicy.Default);

        slot.Retain(original, prepared);
        Assert.IsNull(slot.Read(fresh));
        slot.Retain(fresh, prepared);
        Assert.AreSame(prepared, slot.Read(fresh));
        slot.Retire();
        slot.Retire();
        Assert.IsNull(slot.Read(fresh));
    }

    /// <summary>Only complete source preparation may be retained and its producer cannot reopen.</summary>
    [TestMethod]
    public async Task FinishWhenSourceIsIncompleteRejectsAndThenClosesProducerAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("a😀\uD800", "beta");
        SelectionSourcePreparation preparation = SelectionSourcePreparation.Create(source, SelectionWorkPolicy.Default);
        _ = Assert.ThrowsExactly<InvalidOperationException>(preparation.Finish);
        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => { _ = preparation.NextUnit(); }).Message, "mutable label");
        preparation.StartLabel();
        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(preparation.StartLabel).Message, "mutable label");
        _ = preparation.NextUnit();
        _ = Assert.ThrowsExactly<InvalidOperationException>(preparation.Finish);
        while (preparation.NextUnit()) { }
        _ = Assert.ThrowsExactly<InvalidOperationException>(preparation.Finish);
        preparation.StartLabel();
        while (preparation.NextUnit()) { }
        SelectionPreparedSource prepared = preparation.Finish();

        Assert.AreSame(prepared, preparation.Finish());
        Assert.AreEqual(12L, prepared.PreparationTicks);
        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(preparation.StartLabel).Message, "mutable label");
        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => { _ = preparation.NextUnit(); }).Message, "mutable label");
        SelectionRankingRequest request = SelectionRankingTestValues.Request(source, "beta");
        SelectionRankingTestValues.Equal(SelectionRankingTestValues.Complete(request, SelectionWorkPolicy.Default), SelectionRankingTestValues.Complete(request, SelectionWorkPolicy.Default, prepared));
        SelectionWorkPolicy shortLabel = SelectionWorkPolicy.Create(SelectionSourceLimits.Create(10000, 1, 4194304), 128, 50000000);
        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => SelectionSourcePreparation.Create(source, shortLabel).StartLabel()).Message, "Whole source");
        SelectionWorkPolicy shortCount = SelectionWorkPolicy.Create(SelectionSourceLimits.Create(1, 32767, 4194304), 128, 50000000);
        StringAssert.Contains(Assert.ThrowsExactly<InvalidOperationException>(() => SelectionSourcePreparation.Create(source, shortCount)).Message, "Source count");
    }

    /// <summary>An empty source has complete preparation and still charges its terminal transition.</summary>
    [TestMethod]
    public async Task AdvanceWhenSourceIsEmptyPreservesColdAndWarmCompletionAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync();
        SelectionRankingPipeline seed = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, ""), SelectionWorkPolicy.Default);
        Assert.IsNotNull(seed.Preparation);
        Assert.AreEqual(1L, seed.Preparation.PreparationTicks);
        foreach (string query in new[] { "", "alpha" })
        {
            SelectionRankingRequest request = SelectionRankingTestValues.Request(source, query);
            SelectionRankingPipeline cold = SelectionRankingTestValues.Complete(request, SelectionWorkPolicy.Default);
            Assert.AreEqual(SelectionCalculationState.Complete, cold.Status);
            Assert.AreEqual(0, cold.CompletedRanking.Count);
            SelectionRankingTestValues.Equal(cold, SelectionRankingTestValues.Complete(request, SelectionWorkPolicy.Default, seed.Preparation));
        }
    }
}
