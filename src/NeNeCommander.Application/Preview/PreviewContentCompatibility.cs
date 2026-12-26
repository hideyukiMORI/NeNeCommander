using System;

namespace NeNeCommander.Application.Preview;

internal static class PreviewContentCompatibility
{
    internal static void Require(ContentPreviewObservation observation, ContentPreviewContent content)
    {
        if (observation.PayloadBytes == 0)
        {
            RequireEmpty(content);
            return;
        }
        switch (content)
        {
            case ContentPreviewText text:
                PreviewTextValidation.RequireCompatible(observation, text);
                return;
            case ContentPreviewImage image:
                RequireImage(observation, image);
                return;
            case ContentPreviewImageInputLimit:
                RequireCap(observation);
                return;
            case ContentPreviewIncompleteSignature or ContentPreviewTextInvalid or ContentPreviewTextBinary or ContentPreviewTextUnsupportedEncoding:
                return;
            case ContentPreviewImageInvalid or ContentPreviewImageUnadmitted or ContentPreviewImageDimensionLimit or ContentPreviewImagePixelLimit or ContentPreviewImageChunkLimit or ContentPreviewImageDecoderRefused or ContentPreviewImageMismatch:
                RequireEof(observation);
                return;
            default:
                throw new InvalidOperationException("Unknown preview content case.");
        }
    }
    private static void RequireEmpty(ContentPreviewContent content)
    {
        if (content is not ContentPreviewText { Text.Length: 0, Encoding: TextPreviewEncodingUtf8, DisplayEnd: TextPreviewDisplayEndFull })
        {
            throw new ArgumentException("Empty EOF requires empty full UTF-8 text.", nameof(content));
        }
    }
    private static void RequireImage(ContentPreviewObservation observation, ContentPreviewImage image)
    {
        RequireEof(observation);
        image.Lease.RequireLive();
        if (PreviewImageExtent.Create(observation.Policy.Image, image.Extent.Width, image.Extent.Height) is PreviewImageExtentRejected)
        {
            throw new ArgumentException("Image extent exceeds the exact read policy.", nameof(image));
        }
    }
    private static void RequireCap(ContentPreviewObservation observation)
    {
        if (observation.End is not ContentPreviewReadByteCap)
        {
            throw new ArgumentException("Image input limit requires an actual cap probe.", nameof(observation));
        }
    }
    private static void RequireEof(ContentPreviewObservation observation)
    {
        if (observation.End is not ContentPreviewReadEof)
        {
            throw new ArgumentException("Image parser/native results require complete admitted input.", nameof(observation));
        }
    }
}
