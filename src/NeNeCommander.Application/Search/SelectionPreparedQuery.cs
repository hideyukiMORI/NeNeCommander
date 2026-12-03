namespace NeNeCommander.Application.Search;

internal sealed class SelectionPreparedQuery
{
    private readonly int[] _failure;
    internal SelectionPreparedQuery(SelectionPreparedText text)
    {
        Text = text;
        _failure = new int[text.Length];
    }

    internal SelectionPreparedText Text { get; }

    internal int FailureAt(int index)
    {
        return _failure[index];
    }

    internal void SetFailure(int index, int value)
    {
        _failure[index] = value;
    }
}
