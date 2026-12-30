using System;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed record SelectionWorkCompleted<TRequest, TPublication> : SelectionWorkCompletion<TRequest, TPublication>
    where TRequest : class
    where TPublication : class, ISelectionPublication
{
    private SelectionWorkCompleted(TRequest request, TPublication publication)
    {
        Request = request;
        Publication = publication;
    }

    internal TRequest Request { get; }
    internal TPublication Publication { get; }

    internal static SelectionWorkCompleted<TRequest, TPublication> Create(TRequest request, TPublication publication)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(publication);
        return new SelectionWorkCompleted<TRequest, TPublication>(request, publication);
    }
}
