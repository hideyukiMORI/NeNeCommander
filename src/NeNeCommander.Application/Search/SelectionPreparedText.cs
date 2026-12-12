using System;

namespace NeNeCommander.Application.Search;

internal sealed class SelectionPreparedText
{
    private readonly int[] _starts;
    internal SelectionPreparedText(string text, int[] starts, int tokenCount)
    {
        Text = text;
        _starts = starts;
        Length = tokenCount;
    }

    internal string Text { get; }
    internal int Length { get; }

    // A lone surrogate remains a literal unit. Callers have already checked the end.
    internal static int NextOffset(string text, int offset)
    {
        return offset + (char.IsSurrogatePair(text, offset) ? 2 : 1);
    }

    internal bool ElementEquals(int index, SelectionPreparedText other, int otherIndex)
    {
        ReadOnlySpan<char> left = Text.AsSpan(_starts[index], _starts[index + 1] - _starts[index]);
        ReadOnlySpan<char> right = other.Text.AsSpan(other._starts[otherIndex], other._starts[otherIndex + 1] - other._starts[otherIndex]);
        return left.Equals(right, StringComparison.OrdinalIgnoreCase);
    }
}
