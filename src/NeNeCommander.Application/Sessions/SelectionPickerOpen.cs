using NeNeCommander.Application.Panes;

namespace NeNeCommander.Application.Sessions;

/// <summary>An open picker with one captured source and one exact query identity.</summary>
public sealed record SelectionPickerOpen : SelectionState
{
    private SelectionPickerOpen(SelectionSource source, string text)
    {
        Source = source;
        Query = SelectionQuery.Create(source, text);
    }

    /// <summary>Gets the source whose immutable candidates remain stable across query changes.</summary>
    public SelectionSource Source { get; }

    /// <summary>Gets the exact query identity required for result publication.</summary>
    public SelectionQuery Query { get; }

    /// <summary>Searching an entire drive or distribution requires an explicit nonblank query.</summary>
    public bool AwaitingRootQuery => Source.Kind == SelectionSourceKind.Descendants &&
        string.IsNullOrWhiteSpace(Query.Text) &&
        ((PaneContentListed)(Source.Side == PaneSide.Left ? Source.Left : Source.Right).Content).State.Location.Parent is null;

    internal static SelectionPickerOpen Create(SelectionSource source, string text)
    {
        return new SelectionPickerOpen(source, text);
    }

    private protected override void RestrictDerivation()
    {
    }
}
