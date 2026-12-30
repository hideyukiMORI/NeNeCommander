using System;
using System.Threading;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal static class PreviewPngValidator
{
    private static ReadOnlySpan<byte> Signature => [137, 80, 78, 71, 13, 10, 26, 10];

    internal static PreviewPngOutcome<PreviewPngShape> Inspect(byte[] owned, ContentPreviewPolicy policy, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return PreviewPngOutcome<PreviewPngShape>.Cancelled;
        }

        if (owned.Length > policy.MaximumInputBytes)
        {
            return PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImageInputLimit);
        }

        if (owned.Length < 8 || !owned.AsSpan(0, 8).SequenceEqual(Signature))
        {
            return PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImageInvalid);
        }

        PreviewPngChunkReader reader = new(owned, policy.Image.MaximumChunks);
        PreviewPngOutcome<PreviewPngChunk> first = reader.Read(cancellationToken);
        if (first is PreviewPngCancelled<PreviewPngChunk>)
        {
            return PreviewPngOutcome<PreviewPngShape>.Cancelled;
        }

        if (first is PreviewPngRefused<PreviewPngChunk> refused)
        {
            return PreviewPngOutcome<PreviewPngShape>.Refused(refused.Content);
        }

        PreviewPngChunk header = ((PreviewPngAccepted<PreviewPngChunk>)first).Value;
        if (header.Type != PreviewPngChunk.Header)
        {
            return RefuseFirstChunk(header.Type);
        }

        PreviewPngOutcome<PreviewPngShape> shape = PreviewPngShape.Parse(header.Body.Span, policy);
        return shape is PreviewPngAccepted<PreviewPngShape> accepted ? new PreviewPngBody(accepted.Value, reader).Validate(cancellationToken) : shape;
    }

    private static PreviewPngOutcome<PreviewPngShape> RefuseFirstChunk(uint type)
    {
        ContentPreviewContent reason = type is PreviewPngChunk.Data or PreviewPngChunk.End || PreviewPngMetadata.IsKnown(type) ? ContentPreviewContent.ImageInvalid : ContentPreviewContent.ImageUnadmitted;
        return PreviewPngOutcome<PreviewPngShape>.Refused(reason);
    }
}
