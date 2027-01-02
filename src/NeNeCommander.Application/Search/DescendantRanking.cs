using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Search;

// One producer owns the matcher and replay cache. The UI sees only immutable windows.
internal sealed class DescendantRanking
{
    private const int Visible = 128;
    private readonly WindowsLocalPath _root;
    private readonly List<DescendantListing> _history = [];
    private readonly SortedSet<SelectionRankedCandidate> _best = new(
        Comparer<SelectionRankedCandidate>.Create(Compare));
    private FileObjectIdentity? _origin;
    private int _units;
    private int _count;
    private bool _overflow;
    private long _matchCount;
    private SelectionResultStatus _status = SelectionResultStatus.Complete;

    internal DescendantRanking(WindowsLocalPath root)
    {
        _root = root;
    }

    internal SelectionPickerOpen? Open { get; private set; }
    internal bool NeedsReplay { get; private set; }
    internal bool HasBatches => Open is not null;

    internal DescendantWindow Append(SelectionPickerOpen open, DescendantListing batch, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (!ReferenceEquals(open, Open))
        {
            Reset(open, token);
        }
        if (batch.Status == SelectionResultStatus.Complete && batch.Candidates.Count != 0)
        {
            DescendantEntry first = ((DescendantSelectionCandidate)batch.Candidates[0]).Entry;
            _origin ??= first.RootIdentity;
            if (first.Root != _root || first.RootIdentity != _origin)
            {
                throw new InvalidOperationException("Changed descendant origin.");
            }
            Rank(open, batch, token);
            Remember(batch);
        }
        SelectionResultStatus status = batch.Status == SelectionResultStatus.Complete ? _status : batch.Status;
        DescendantListing rows = status != SelectionResultStatus.Complete && _best.Count == 0
            ? DescendantListing.Refused(status)
            : DescendantListing.Ranked(_best.Select(Entry));
        return new DescendantWindow(open, rows, _matchCount, status);
    }

    private void Remember(DescendantListing batch)
    {
        if (_overflow)
        {
            return;
        }
        _count += batch.Candidates.Count;
        foreach (SelectionCandidate candidate in batch.Candidates)
        {
            _units += ((DescendantSelectionCandidate)candidate).Entry.Path.CanonicalText.Length;
        }
        _overflow = _count > 4096 || _units > 524288;
        if (!_overflow)
        {
            _history.Add(batch);
        }
    }

    private void Reset(SelectionPickerOpen open, CancellationToken token)
    {
        Open = open;
        NeedsReplay = _overflow;
        _best.Clear();
        _matchCount = 0;
        _status = SelectionResultStatus.Complete;
        foreach (DescendantListing batch in _history)
        {
            Rank(open, batch, token);
        }
    }

    private void Rank(SelectionPickerOpen open, DescendantListing batch, CancellationToken token)
    {
        if (_status != SelectionResultStatus.Complete)
        {
            return;
        }
        SelectionRankingSource source = SelectionRankingSource.ForBatch(open.Source, batch);
        SelectionRankingPipeline pipeline = new(SelectionRankingRequest.Create(source, open), SelectionWorkPolicy.Default);
        while (pipeline.Status == SelectionCalculationState.Pending)
        {
            _ = pipeline.Advance(2048, token);
        }
        token.ThrowIfCancellationRequested();
        if (pipeline.Status != SelectionCalculationState.Complete)
        {
            _status = pipeline.Status == SelectionCalculationState.QueryLengthLimit
                ? SelectionResultStatus.QueryLengthLimit : SelectionResultStatus.WorkLimitReached;
            return;
        }
        SelectionRankedResults matches = pipeline.CompletedRanking;
        for (int index = 0; index < matches.Count; index++)
        {
            if (_best.Add(matches.At(index)))
            {
                _matchCount++;
            }
            if (_best.Count > Visible)
            {
                _ = _best.Remove(_best.Max!);
            }
        }
    }

    private static DescendantEntry Entry(SelectionRankedCandidate candidate)
    {
        return ((DescendantSelectionCandidate)candidate.Candidate.Target).Entry;
    }

    private static int Compare(SelectionRankedCandidate left, SelectionRankedCandidate right)
    {
        int order = SelectionRankedCandidate.CompareRank(left, right);
        return order != 0 ? order : StringComparer.Ordinal.Compare(Entry(left).RelativePath, Entry(right).RelativePath);
    }
}
