
namespace NeNeCommander.Presentation.WinUI.Selection;

internal abstract record SelectionWorkCompletion<TRequest, TPublication>
    where TRequest : class
    where TPublication : class, ISelectionPublication
{
    private protected SelectionWorkCompletion()
    {
    }
}
