using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class PreviewPngMetadata
{
    private const uint Palette = 0x504c5445, Srgb = 0x73524742, Gamma = 0x67414d41, Chroma = 0x6348524d, Bits = 0x73424954, Density = 0x70485973;
    private readonly HashSet<uint> _seen = [];
    internal static bool IsKnown(uint type)
    {
        return type is Palette or Srgb or Gamma or Chroma or Bits or Density;
    }

    internal PreviewPngOutcome<PreviewPngShape> Validate(PreviewPngChunk chunk, PreviewPngBodyPhase phase, PreviewPngShape shape)
    {
        return !IsKnown(chunk.Type) ? Refused(ContentPreviewContent.ImageUnadmitted) : ValidatePosition(chunk, phase, shape);
    }

    private PreviewPngOutcome<PreviewPngShape> ValidatePosition(PreviewPngChunk chunk, PreviewPngBodyPhase phase, PreviewPngShape shape)
    {
        return phase != PreviewPngBodyPhase.Metadata || !_seen.Add(chunk.Type)
            ? Refused(ContentPreviewContent.ImageInvalid)
            : chunk.Type is Srgb or Gamma or Chroma or Bits && _seen.Contains(Palette)
            ? Refused(ContentPreviewContent.ImageInvalid)
            : ValidateBody(chunk, shape);
    }

    private static PreviewPngOutcome<PreviewPngShape> ValidateBody(PreviewPngChunk chunk, PreviewPngShape shape)
    {
        ReadOnlySpan<byte> body = chunk.Body.Span;
        return chunk.Type switch
        {
            Palette => body.Length is >= 3 and <= 768 && body.Length % 3 == 0 ? PreviewPngOutcome<PreviewPngShape>.Accepted(shape) : Refused(ContentPreviewContent.ImageInvalid),
            Srgb => body.Length == 1 && body[0] <= 3 ? PreviewPngOutcome<PreviewPngShape>.Accepted(shape) : Refused(ContentPreviewContent.ImageInvalid),
            Gamma => ValidateGamma(body, shape),
            Chroma => ValidateChroma(body, shape),
            Bits => ValidateBits(body, shape),
            Density => ValidateDensity(body, shape),
            _ => throw new InvalidOperationException("A known metadata chunk is required."),
        };
    }

    private static PreviewPngOutcome<PreviewPngShape> ValidateGamma(ReadOnlySpan<byte> body, PreviewPngShape shape)
    {
        if (body.Length != 4)
        {
            return Refused(ContentPreviewContent.ImageInvalid);
        }

        uint value = BinaryPrimitives.ReadUInt32BigEndian(body);
        return value > int.MaxValue ? Refused(ContentPreviewContent.ImageInvalid) : value == 45455 ? PreviewPngOutcome<PreviewPngShape>.Accepted(shape) : Refused(ContentPreviewContent.ImageUnadmitted);
    }

    private static PreviewPngOutcome<PreviewPngShape> ValidateChroma(ReadOnlySpan<byte> body, PreviewPngShape shape)
    {
        if (body.Length != 32)
        {
            return Refused(ContentPreviewContent.ImageInvalid);
        }

        ReadOnlySpan<uint> standard = [31270, 32900, 64000, 33000, 30000, 60000, 15000, 6000];
        bool matches = true;
        for (int index = 0; index < standard.Length; index++)
        {
            uint value = BinaryPrimitives.ReadUInt32BigEndian(body[(index * 4)..]);
            if (value > int.MaxValue)
            {
                return Refused(ContentPreviewContent.ImageInvalid);
            }

            matches &= value == standard[index];
        }

        return matches ? PreviewPngOutcome<PreviewPngShape>.Accepted(shape) : Refused(ContentPreviewContent.ImageUnadmitted);
    }

    private static PreviewPngOutcome<PreviewPngShape> ValidateBits(ReadOnlySpan<byte> body, PreviewPngShape shape)
    {
        if (body.Length != shape.PixelBytes)
        {
            return Refused(ContentPreviewContent.ImageInvalid);
        }

        foreach (byte value in body)
        {
            if (value is < 1 or > 8)
            {
                return Refused(ContentPreviewContent.ImageInvalid);
            }
        }

        return PreviewPngOutcome<PreviewPngShape>.Accepted(shape);
    }

    private static PreviewPngOutcome<PreviewPngShape> ValidateDensity(ReadOnlySpan<byte> body, PreviewPngShape shape)
    {
        if (body.Length != 9)
        {
            return Refused(ContentPreviewContent.ImageInvalid);
        }

        uint x = BinaryPrimitives.ReadUInt32BigEndian(body), y = BinaryPrimitives.ReadUInt32BigEndian(body[4..]);
        return x > int.MaxValue || y > int.MaxValue || body[8] > 1 ? Refused(ContentPreviewContent.ImageInvalid) : x > 0 && x == y ? PreviewPngOutcome<PreviewPngShape>.Accepted(shape) : Refused(ContentPreviewContent.ImageUnadmitted);
    }

    private static PreviewPngOutcome<PreviewPngShape> Refused(ContentPreviewContent content)
    {
        return PreviewPngOutcome<PreviewPngShape>.Refused(content);
    }
}
