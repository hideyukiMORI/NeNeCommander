using System;
using System.Buffers;
using System.Text;
using System.Threading;

namespace NeNeCommander.Application.Search;

internal sealed class SelectionRankingPipeline
{
    private readonly SelectionWorkPolicy _policy;
    private SelectionSourcePreparation? _preparing;
    private SelectionRankedCandidate?[] _results = [], _scratch = [];
    private int _candidateIndex, _offset, _tokens;
    private int[] _offsets = [];
    private SelectionPreparedText? _queryText;
    private SelectionPreparedQuery? _queryPlan;
    private SelectionMatchCursor? _cursor;
    private int _queryIndex, _queryMatched;
    private int _width, _runStart, _left, _middle, _right, _end, _target;
    private readonly SelectionPreparedSource? _reuse;
    private long _reuseRemaining;
    internal SelectionPreparedSource? Preparation { get; private set; }

    internal SelectionRankingPipeline(SelectionRankingRequest request, SelectionWorkPolicy policy, SelectionPreparedSource? prepared = null)
    {
        if (prepared is not null && !prepared.Matches(request.Source, policy))
        {
            throw new InvalidOperationException("Foreign preparation or source policy");
        }

        Request = request;
        _policy = policy;
        _reuse = prepared;
        _reuseRemaining = prepared?.PreparationTicks ?? 0;
    }

    internal SelectionRankingRequest Request { get; }
    internal SelectionCalculationState Status { get; private set; } = SelectionCalculationState.Pending;
    internal SelectionCalculationPhase Phase { get; private set; } = SelectionCalculationPhase.Start;
    internal long Ticks { get; private set; }
    internal long CandidateUnits { get; private set; }
    internal int CompletedCandidates { get; private set; }
    internal int MatchedCandidates { get; private set; }
    internal SelectionRankedResults CompletedRanking { get => Status == SelectionCalculationState.Complete ? (field ?? throw new InvalidOperationException("A completed calculation is required.")) : throw new InvalidOperationException("An unfinished pipeline cannot publish"); private set; }

    internal int Advance(int budget, CancellationToken cancellation = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(budget);
        int used = 0;
        while (Status == SelectionCalculationState.Pending && used < budget)
        {
            if (cancellation.IsCancellationRequested)
            {
                Status = SelectionCalculationState.Cancelled;
                break;
            }

            if (Ticks == _policy.MaximumTicks)
            {
                Status = SelectionCalculationState.WorkLimitReached;
                break;
            }

            if (Phase == SelectionCalculationPhase.ReusePreparation)
            {
                used += ChargePreparation(budget - used);
                continue;
            }

            used++;
            Ticks++;
            Tick();
        }

        return used;
    }

    private int ChargePreparation(int budget)
    {
        int charge = (int)Math.Min(Math.Min(budget, _policy.MaximumTicks - Ticks), _reuseRemaining);
        Ticks += charge;
        _reuseRemaining -= charge;
        if (_reuseRemaining == 0)
        {
            Preparation = _reuse;
            Phase = SelectionCalculationPhase.PrepareQueryStart;
        }
        return charge;
    }

    private void Tick()
    {
        switch (Phase)
        {
            case var value when value == SelectionCalculationPhase.Start:
                AdmitRequest();
                break;
            case var value when value == SelectionCalculationPhase.Admission:
                AdmitCandidate();
                break;
            case var value when value == SelectionCalculationPhase.AllocatePrepared:
                AllocatePreparation();
                break;
            case var value when value == SelectionCalculationPhase.AllocateResults:
                AllocateResults();
                break;
            case var value when value == SelectionCalculationPhase.AllocateScratch:
                AllocateScratch();
                break;
            default:
                PrepareTick();
                break;
        }
    }

    private void PrepareTick()
    {
        switch (Phase)
        {
            case var value when value == SelectionCalculationPhase.PrepareLabelStart:
                StartLabel();
                break;
            case var value when value == SelectionCalculationPhase.PrepareLabelUnit:
                PrepareLabelUnit();
                break;
            case var value when value == SelectionCalculationPhase.PrepareQueryStart:
                StartQuery();
                break;
            case var value when value == SelectionCalculationPhase.PrepareQueryUnit:
                PrepareQueryUnit();
                break;
            case var value when value == SelectionCalculationPhase.BuildQueryStart:
                StartQueryPlan();
                break;
            case var value when value == SelectionCalculationPhase.BuildQuery:
                BuildQueryPlan();
                break;
            default:
                RankTick();
                break;
        }
    }

