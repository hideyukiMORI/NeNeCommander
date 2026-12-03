using System;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed record PreviewInputBytes
{
    private PreviewInputBytes(ReadOnlyMemory<byte> payload, int observedBytes, ContentPreviewReadEnd end)
    {
        Payload = payload;
        ObservedBytes = observedBytes;
        End = end;
    }

    internal ReadOnlyMemory<byte> Payload { get; }
    internal int ObservedBytes { get; }
    internal ContentPreviewReadEnd End { get; }

    internal static PreviewInputBytes Create(ReadOnlyMemory<byte> payload, int observedBytes, ContentPreviewReadEnd end)
    {
        return new PreviewInputBytes(payload, observedBytes, end);
    }
}
