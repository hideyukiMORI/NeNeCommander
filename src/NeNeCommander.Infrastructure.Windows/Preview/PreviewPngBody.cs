using System;
using System.Collections.Generic;
using System.Threading;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class PreviewPngBody
{
    private readonly PreviewPngShape _shape;
    private readonly PreviewPngChunkReader _reader;
    private readonly PreviewPngMetadata _metadata = new();
    private readonly List<ReadOnlyMemory<byte>> _segments = [];
    private PreviewPngBodyPhase _phase = PreviewPngBodyPhase.Metadata;
    internal PreviewPngBody(PreviewPngShape shape, PreviewPngChunkReader reader)
    {
        _shape = shape;
        _reader = reader;
    }

    internal PreviewPngOutcome<PreviewPngShape> Validate(CancellationToken cancellationToken)
    {
        while (_reader.HasMore)
        {
            PreviewPngOutcome<PreviewPngChunk> read = _reader.Read(cancellationToken);
            if (read is PreviewPngCancelled<PreviewPngChunk>)
            {
                return PreviewPngOutcome<PreviewPngShape>.Cancelled;
            }

            if (read is PreviewPngRefused<PreviewPngChunk> refused)
            {
                return PreviewPngOutcome<PreviewPngShape>.Refused(refused.Content);
            }

            PreviewPngOutcome<PreviewPngShape> accepted = Accept(((PreviewPngAccepted<PreviewPngChunk>)read).Value);
            if (accepted is not PreviewPngAccepted<PreviewPngShape>)
            {
                return accepted;
            }
        }

        return _phase == PreviewPngBodyPhase.End ? PreviewPngPixels.Validate(_shape, _segments, cancellationToken) : PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImageInvalid);
    }

    private PreviewPngOutcome<PreviewPngShape> Accept(PreviewPngChunk chunk)
    {
        switch (chunk.Type)
        {
            case PreviewPngChunk.Header:
                return PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImageInvalid);
            case PreviewPngChunk.Data:
                _phase = PreviewPngBodyPhase.Data;
                _segments.Add(chunk.Body);
                return PreviewPngOutcome<PreviewPngShape>.Accepted(_shape);
            case PreviewPngChunk.End:
                if (_phase != PreviewPngBodyPhase.Data || !chunk.Body.IsEmpty || chunk.RemainingBytes != 0)
                {
                    return PreviewPngOutcome<PreviewPngShape>.Refused(ContentPreviewContent.ImageInvalid);
                }

                _phase = PreviewPngBodyPhase.End;
                return PreviewPngOutcome<PreviewPngShape>.Accepted(_shape);
            default:
                return _metadata.Validate(chunk, _phase, _shape);
        }
    }
}