    private void RankTick()
    {
        switch (Phase)
        {
            case var value when value == SelectionCalculationPhase.RankStart:
                StartRanking();
                break;
            case var value when value == SelectionCalculationPhase.RankCandidate:
                RankCandidate();
                break;
            case var value when value == SelectionCalculationPhase.SortStart:
                StartSort();
                break;
            case var value when value == SelectionCalculationPhase.SortRun:
                StartSortRun();
                break;
            case var value when value == SelectionCalculationPhase.SortMerge:
                MergeSortItem();
                break;
            case var value when value == SelectionCalculationPhase.Publish:
                Publish();
                break;
            default:
                throw new InvalidOperationException("Unknown pipeline phase.");
        }
    }

    private void AdmitRequest()
    {
        int count = Request.Source.Items.Count;
        if (count > _policy.MaximumCandidates)
        {
            Status = SelectionCalculationState.SourceCountLimit;
            return;
        }

        if (Request.Query.Length > _policy.MaximumQueryUnits)
        {
            Status = SelectionCalculationState.QueryLengthLimit;
            return;
        }

        Phase = SelectionCalculationPhase.Admission;
        return;
    }

    private void AdmitCandidate()
    {
        int count = Request.Source.Items.Count;
        if (_candidateIndex == count)
        {
            _candidateIndex = 0;
            Phase = SelectionCalculationPhase.AllocatePrepared;
            return;
        }

        int length = Request.Source.Items[_candidateIndex].Label.Length;
        if (length > _policy.MaximumLabelUnits)
        {
            Status = SelectionCalculationState.LabelLengthLimit;
            return;
        }

        if (length > _policy.MaximumCandidateUnits - CandidateUnits)
        {
            Status = SelectionCalculationState.TotalTextLimit;
            return;
        }

        CandidateUnits += length;
        _candidateIndex++;
        return;
    }

    private void AllocatePreparation()
    {
        if (_reuse is null)
        {
            _preparing = SelectionSourcePreparation.Create(Request.Source, _policy);
        }

        Phase = SelectionCalculationPhase.AllocateResults;
        return;
    }

    private void AllocateResults()
    {
        int count = Request.Source.Items.Count;
        _results = new SelectionRankedCandidate?[count];
        Phase = SelectionCalculationPhase.AllocateScratch;
        return;
    }

    private void AllocateScratch()
    {
        int count = Request.Source.Items.Count;
        _scratch = new SelectionRankedCandidate?[count];
        Phase = _reuse is null ? SelectionCalculationPhase.PrepareLabelStart : SelectionCalculationPhase.ReusePreparation;
        return;
    }

    private void StartLabel()
    {
        if ((_preparing ?? throw new InvalidOperationException("The active calculation phase requires _preparing.")).Complete)
        {
            Preparation = _preparing.Finish();
            _preparing = null;
            Phase = SelectionCalculationPhase.PrepareQueryStart;
            return;
        }

        _preparing.StartLabel();
        Phase = SelectionCalculationPhase.PrepareLabelUnit;
        return;
    }

    private void PrepareLabelUnit()
    {
        if ((_preparing ?? throw new InvalidOperationException("The active calculation phase requires _preparing.")).NextUnit())
        {
            return;
        }

        Phase = SelectionCalculationPhase.PrepareLabelStart;
        return;
    }

    private void StartQuery()
    {
        StartText(Request.Query);
        Phase = SelectionCalculationPhase.PrepareQueryUnit;
        return;
    }

    private void PrepareQueryUnit()
    {
        if (_offset < Request.Query.Length)
        {
            NextUnit(Request.Query);
            return;
        }

        _queryText = new SelectionPreparedText(Request.Query, _offsets, _tokens);
        Phase = SelectionCalculationPhase.BuildQueryStart;
        return;
    }

    private void StartQueryPlan()
    {
        _queryPlan = new SelectionPreparedQuery(_queryText ?? throw new InvalidOperationException("The active calculation phase requires _queryText."));
        _queryIndex = 1;
        _queryMatched = 0;
        Phase = SelectionCalculationPhase.BuildQuery;
        return;
    }

