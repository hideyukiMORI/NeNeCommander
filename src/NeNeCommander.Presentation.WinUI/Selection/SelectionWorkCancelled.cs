
namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed record SelectionWorkCancelled<TRequest, TPublication> : SelectionWorkCompletion<TRequest, TPublication>
    where TRequest : class
    where TPublication : class, ISelectionPublication
{
    private SelectionWorkCancelled()
    {
    }

    internal static SelectionWorkCancelled<TRequest, TPublication> Instance { get; } = new();
}
