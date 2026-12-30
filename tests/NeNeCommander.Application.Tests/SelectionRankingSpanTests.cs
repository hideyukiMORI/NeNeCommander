using System.Globalization;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Search;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves minimum-gap and earliest-position ranks against explicit independently counted alternatives.</summary>
[TestClass]
public sealed class SelectionRankingSpanTests
{
    /// <summary>Repeated scalar choices cannot retain a wider match, prefer a later equal span or reuse a backward prefix.</summary>
    [TestMethod]
    [DataRow("a---b-a-b", "ab", "3:1:6:9")]
    [DataRow("a-b-a-b", "ab", "3:1:0:7")]
    [DataRow("a---b---c-a-b-c", "abc", "3:2:10:15")]
    [DataRow("ab---b-c", "abc", "3:5:0:8")]
    [DataRow("b-a-b-a-c", "abc", "3:4:2:9")]
    public async Task AdvanceWhenSeveralSubsequencesExistSelectsMinimumSpanThenEarliestStartAsync(string label, string query, string expected)
    {
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync(label);
        SelectionRankingPipeline pipeline = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, query), SelectionWorkPolicy.Default);

        Assert.AreEqual(SelectionCalculationState.Complete, pipeline.Status);
        Assert.AreEqual(1, pipeline.CompletedRanking.Count);
        SelectionRank rank = pipeline.CompletedRanking.At(0).Rank;
        Assert.AreEqual(expected, string.Create(CultureInfo.InvariantCulture, $"{rank.Tier.SortOrder}:{rank.Gaps}:{rank.Start}:{rank.Length}"));
        Assert.AreSame(source.Source.Candidates[0], pipeline.CompletedRanking.At(0).Candidate.Target);
    }
}
