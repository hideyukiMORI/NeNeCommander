using NeNeCommander.Application.Preview;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed record SelectionPreviewNotApplicable : SelectionPreviewObservation
{
    internal SelectionPreviewNotApplicable(ContentPreviewTargetReason reason)
    {
        Reason = reason;
    }

    internal ContentPreviewTargetReason Reason { get; }
}
