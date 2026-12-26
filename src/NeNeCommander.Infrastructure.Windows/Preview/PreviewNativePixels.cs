using System;
using System.Threading;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal static class PreviewNativePixels
{
    internal static PreviewDecodeOutcome Complete(byte[] pixels, WindowsPreviewImageRequest request, PreviewNativePixelOrder order, CancellationToken cancellationToken)
    {
        PreviewPngShape shape = request.Shape;
        int pixelCount = checked((int)(shape.Width * shape.Height));
        int redOffset = order == PreviewNativePixelOrder.BlueFirst ? 2 : 0;
        int blueOffset = 2 - redOffset;
        for (int pixel = pixelCount - 1; pixel >= 0; pixel--)
        {
            if ((pixel & 16383) == 0 && cancellationToken.IsCancellationRequested)
            {
                return PreviewDecodeOutcome.Cancelled;
            }

            int sourceAt = pixel * shape.PixelBytes, targetAt = pixel * 4;
            byte red = pixels[sourceAt + redOffset];
            byte green = pixels[sourceAt + 1];
            byte blue = pixels[sourceAt + blueOffset];
            byte alpha = shape.PixelBytes == 3 ? (byte)255 : pixels[sourceAt + 3];
            pixels[targetAt] = red;
            pixels[targetAt + 1] = green;
            pixels[targetAt + 2] = blue;
            pixels[targetAt + 3] = alpha;
        }

        return cancellationToken.IsCancellationRequested ? PreviewDecodeOutcome.Cancelled : CreateImage(pixels, request);
    }

    private static PreviewDecodeOutcome CreateImage(byte[] pixels, WindowsPreviewImageRequest request)
    {
        PreviewPngShape shape = request.Shape;
        PreviewImageExtentCreation extent = PreviewImageExtent.Create(request.Policy.Image, checked((int)shape.Width), checked((int)shape.Height));
        if (extent is not PreviewImageExtentAccepted accepted)
        {
            throw new InvalidOperationException("Native pixels violate the validated extent.");
        }

        // Only a failed transfer retires here; a successful result must retain its live lease.
        PreviewImageLease? lease = PreviewImageLease.Create(accepted.Extent, pixels);
        try
        {
            PreviewDecodeOutcome outcome = PreviewDecodeOutcome.Completed(ContentPreviewContent.Image(lease));
            lease = null;
            return outcome;
        }
        finally
        {
            lease?.Dispose();
        }
    }
}
