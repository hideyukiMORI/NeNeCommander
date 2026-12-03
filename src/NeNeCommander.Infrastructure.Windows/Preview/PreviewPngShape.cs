using System;
using System.Buffers.Binary;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed record PreviewPngShape
{
    private PreviewPngShape(uint width, uint height, int pixelBytes)
    {
        Width = width;
        Height = height;
        PixelBytes = pixelBytes;
    }

    internal uint Width { get; }
    internal uint Height { get; }
    internal int PixelBytes { get; }
    internal long RowBytes => (Width * PixelBytes) + 1;
    internal long RawBytes => RowBytes * Height;

    internal static PreviewPngOutcome<PreviewPngShape> Parse(ReadOnlySpan<byte> header, ContentPreviewPolicy policy)
    {
        if (header.Length != 13)
        {
            return PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImageInvalid);
        }

        uint width = BinaryPrimitives.ReadUInt32BigEndian(header);
        uint height = BinaryPrimitives.ReadUInt32BigEndian(header[4..]);
        return width == 0 || height == 0 ? PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImageInvalid) : QualifyExtent(header, policy, width, height);
    }

    private static PreviewPngOutcome<PreviewPngShape> QualifyExtent(ReadOnlySpan<byte> header, ContentPreviewPolicy policy, uint width, uint height)
    {
        return width > policy.Image.MaximumDimension || height > policy.Image.MaximumDimension ? PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImageDimensionLimit) : (ulong)width * height > (ulong)policy.Image.MaximumPixels ? PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImagePixelLimit) : ObserveProfile(header, width, height);
    }

    private static PreviewPngOutcome<PreviewPngShape> ObserveProfile(ReadOnlySpan<byte> header, uint width, uint height)
    {
        return header[8] != 8 || header[9] is not (2 or 6) || header[10] != 0 || header[11] != 0 || header[12] != 0 ? PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImageUnadmitted) : PreviewPngOutcome<PreviewPngShape>.Accepted(new PreviewPngShape(width, height, header[9] == 2 ? 3 : 4));
    }
}
