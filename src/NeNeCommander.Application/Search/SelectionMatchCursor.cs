using System;

namespace NeNeCommander.Application.Search;

internal sealed class SelectionMatchCursor
{
    private readonly int[] _starts;
    private readonly SelectionPreparedQuery _plan;
    internal SelectionMatchCursor(SelectionPreparedQuery plan)
    {
        _plan = plan;
        _starts = new int[_plan.Text.Length];
    }

    private SelectionPreparedText _candidate = new(string.Empty, [0], 0);
    private int _index, _matched, _fill, _part, _bestSpan, _bestStart;
    internal SelectionRank? Rank { get => Done ? field : throw new InvalidOperationException("The match is unfinished."); private set; }
    internal bool Done => Phase == SelectionMatchPhase.Done;
    internal SelectionMatchPhase Phase { get; private set; } = SelectionMatchPhase.Initial;

    internal void Reset(SelectionPreparedText candidate)
    {
        _candidate = candidate;
        Phase = SelectionMatchPhase.Initial;
        _index = _matched = _fill = 0;
        _part = _plan.Text.Length - 1;
        _bestSpan = int.MaxValue;
        _bestStart = -1;
        Rank = null;
    }

    private void Finish(SelectionRank? rank)
    {
        Rank = rank;
        Phase = SelectionMatchPhase.Done;
    }

    // One tick performs at most one scalar comparison and constant state work.
    internal void Tick()
    {
        switch (Phase)
        {
            case var value when value == SelectionMatchPhase.Initial:
                Start();
                break;
            case var value when value == SelectionMatchPhase.Contiguous:
                MatchContiguous();
                break;
            case var value when value == SelectionMatchPhase.Subsequence:
                MatchSubsequence();
                break;
            case var value when value == SelectionMatchPhase.Fill:
                Fill();
                break;
            case var value when value == SelectionMatchPhase.Dynamic:
                MatchDynamic();
                break;
            default:
                throw new InvalidOperationException("A match must be unfinished to advance.");
        }
    }

    private void Start()
    {
        if (_plan.Text.Length == 0)
        {
            Finish(SelectionRank.Create(SelectionRankTier.Exact, 0, 0, 0));
        }
        else if (_candidate.Length < _plan.Text.Length)
        {
            Finish(null);
        }
        else
        {
            Phase = SelectionMatchPhase.Contiguous;
        }
    }

    private void MatchContiguous()
    {
        if (_index == _candidate.Length)
        {
            _index = _matched = 0;
            Phase = SelectionMatchPhase.Subsequence;
            return;
        }

        if (_candidate.ElementEquals(_index, _plan.Text, _matched))
        {
            _matched++;
            _index++;
            if (_matched == _plan.Text.Length)
            {
                int start = _index - _matched;
                Finish(SelectionRank.Create(ContiguousTier(start), 0, start, _candidate.Length));
            }
        }
        else if (_matched != 0)
        {
            _matched = _plan.FailureAt(_matched - 1);
        }
        else
        {
            _index++;
        }
    }

    private SelectionRankTier ContiguousTier(int start)
    {
        return start != 0
            ? SelectionRankTier.Substring
            : _candidate.Length != _plan.Text.Length ? SelectionRankTier.Prefix : SelectionRankTier.Exact;
    }

    private void MatchSubsequence()
    {
        if (_index == _candidate.Length)
        {
            Finish(null);
            return;
        }

        if (_candidate.ElementEquals(_index++, _plan.Text, _matched))
        {
            _matched++;
        }

        if (_matched == _plan.Text.Length)
        {
            Phase = SelectionMatchPhase.Fill;
            _index = 0;
        }
    }

    private void Fill()
    {
        if (_fill == _starts.Length)
        {
            Phase = SelectionMatchPhase.Dynamic;
        }
        else
        {
            _starts[_fill++] = -1;
        }
    }

    private void MatchDynamic()
    {
        if (_index == _candidate.Length)
        {
            FinishDynamic();
            return;
        }

        if (_candidate.ElementEquals(_index, _plan.Text, _part))
        {
            RetainStart();
        }

        if (--_part < 0)
        {
            _part = _plan.Text.Length - 1;
            _index++;
        }
    }

    private void RetainStart()
    {
        int start = _part == 0 ? _index : _starts[_part - 1];
        if (start < 0)
        {
            return;
        }

        _starts[_part] = start;
        if (_part == _plan.Text.Length - 1)
        {
            RetainSpan(start);
        }
    }

    private void RetainSpan(int start)
    {
        int span = _index - start + 1;
        if (span < _bestSpan || (span == _bestSpan && start < _bestStart))
        {
            _bestSpan = span;
            _bestStart = start;
        }
    }

    private void FinishDynamic()
    {
        if (_bestStart < 0)
        {
            Finish(null);
            return;
        }

        SelectionRankTier tier = _bestSpan != _plan.Text.Length ? SelectionRankTier.Subsequence : ContiguousTier(_bestStart);
        Finish(SelectionRank.Create(tier, _bestSpan - _plan.Text.Length, _bestStart, _candidate.Length));
    }
}
