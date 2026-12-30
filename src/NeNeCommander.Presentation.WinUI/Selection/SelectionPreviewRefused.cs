using System;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed record SelectionPreviewRefused : SelectionPreviewObservation
{
    private SelectionPreviewRefused(ContentPreviewContent content, ContentPreviewObservation read)
    {
        Content = content;
        Read = read;
    }

    internal ContentPreviewContent Content { get; }
    internal ContentPreviewObservation Read { get; }

    internal static SelectionPreviewRefused Create(ContentPreviewContent content, ContentPreviewObservation read)
    {
        return content is not (ContentPreviewIncompleteSignature or ContentPreviewTextInvalid or ContentPreviewTextBinary or
            ContentPreviewTextUnsupportedEncoding or ContentPreviewImageInputLimit or ContentPreviewImageInvalid or
            ContentPreviewImageUnadmitted or ContentPreviewImageDimensionLimit or ContentPreviewImagePixelLimit or
            ContentPreviewImageChunkLimit or ContentPreviewImageDecoderRefused or ContentPreviewImageMismatch)
            ? throw new ArgumentException("Preview refusal must contain only resource-free refusal facts.", nameof(content))
            : new SelectionPreviewRefused(content, read);
    }
}
