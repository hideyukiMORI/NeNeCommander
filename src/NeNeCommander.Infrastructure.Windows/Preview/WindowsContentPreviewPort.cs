using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Preview;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Directories;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Preview;
/// <summary>Reads one held Windows local object through the canonical drive/path boundary and the shared bounded content policy.</summary>
public sealed class WindowsContentPreviewPort : IContentPreviewPort
{
    private readonly WindowsDriveBoundary _drive;
    private readonly WindowsLocalIoExecutionBoundary _execution;
    private readonly WindowsPreviewReadIo _io;
    private readonly WindowsPreviewNativeApi _native;
    /// <summary>Composes the existing Windows I/O scheduler, held-path admission and native content decoder.</summary>
    public WindowsContentPreviewPort() : this(new WindowsDriveBoundary(), new WindowsLocalIoExecutionBoundary(), WindowsPreviewReadIo.Native, WindowsPreviewNativeApi.Native)
    {
    }

    internal WindowsContentPreviewPort(WindowsDriveBoundary drive, WindowsLocalIoExecutionBoundary execution, WindowsPreviewReadIo io, WindowsPreviewNativeApi native)
    {
        _drive = drive;
        _execution = execution;
        _io = io;
        _native = native;
    }

    /// <inheritdoc/>
    public async Task<ContentPreviewReadOutcome> ReadAsync(ContentPreviewReadRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return cancellationToken.IsCancellationRequested ? ContentPreviewReadOutcome.Cancelled() : request.Location.Parent is null ? ContentPreviewReadOutcome.NotApplicable(ContentPreviewTargetReason.Root) : await ReadProviderAsync(request, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ContentPreviewReadOutcome> ReadProviderAsync(ContentPreviewReadRequest request, CancellationToken cancellationToken)
    {
        return request.Location is not WindowsLocalPath local ? ContentPreviewReadOutcome.Failed(FileOperationFailureKind.ProviderUnavailable) : await _execution.ExecuteAsync(() => ReadAdmittedAsync(local, request, cancellationToken)).Unwrap().ConfigureAwait(false);
    }

    private async Task<ContentPreviewReadOutcome> ReadAdmittedAsync(WindowsLocalPath path, ContentPreviewReadRequest request, CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            return ContentPreviewReadOutcome.Cancelled();
        }

        WindowsDriveBoundary drive = request.Descendant is null ? _drive : WindowsDescendantAccess.FixedOnly(_drive);
        PreviewIoOutcome<WindowsTransferPathLease> opened = WindowsPreviewFileBoundary.Observe(
            () => WindowsTransferPathLease.Open(path, FileAccess.Read, drive));
        if (opened is PreviewIoRefused<WindowsTransferPathLease> refused)
        {
            return refused.Outcome;
        }

        ContentPreviewReadOutcome? outcome = null;
        bool transferred = false;
        try
        {
            using (WindowsTransferPathLease lease = ((PreviewIoSucceeded<WindowsTransferPathLease>)opened).Value)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return ContentPreviewReadOutcome.Cancelled();
                }

                outcome = await new WindowsHeldPreviewRead(lease, request, _io, _native).ReadAsync(cancellationToken).ConfigureAwait(false);
            }

            if (cancellationToken.IsCancellationRequested)
            {
                return ContentPreviewReadOutcome.Cancelled();
            }

            transferred = true;
            return outcome;
        }
        finally
        {
            if (!transferred && outcome is ContentPreviewReadObserved { Content: ContentPreviewImage image })
            {
                image.Lease.Dispose();
            }
        }
    }
}
