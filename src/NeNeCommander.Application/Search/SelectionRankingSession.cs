using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Search;
/// <summary>Runs bounded query calculations and retains at most one exact completed source preparation.</summary>
public sealed class SelectionRankingSession
{
    private readonly SelectionPreparationSlot _preparation = new();
    /// <summary>Ranks one current query over its exact captured labels; the caller owns asynchronous drain and publication.</summary>
    public async Task<SelectionRankingOutcome> RankAsync(SelectionRankingSource source, SelectionPickerOpen selection, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(selection);
        SelectionRankingRequest request = SelectionRankingRequest.Create(source, selection);
        SelectionWorkPolicy policy = SelectionWorkPolicy.Default;
        SelectionPreparationTicket ticket = _preparation.Begin(source, policy);
        SelectionRankingPipeline pipeline = new(request, policy, _preparation.Read(ticket));
        while (pipeline.Status == SelectionCalculationState.Pending)
        {
            _ = pipeline.Advance(2048, cancellationToken);
            _preparation.Retain(ticket, pipeline.Preparation);
            await Task.Yield();
        }

        return cancellationToken.IsCancellationRequested || pipeline.Status == SelectionCalculationState.Cancelled ? SelectionRankingCancelled.Instance : SelectionRankingCompleted.Create(CreateResult(selection.Query, pipeline));
    }

    /// <summary>Revokes source retention before invalidation or terminal close; late calculations cannot retain their old preparation.</summary>
    public void RetireSource()
    {
        _preparation.Retire();
    }

    private static SelectionResults CreateResult(SelectionQuery query, SelectionRankingPipeline pipeline)
    {
        SelectionCandidate[] candidates = [];
        if (pipeline.Status == SelectionCalculationState.Complete)
        {
            candidates = new SelectionCandidate[pipeline.CompletedRanking.Count];
            for (int index = 0; index < candidates.Length; index++)
            {
                candidates[index] = pipeline.CompletedRanking.At(index).Candidate.Target;
            }
        }

        SelectionResultStatus status = pipeline.Status switch
        {
            var value when value == SelectionCalculationState.Complete => SelectionResultStatus.Complete,
            var value when value == SelectionCalculationState.WorkLimitReached => SelectionResultStatus.WorkLimitReached,
            var value when value == SelectionCalculationState.SourceCountLimit => SelectionResultStatus.SourceCountLimit,
            var value when value == SelectionCalculationState.LabelLengthLimit => SelectionResultStatus.LabelLengthLimit,
            var value when value == SelectionCalculationState.TotalTextLimit => SelectionResultStatus.TotalTextLimit,
            var value when value == SelectionCalculationState.QueryLengthLimit => SelectionResultStatus.QueryLengthLimit,
            _ => throw new InvalidOperationException("Only a complete whole-query outcome can publish."),
        };
        return SelectionResults.Create(query, candidates, status);
    }
}
