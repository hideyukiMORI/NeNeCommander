using System.Globalization;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Search;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Tests;

internal static class SelectionRankingTestValues
{
    internal static async Task<SelectionRankingSource> SourceAsync(params string[] labels)
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        (string Name, DirectoryEntryKind Kind)[] entries = new (string, DirectoryEntryKind)[labels.Length];
        for (int index = 0; index < entries.Length; index++)
        {
            entries[index] = (index.ToString("D5", CultureInfo.InvariantCulture) + ".txt", DirectoryEntryKind.File);
        }
        await context.Panes.ListBothAsync(DualPaneSessionTestContext.Listing("C:\\left", entries), DualPaneSessionTestContext.Listing("C:\\right"));
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        return SelectionRankingSource.Create(open.Source, candidate => labels[candidate.Ordinal]);
    }

    internal static SelectionRankingRequest Request(SelectionRankingSource source, string query)
    {
        return SelectionRankingRequest.Create(source, SelectionPickerOpen.Create(source.Source, query));
    }

    internal static SelectionRankingPipeline Complete(SelectionRankingRequest request, SelectionWorkPolicy policy, SelectionPreparedSource? prepared = null)
    {
        SelectionRankingPipeline pipeline = new(request, policy, prepared);
        while (pipeline.Status == SelectionCalculationState.Pending)
        {
            int consumed = pipeline.Advance(17);
            Assert.IsTrue(consumed is >= 0 and <= 17);
        }
        return pipeline;
    }

    internal static void Equal(SelectionRankingPipeline first, SelectionRankingPipeline second)
    {
        Assert.AreEqual(first.Status, second.Status);
        Assert.AreEqual(first.Ticks, second.Ticks);
        Assert.AreEqual(first.CandidateUnits, second.CandidateUnits);
        if (first.Status != SelectionCalculationState.Complete) { return; }
        Assert.AreEqual(first.CompletedRanking.Count, second.CompletedRanking.Count);
        for (int index = 0; index < first.CompletedRanking.Count; index++)
        {
            Assert.AreSame(first.CompletedRanking.At(index).Candidate, second.CompletedRanking.At(index).Candidate);
            Assert.AreEqual(first.CompletedRanking.At(index).Rank, second.CompletedRanking.At(index).Rank);
        }
    }
}
