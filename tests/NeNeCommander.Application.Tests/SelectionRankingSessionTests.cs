using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Search;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves the public ranking owner's exact-query, refusal and cancellation outcomes.</summary>
[TestClass]
public sealed class SelectionRankingSessionTests
{
    /// <summary>Repeated queries share one preparation until explicit retirement revokes its ticket.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task RetireSourceWhenQueriesSharePreparationRevokesOriginalTicketAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha");
        SelectionPreparationSlot slot = new();
        SelectionPreparationTicket ticket = slot.Begin(source, SelectionWorkPolicy.Default);
        SelectionRankingSession session = new(static () => Task.CompletedTask, slot);
        _ = await session.RankAsync(source, SelectionPickerOpen.Create(source.Source, "a"), CancellationToken.None);
        SelectionPreparedSource? first = slot.Read(ticket);
        Assert.IsNotNull(first);
        _ = await session.RankAsync(source, SelectionPickerOpen.Create(source.Source, "al"), CancellationToken.None);
        Assert.AreSame(first, slot.Read(ticket));

        session.RetireSource();

        Assert.IsNull(slot.Read(ticket));
        Assert.AreNotSame(ticket, slot.Begin(source, SelectionWorkPolicy.Default));
    }

    /// <summary>The public result preserves exact candidate identities and their completed rank order.</summary>
    [TestMethod]
    public async Task RankAsyncWhenMatchesCompleteReturnsExactQueryAndOrderedCandidatesAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("a---lpha", "x-alpha", "ALPHA", "alpha", "alphabet", "absent");
        SelectionPickerOpen selection = SelectionPickerOpen.Create(source.Source, "alpha");
        SelectionRankingSession session = new();

        SelectionRankingCompleted completed = Assert.IsInstanceOfType<SelectionRankingCompleted>(await session.RankAsync(source, selection, CancellationToken.None));

        Assert.AreSame(selection.Query, completed.Results.Query);
        Assert.AreSame(SelectionResultStatus.Complete, completed.Results.Status);
        int[] expected = [2, 3, 4, 1, 0];
        Assert.AreEqual(expected.Length, completed.Results.Candidates.Count);
        for (int index = 0; index < expected.Length; index++)
        {
            Assert.AreSame(source.Source.Candidates[expected[index]], completed.Results.Candidates[index]);
        }
    }

    /// <summary>Reused preparation does not retain a prior query identity or its matching rows.</summary>
    [TestMethod]
    public async Task RankAsyncWhenQueryChangesReturnsOnlyCurrentQueryResultsAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha", "beta");
        SelectionRankingSession session = new();
        SelectionPickerOpen first = SelectionPickerOpen.Create(source.Source, "alpha");
        SelectionPickerOpen absent = SelectionPickerOpen.Create(source.Source, "missing");
        SelectionPickerOpen repeated = SelectionPickerOpen.Create(source.Source, "alpha");

        SelectionRankingCompleted original = Assert.IsInstanceOfType<SelectionRankingCompleted>(await session.RankAsync(source, first, CancellationToken.None));
        SelectionRankingCompleted empty = Assert.IsInstanceOfType<SelectionRankingCompleted>(await session.RankAsync(source, absent, CancellationToken.None));
        SelectionRankingCompleted current = Assert.IsInstanceOfType<SelectionRankingCompleted>(await session.RankAsync(source, repeated, CancellationToken.None));

        Assert.AreSame(first.Query, original.Results.Query);
        Assert.AreEqual(1, original.Results.Candidates.Count);
        Assert.AreSame(absent.Query, empty.Results.Query);
        Assert.AreSame(SelectionResultStatus.Complete, empty.Results.Status);
        Assert.AreEqual(0, empty.Results.Candidates.Count);
        Assert.AreSame(repeated.Query, current.Results.Query);
        Assert.AreNotSame(original.Results.Query, current.Results.Query);
        Assert.AreEqual(1, current.Results.Candidates.Count);
        Assert.AreSame(source.Source.Candidates[0], current.Results.Candidates[0]);
    }

    /// <summary>The default query limit produces a typed refusal tied to the exact query, without rows.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task RankAsyncWhenQueryExceedsLimitReturnsWholeQueryRefusalAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha");
        SelectionPickerOpen selection = SelectionPickerOpen.Create(source.Source, new string('a', 129));
        SelectionRankingSession session = new();

        SelectionRankingCompleted completed = Assert.IsInstanceOfType<SelectionRankingCompleted>(await session.RankAsync(source, selection, CancellationToken.None));

        Assert.AreSame(selection.Query, completed.Results.Query);
        Assert.AreSame(SelectionResultStatus.QueryLengthLimit, completed.Results.Status);
        Assert.AreEqual(0, completed.Results.Candidates.Count);
    }

    /// <summary>An oversized later label refuses the whole source, including an earlier matching row.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task RankAsyncWhenLaterLabelExceedsLimitReturnsNoPartialCandidatesAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha", new string('a', 32768));
        SelectionPickerOpen selection = SelectionPickerOpen.Create(source.Source, "alpha");
        SelectionRankingSession session = new();

        SelectionRankingCompleted completed = Assert.IsInstanceOfType<SelectionRankingCompleted>(await session.RankAsync(source, selection, CancellationToken.None));

        Assert.AreSame(selection.Query, completed.Results.Query);
        Assert.AreSame(SelectionResultStatus.LabelLengthLimit, completed.Results.Status);
        Assert.AreEqual(0, completed.Results.Candidates.Count);
    }

    /// <summary>A foreign source with equal labels cannot become authority for the captured query.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task RankAsyncWhenSourceIdentityDiffersRejectsBeforeReturningResultsAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha");
        SelectionRankingSource foreign = await SelectionRankingTestValues.SourceAsync("alpha");
        SelectionPickerOpen selection = SelectionPickerOpen.Create(source.Source, "alpha");
        SelectionRankingSession session = new();

        ArgumentException failure = await Assert.ThrowsExactlyAsync<ArgumentException>(() => session.RankAsync(foreign, selection, CancellationToken.None));
        SelectionRankingCompleted current = Assert.IsInstanceOfType<SelectionRankingCompleted>(await session.RankAsync(source, selection, CancellationToken.None));

        Assert.AreEqual("source", failure.ParamName);
        StringAssert.Contains(failure.Message, "exact captured source");
        Assert.AreSame(selection.Query, current.Results.Query);
        Assert.AreEqual(1, current.Results.Candidates.Count);
        Assert.AreSame(source.Source.Candidates[0], current.Results.Candidates[0]);
    }

    /// <summary>Cancellation between bounded slices publishes no result and does not poison later work.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task RankAsyncWhenCancelledBetweenSlicesReturnsCancelledAndAllowsRecoveryAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync(new string('a', 4096));
        SelectionPickerOpen selection = SelectionPickerOpen.Create(source.Source, "a");
        TaskCompletionSource entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource released = new(TaskCreationOptions.RunContinuationsAsynchronously);
        SelectionRankingSession session = new(() =>
        {
            _ = entered.TrySetResult();
            return released.Task;
        });
        using CancellationTokenSource cancellation = new();
        Task<SelectionRankingOutcome> pending = session.RankAsync(source, selection, cancellation.Token);
        await entered.Task;
        Assert.IsFalse(pending.IsCompleted);

        cancellation.Cancel();
        released.SetResult();
        SelectionRankingOutcome cancelled = await pending;
        SelectionRankingCompleted recovered = Assert.IsInstanceOfType<SelectionRankingCompleted>(await session.RankAsync(source, selection, CancellationToken.None));

        Assert.AreSame(SelectionRankingCancelled.Instance, cancelled);
        Assert.AreSame(selection.Query, recovered.Results.Query);
        Assert.AreSame(SelectionResultStatus.Complete, recovered.Results.Status);
        Assert.AreEqual(1, recovered.Results.Candidates.Count);
        Assert.AreSame(source.Source.Candidates[0], recovered.Results.Candidates[0]);
    }

    /// <summary>Cancellation after a short calculation but before return still refuses its completed rows.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task RankAsyncWhenCancelledAtFinalYieldReturnsOnlyCancelledAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync("alpha");
        SelectionPickerOpen selection = SelectionPickerOpen.Create(source.Source, "alpha");
        TaskCompletionSource entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource released = new(TaskCreationOptions.RunContinuationsAsynchronously);
        SelectionRankingSession session = new(() =>
        {
            _ = entered.TrySetResult();
            return released.Task;
        });
        using CancellationTokenSource cancellation = new();
        Task<SelectionRankingOutcome> pending = session.RankAsync(source, selection, cancellation.Token);
        await entered.Task;
        Assert.IsFalse(pending.IsCompleted);

        cancellation.Cancel();
        released.SetResult();

        Assert.AreSame(SelectionRankingCancelled.Instance, await pending);
    }
}
