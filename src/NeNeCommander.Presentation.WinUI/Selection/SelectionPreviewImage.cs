using NeNeCommander.Application.Preview;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed record SelectionPreviewImage : SelectionPreviewObservation
{
    internal SelectionPreviewImage(PreviewImageExtent extent, ContentPreviewObservation read)
    {
        Extent = extent;
        Read = read;
    }

    internal PreviewImageExtent Extent { get; }
    internal ContentPreviewObservation Read { get; }
}
