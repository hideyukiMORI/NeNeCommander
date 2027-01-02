using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class WindowsHeldPreviewRead
{
    private readonly WindowsTransferPathLease _lease;
    private readonly ContentPreviewReadRequest _request;
    private readonly WindowsPreviewByteReader _reader;
    private readonly PreviewContentDecoder _decoder;
    internal WindowsHeldPreviewRead(WindowsTransferPathLease lease, ContentPreviewReadRequest request, WindowsPreviewReadIo io, WindowsPreviewNativeApi native)
    {
        _lease = lease;
        _request = request;
        _reader = new WindowsPreviewByteReader(io);
        _decoder = new PreviewContentDecoder(native);
    }

    internal async Task<ContentPreviewReadOutcome> ReadAsync(CancellationToken cancellationToken)
    {
        // Check the actual handle and its held chain before any bytes reach the reader.
        if (_request.Descendant is { } entry &&
            (_lease.Baseline.ObjectIdentity != entry.Identity || !_lease.ContainsAncestor(entry.Root, entry.RootIdentity)))
        {
            return ContentPreviewReadOutcome.Failed(FileOperationFailureKind.IdentityChanged);
        }
        PreviewIoOutcome<WindowsLocalHandleFacts> observed = WindowsPreviewFileBoundary.Observe(() => WindowsFileIdentifier.ReadLocalFacts(_lease.Handle));
        if (observed is PreviewIoRefused<WindowsLocalHandleFacts> refused)
        {
            return refused.Outcome;
        }

        WindowsLocalHandleFacts before = ((PreviewIoSucceeded<WindowsLocalHandleFacts>)observed).Value;
        PreviewIoOutcome<PreviewInputBytes> read = await _reader.ReadAsync(_lease.Handle, before.Standard.EndOfFile, _request.Policy.MaximumInputBytes, cancellationToken).ConfigureAwait(false);
        if (read is PreviewIoRefused<PreviewInputBytes> readRefused)
        {
            return readRefused.Outcome;
        }

        PreviewInputBytes input = ((PreviewIoSucceeded<PreviewInputBytes>)read).Value;
        PreviewDecodeOutcome decoded = await _decoder.DecodeAsync(input.Payload, input.End, _request.Policy, cancellationToken).ConfigureAwait(false);
        if (decoded is PreviewDecodeCancelled)
        {
            return ContentPreviewReadOutcome.Cancelled();
        }

        ContentPreviewContent content = ((PreviewDecodeCompleted)decoded).Content;
        bool transferred = false;
        try
        {
            ContentPreviewReadOutcome outcome = Revalidate(before, input, content, cancellationToken);
            transferred = outcome is ContentPreviewReadObserved;
            return outcome;
        }
        finally
        {
            if (!transferred && content is ContentPreviewImage image)
            {
                image.Lease.Dispose();
            }
        }
    }

    private ContentPreviewReadOutcome Revalidate(WindowsLocalHandleFacts before, PreviewInputBytes input, ContentPreviewContent content, CancellationToken cancellationToken)
    {
        PreviewIoOutcome<WindowsLocalHandleFacts> observed = WindowsPreviewFileBoundary.Observe(() => WindowsFileIdentifier.ReadLocalFacts(_lease.Handle));
        if (observed is PreviewIoRefused<WindowsLocalHandleFacts> refused)
        {
            return refused.Outcome;
        }

        if (before != ((PreviewIoSucceeded<WindowsLocalHandleFacts>)observed).Value)
        {
            return ContentPreviewReadOutcome.Failed(FileOperationFailureKind.IdentityChanged);
        }

        PreviewIoOutcome<WindowsTransferPathLease> revalidated = WindowsPreviewFileBoundary.Observe(() =>
        {
            _lease.Revalidate();
            return _lease;
        });
        if (revalidated is PreviewIoRefused<WindowsTransferPathLease> changed)
        {
            return changed.Outcome;
        }

        if (cancellationToken.IsCancellationRequested)
        {
            return ContentPreviewReadOutcome.Cancelled();
        }

        ContentPreviewObservationCreation creation = ContentPreviewObservation.Create(_request, input.Payload.Length, input.ObservedBytes, input.End);
        if (creation is not ContentPreviewObservationAccepted accepted)
        {
            throw new InvalidOperationException("Owned read counts violate the request.");
        }

        ContentPreviewReadOutcome outcome = ContentPreviewReadOutcome.Observed(accepted.Observation, content);
        return cancellationToken.IsCancellationRequested ? ContentPreviewReadOutcome.Cancelled() : outcome;
    }
}
