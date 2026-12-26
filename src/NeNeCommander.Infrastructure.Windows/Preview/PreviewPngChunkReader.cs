using System;
using System.Buffers.Binary;
using System.Threading;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class PreviewPngChunkReader
{
    private readonly byte[] _owned;
    private readonly int _maximumChunks;
    private int _offset = 8;
    private int _chunks;
    internal PreviewPngChunkReader(byte[] owned, int maximumChunks)
    {
        _owned = owned;
        _maximumChunks = maximumChunks;
    }

    internal bool HasMore => _offset < _owned.Length;

    internal PreviewPngOutcome<PreviewPngChunk> Read(CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return PreviewPngOutcome<PreviewPngChunk>.Cancelled;
        }

        if (++_chunks > _maximumChunks)
        {
            return PreviewPngOutcome<PreviewPngChunk>.Refused(ContentPreviewContent.ImageChunkLimit);
        }

        if (_owned.Length - _offset < 12)
        {
            return PreviewPngOutcome<PreviewPngChunk>.Refused(ContentPreviewContent.ImageInvalid);
        }

        uint length = BinaryPrimitives.ReadUInt32BigEndian(_owned.AsSpan(_offset, 4));
        if (length > int.MaxValue || length > _owned.Length - _offset - 12)
        {
            return PreviewPngOutcome<PreviewPngChunk>.Refused(ContentPreviewContent.ImageInvalid);
        }

        int count = (int)length;
        PreviewPngOutcome<uint> crc = PreviewPngCrc.Calculate(_owned.AsSpan(_offset + 4, count + 4), cancellationToken);
        if (crc is PreviewPngCancelled<uint>)
        {
            return PreviewPngOutcome<PreviewPngChunk>.Cancelled;
        }

        if (((PreviewPngAccepted<uint>)crc).Value != BinaryPrimitives.ReadUInt32BigEndian(_owned.AsSpan(_offset + 8 + count, 4)))
        {
            return PreviewPngOutcome<PreviewPngChunk>.Refused(ContentPreviewContent.ImageInvalid);
        }

        uint type = BinaryPrimitives.ReadUInt32BigEndian(_owned.AsSpan(_offset + 4, 4));
        PreviewPngChunk chunk = PreviewPngChunk.Create(type, _owned.AsMemory(_offset + 8, count), _owned.Length - _offset - count - 12);
        _offset += count + 12;
        return PreviewPngOutcome<PreviewPngChunk>.Accepted(chunk);
    }
}
