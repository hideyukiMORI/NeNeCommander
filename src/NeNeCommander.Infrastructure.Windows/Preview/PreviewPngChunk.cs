using System;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed record PreviewPngChunk
{
    internal const uint Header = 0x49484452;
    internal const uint Data = 0x49444154;
    internal const uint End = 0x49454e44;
    private PreviewPngChunk(uint type, ReadOnlyMemory<byte> body, int remainingBytes)
    {
        Type = type;
        Body = body;
        RemainingBytes = remainingBytes;
    }

    internal uint Type { get; }
    internal ReadOnlyMemory<byte> Body { get; }
    internal int RemainingBytes { get; }

    internal static PreviewPngChunk Create(uint type, ReadOnlyMemory<byte> body, int remainingBytes)
    {
        return new PreviewPngChunk(type, body, remainingBytes);
    }
}