    private void BuildQueryPlan()
    {
        if (_queryIndex == (_queryText ?? throw new InvalidOperationException("The active calculation phase requires _queryText.")).Length)
        {
            Phase = SelectionCalculationPhase.RankStart;
            return;
        }

        if (_queryText.Length == 0)
        {
            Phase = SelectionCalculationPhase.RankStart;
            return;
        }

        if (_queryText.ElementEquals(_queryIndex, _queryText, _queryMatched))
        {
            _queryMatched++;
            (_queryPlan ?? throw new InvalidOperationException("The active calculation phase requires _queryPlan.")).SetFailure(_queryIndex++, _queryMatched);
        }
        else if (_queryMatched == 0)
        {
            (_queryPlan ?? throw new InvalidOperationException("The active calculation phase requires _queryPlan.")).SetFailure(_queryIndex++, 0);
        }
        else
        {
            _queryMatched = (_queryPlan ?? throw new InvalidOperationException("The active calculation phase requires _queryPlan.")).FailureAt(_queryMatched - 1);
        }

        return;
    }

    private void StartRanking()
    {
        int count = Request.Source.Items.Count;
        _cursor = new SelectionMatchCursor(_queryPlan ?? throw new InvalidOperationException("The active calculation phase requires _queryPlan."));
        _candidateIndex = 0;
        if (count == 0)
        {
            Phase = SelectionCalculationPhase.SortStart;
            return;
        }

        (Preparation ?? throw new InvalidOperationException("The active calculation phase requires Preparation.")).ResetCursor(_cursor, 0);
        Phase = SelectionCalculationPhase.RankCandidate;
        return;
    }

    private void RankCandidate()
    {
        int count = Request.Source.Items.Count;
        if (!(_cursor ?? throw new InvalidOperationException("The active calculation phase requires _cursor.")).Done)
        {
            _cursor.Tick();
            return;
        }

        if (_cursor.Rank is SelectionRank rank)
        {
            _results[MatchedCandidates++] = SelectionRankedCandidate.Create(Request.Source.Items[_candidateIndex], rank);
        }

        CompletedCandidates++;
        if (++_candidateIndex == count)
        {
            Phase = SelectionCalculationPhase.SortStart;
        }
        else
        {
            (Preparation ?? throw new InvalidOperationException("The active calculation phase requires Preparation.")).ResetCursor(_cursor, _candidateIndex);
        }

        return;
    }

    private void StartSort()
    {
        _width = 1;
        _runStart = 0;
        Phase = MatchedCandidates < 2 ? SelectionCalculationPhase.Publish : SelectionCalculationPhase.SortRun;
        return;
    }

    private void StartSortRun()
    {
        if (_runStart == MatchedCandidates)
        {
            (_results, _scratch) = (_scratch, _results);
            _width *= 2;
            _runStart = 0;
            if (_width >= MatchedCandidates)
            {
                Phase = SelectionCalculationPhase.Publish;
            }

            return;
        }

        _left = _runStart;
        _middle = Math.Min(_runStart + _width, MatchedCandidates);
        _right = _middle;
        _end = Math.Min(_runStart + (2 * _width), MatchedCandidates);
        _target = _runStart;
        Phase = SelectionCalculationPhase.SortMerge;
        return;
    }

    private void MergeSortItem()
    {
        if (_target == _end)
        {
            _runStart = _end;
            Phase = SelectionCalculationPhase.SortRun;
            return;
        }

        bool takeLeft = _left != _middle && (_right == _end || SelectionRankedCandidate.Compare(_results[_left] ?? throw new InvalidOperationException("Left match is absent."), _results[_right] ?? throw new InvalidOperationException("Right match is absent.")) <= 0);
        _scratch[_target++] = takeLeft ? _results[_left++] : _results[_right++];
        return;
    }

    private void Publish()
    {
        CompletedRanking = new SelectionRankedResults(Request, _results, MatchedCandidates);
        Status = SelectionCalculationState.Complete;
        return;
    }

    private void StartText(string text)
    {
        _offsets = new int[text.Length + 1];
        _offset = _tokens = 0;
    }

    private void NextUnit(string text)
    {
        if (Rune.DecodeFromUtf16(text.AsSpan(_offset), out _, out int consumed) != OperationStatus.Done)
        {
            consumed = 1;
        }

        _offset += consumed;
        _offsets[++_tokens] = _offset;
    }
}
