using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Search;

namespace NeNeCommander.Application.Tests;

/// <summary>Checks ranking against a bounded exhaustive window oracle independent of KMP and dynamic matching.</summary>
[TestClass]
public sealed class SelectionRankingOracleTests
{
    /// <summary>Every binary label through seven units is ranked by shortest window, earliest start and original order.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    public async Task AdvanceWhenBinaryInputsAreExhaustiveMatchesIndependentWindowOrderAsync(int queryLength)
    {
        string[] labels = [.. Enumerable.Range(0, 8).SelectMany(Words).Reverse()];
        SelectionRankingSource source = await SelectionRankingTestValues.SourceAsync(labels);
        foreach (string query in Words(queryLength))
        {
            SelectionRankingPipeline actual = SelectionRankingTestValues.Complete(SelectionRankingTestValues.Request(source, query), SelectionWorkPolicy.Default);
            List<SelectionRankedCandidate> expected = [];
            for (int index = 0; index < labels.Length; index++)
            {
                if (RankByWindows(labels[index], query) is SelectionRank rank)
                {
                    expected.Add(SelectionRankedCandidate.Create(source.Items[index], rank));
                }
            }

            SelectionRankedCandidate[] ordered = [.. expected.OrderBy(value => value.Rank.Tier.SortOrder).ThenBy(value => value.Rank.Gaps)
                .ThenBy(value => value.Rank.Start).ThenBy(value => value.Rank.Length).ThenBy(value => value.Candidate.Ordinal)];
            Assert.AreEqual(SelectionCalculationState.Complete, actual.Status, query);
            Assert.AreEqual(labels.Length, actual.CompletedCandidates, query);
            Assert.AreEqual(ordered.Length, actual.CompletedRanking.Count, query);
            for (int index = 0; index < ordered.Length; index++)
            {
                Assert.AreSame(ordered[index].Candidate, actual.CompletedRanking.At(index).Candidate, query);
                Assert.AreEqual(ordered[index].Rank, actual.CompletedRanking.At(index).Rank, query);
            }
        }
    }

    private static IEnumerable<string> Words(int length)
    {
        for (int value = 0; value < 1 << length; value++)
        {
            char[] text = new char[length];
            for (int index = 0; index < length; index++)
            {
                text[index] = (value & (1 << index)) == 0 ? 'a' : 'b';
            }

            yield return new string(text);
        }
    }

    private static SelectionRank? RankByWindows(string label, string query)
    {
        if (query.Length == 0)
        {
            return SelectionRank.Create(SelectionRankTier.Exact, 0, 0, 0);
        }

        int contiguous = label.IndexOf(query, StringComparison.Ordinal);
        if (contiguous >= 0)
        {
            return ContiguousRank(label, query, contiguous);
        }

        for (int width = query.Length; width <= label.Length; width++)
        {
            for (int start = 0; start <= label.Length - width; start++)
            {
                if (ContainsSubsequence(label.AsSpan(start, width), query))
                {
                    return SelectionRank.Create(SelectionRankTier.Subsequence, width - query.Length, start, label.Length);
                }
            }
        }

        return null;
    }

    private static SelectionRank ContiguousRank(string label, string query, int start)
    {
        SelectionRankTier tier = start > 0 ? SelectionRankTier.Substring : label.Length == query.Length ? SelectionRankTier.Exact : SelectionRankTier.Prefix;
        return SelectionRank.Create(tier, 0, start, label.Length);
    }
    private static bool ContainsSubsequence(ReadOnlySpan<char> window, string query)
    {
        int matched = 0;
        foreach (char value in window)
        {
            if (value == query[matched] && ++matched == query.Length)
            {
                return true;
            }
        }

        return false;
    }
}
