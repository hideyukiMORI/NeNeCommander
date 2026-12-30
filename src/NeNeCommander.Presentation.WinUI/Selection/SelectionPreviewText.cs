using NeNeCommander.Application.Preview;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed record SelectionPreviewText : SelectionPreviewObservation
{
    internal SelectionPreviewText(ContentPreviewText text, ContentPreviewObservation read)
    {
        Text = text;
        Read = read;
    }

    internal ContentPreviewText Text { get; }
    internal ContentPreviewObservation Read { get; }
}
