using System;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal abstract record SelectionPreviewObservation
{
    private protected SelectionPreviewObservation()
    {
    }

    internal static SelectionPreviewObservation FromRead(ContentPreviewReadOutcome? outcome)
    {
        return outcome switch
        {
            null => new SelectionPreviewWaiting(),
            ContentPreviewReadObserved observed => FromContent(observed),
            ContentPreviewReadNotApplicable refused => new SelectionPreviewNotApplicable(refused.Reason),
            ContentPreviewReadFailed failed => new SelectionPreviewRejected(failed.Failure),
            _ => throw new InvalidOperationException("A published preview must contain a completed read outcome.")
        };
    }

    private static SelectionPreviewObservation FromContent(ContentPreviewReadObserved observed)
    {
        return observed.Content switch
        {
            ContentPreviewText text => new SelectionPreviewText(text, observed.Observation),
            ContentPreviewImage image => new SelectionPreviewImage(image.Extent, observed.Observation),
            _ => SelectionPreviewRefused.Create(observed.Content, observed.Observation)
        };
    }
}
