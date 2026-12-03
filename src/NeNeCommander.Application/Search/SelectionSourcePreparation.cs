using System;
using System.Buffers;
using System.Text;

namespace NeNeCommander.Application.Search;

internal sealed class SelectionSourcePreparation
{
    private readonly SelectionPreparedText?[] _texts;
    private int[] _offsets = [];
    private int _index, _offset, _tokens;
    private long _units;
    private bool _active;
    private SelectionPreparedSource? _completed;
    private SelectionSourcePreparation(SelectionRankingSource source, SelectionWorkPolicy policy)
    {
        Source = source;
        Policy = policy;
        _texts = new SelectionPreparedText?[source.Items.Count];
    }

    internal SelectionRankingSource Source { get; }
    internal SelectionWorkPolicy Policy { get; }
    internal int Count => _texts.Length;
    internal long Tokens { get; private set; }
    internal bool Complete => _index == Source.Items.Count && !_active;

    internal static SelectionSourcePreparation Create(SelectionRankingSource source, SelectionWorkPolicy policy)
    {
        return source.Items.Count <= policy.MaximumCandidates ? new SelectionSourcePreparation(source, policy) : throw new InvalidOperationException("Source count must be admitted.");
    }

    internal void StartLabel()
    {
        if (_completed is not null || _active || Complete)
        {
            throw new InvalidOperationException("No mutable label preparation.");
        }

        int length = Source.Items[_index].Label.Length;
        if (length > Policy.MaximumLabelUnits || length > Policy.MaximumCandidateUnits - _units)
        {
            throw new InvalidOperationException("Whole source must be admitted.");
        }

        _units += length;
        _offsets = new int[length + 1];
        _offset = _tokens = 0;
        _active = true;
    }

    internal bool NextUnit()
    {
        if (_completed is not null || !_active)
        {
            throw new InvalidOperationException("No mutable label preparation.");
        }

        string label = Source.Items[_index].Label;
        if (_offset < label.Length)
        {
            if (Rune.DecodeFromUtf16(label.AsSpan(_offset), out _, out int consumed) != OperationStatus.Done)
            {
                consumed = 1;
            }

            _offset += consumed;
            _offsets[++_tokens] = _offset;
            Tokens++;
            return true;
        }

        _texts[_index++] = new SelectionPreparedText(label, _offsets, _tokens);
        _offsets = [];
        _active = false;
        return false;
    }

    internal SelectionPreparedSource Finish()
    {
        if (!Complete)
        {
            throw new InvalidOperationException("Cannot retain incomplete source preparation.");
        }

        _completed ??= SelectionPreparedSource.Create(this);
        return _completed;
    }

    internal void ResetCursor(SelectionMatchCursor cursor, int index)
    {
        cursor.Reset(_texts[index] ?? throw new InvalidOperationException("Source preparation is incomplete."));
    }
}
