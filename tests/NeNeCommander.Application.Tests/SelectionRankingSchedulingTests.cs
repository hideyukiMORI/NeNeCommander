using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Search;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves ranking does not depend on a caller UI queue being pumped.</summary>
[TestClass]
public sealed class SelectionRankingSchedulingTests
{
    /// <summary>A held owner context cannot delay the CPU calculation or acquire its continuations.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task RankAsyncWhenCallerContextIsHeldCompletesWithoutPostingBackAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync(new string('a', 4096));
        SelectionPickerOpen selection = SelectionPickerOpen.Create(source.Source, "a");
        SelectionRankingSession session = new();
        CapabilityOwnerContext owner = new();
        using CancellationTokenSource cancellation = new();

        Task<SelectionRankingOutcome> pending = owner.StartAsync(() => session.RankAsync(source, selection, cancellation.Token));
        Task first = await Task.WhenAny(pending, owner.Posted);
        if (!ReferenceEquals(first, pending))
        {
            cancellation.Cancel();
            await DrainWrongContextAsync(pending, owner);
        }
        SelectionRankingOutcome outcome = await pending;

        Assert.AreSame(pending, first);
        Assert.IsFalse(owner.Posted.IsCompleted);
        SelectionRankingCompleted completed = Assert.IsInstanceOfType<SelectionRankingCompleted>(outcome);
        Assert.AreSame(selection.Query, completed.Results.Query);
        Assert.AreSame(SelectionResultStatus.Complete, completed.Results.Status);
        Assert.AreEqual(1, completed.Results.Candidates.Count);
        Assert.AreSame(source.Source.Candidates[0], completed.Results.Candidates[0]);
    }

    /// <summary>A completed slice wait still moves subsequent CPU slices away from the caller context.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-025")]
    public async Task RankAsyncWhenSliceWaitIsCompleteStillLeavesCallerContextAsync()
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync(new string('a', 4096));
        SelectionPickerOpen selection = SelectionPickerOpen.Create(source.Source, "a");
        List<SynchronizationContext?> contexts = [];
        SelectionRankingSession session = new(() =>
        {
            contexts.Add(SynchronizationContext.Current);
            return Task.CompletedTask;
        });
        CapabilityOwnerContext owner = new();
        using CancellationTokenSource cancellation = new();

        Task<SelectionRankingOutcome> pending = owner.StartAsync(() => session.RankAsync(source, selection, cancellation.Token));
        Task first = await Task.WhenAny(pending, owner.Posted);
        if (!ReferenceEquals(first, pending))
        {
            cancellation.Cancel();
            await DrainWrongContextAsync(pending, owner);
        }
        _ = await pending;

        Assert.AreSame(pending, first);
        Assert.IsTrue(contexts.Count > 1);
        Assert.AreSame(owner, contexts[0]);
        for (int index = 1; index < contexts.Count; index++)
        {
            Assert.IsNull(contexts[index]);
        }
    }

    private static async Task DrainWrongContextAsync(Task pending, CapabilityOwnerContext owner)
    {
        while (!pending.IsCompleted)
        {
            Task next = await Task.WhenAny(pending, owner.Posted);
            if (ReferenceEquals(next, pending))
            {
                return;
            }
            owner.Advance();
        }
    }
}
