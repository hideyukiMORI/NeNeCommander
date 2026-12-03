namespace NeNeCommander.Application.Sessions;

/// <summary>An identity-bearing query; equal text in a later query does not revive earlier results.</summary>
public sealed class SelectionQuery
{
    private SelectionQuery(SelectionSource source, string text)
    {
        Source = source;
        Text = text;
    }

    /// <summary>Gets the source captured by this query.</summary>
    public SelectionSource Source { get; }

    /// <summary>Gets unchanged query text, including its original UTF-16 code units.</summary>
    public string Text { get; }

    internal static SelectionQuery Create(SelectionSource source, string text)
    {
        return new SelectionQuery(source, text);
    }
}
