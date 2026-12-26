using System;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class PreviewReadBuffer
{
    private byte[] _payload;
    private readonly byte[] _probe = new byte[1];
    private readonly int _byteLimit;
    private int _observed;
    internal PreviewReadBuffer(long hintedLength, int byteLimit)
    {
        _byteLimit = byteLimit;
        _payload = new byte[(int)Math.Clamp(hintedLength, 0L, byteLimit)];
    }

    internal int Filled { get; private set; }
    internal Memory<byte> NextBuffer => Filled == _payload.Length ? _probe : _payload.AsMemory(Filled, Math.Min(WindowsTransferContentIo.BufferSize, _payload.Length - Filled));

    internal PreviewReadProgress Consume(int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(count);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(count, NextBuffer.Length);
        _observed += count;
        if (count == 0)
        {
            return PreviewReadProgress.Eof;
        }

        if (Filled < _payload.Length)
        {
            Filled += count;
            return PreviewReadProgress.Continue;
        }

        if (Filled == _byteLimit)
        {
            return PreviewReadProgress.ByteCap;
        }

        int expanded = (int)Math.Min(_byteLimit, Math.Max(4096L, (long)Filled * 2));
        Array.Resize(ref _payload, expanded);
        _payload[Filled++] = _probe[0];
        return PreviewReadProgress.Continue;
    }

    internal PreviewInputBytes Finish(PreviewReadProgress end)
    {
        ContentPreviewReadEnd termination = end == PreviewReadProgress.Eof ? ContentPreviewReadEnd.Eof : end == PreviewReadProgress.ByteCap ? ContentPreviewReadEnd.ByteCap : throw new InvalidOperationException("A terminated read is required.");
        return PreviewInputBytes.Create(_payload.AsMemory(0, Filled), _observed, termination);
    }
}
