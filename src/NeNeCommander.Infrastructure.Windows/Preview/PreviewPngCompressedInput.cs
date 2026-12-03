using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace NeNeCommander.Infrastructure.Windows.Preview;
// Keep the final four compressed bytes singly supplied so runtime buffering cannot hide a suffix.
internal sealed class PreviewPngCompressedInput : Stream
{
    private readonly IReadOnlyList<ReadOnlyMemory<byte>> _segments;
    private readonly CancellationToken _cancellation;
    private int _segment, _offset, _remaining;
    internal PreviewPngCompressedInput(IReadOnlyList<ReadOnlyMemory<byte>> segments, CancellationToken cancellation)
    {
        _segments = segments;
        _cancellation = cancellation;
        foreach (ReadOnlyMemory<byte> value in segments)
        {
            _remaining = checked(_remaining + value.Length);
        }
    }

    private void Advance()
    {
        while (_segment < _segments.Count && _offset == _segments[_segment].Length)
        {
            _segment++;
            _offset = 0;
        }
    }

    internal bool Exhausted
    {
        get
        {
            Advance();
            return _segment == _segments.Count;
        }
    }

    public override int Read(Span<byte> destination)
    {
        _cancellation.ThrowIfCancellationRequested();
        if (destination.IsEmpty)
        {
            return 0;
        }

        if (Exhausted)
        {
            throw new InvalidDataException("Incomplete zlib stream requested more source bytes.");
        }

        int allowed = _remaining > 4 ? _remaining - 4 : 1;
        int count = Math.Min(destination.Length, Math.Min(_segments[_segment].Length - _offset, allowed));
        _segments[_segment].Span.Slice(_offset, count).CopyTo(destination);
        _offset += count;
        _remaining -= count;
        return count;
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        return Read(buffer.AsSpan(offset, count));
    }

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

    public override void Flush()
    {
        throw new NotSupportedException();
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        throw new NotSupportedException();
    }

    public override void SetLength(long value)
    {
        throw new NotSupportedException();
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        throw new NotSupportedException();
    }
}
