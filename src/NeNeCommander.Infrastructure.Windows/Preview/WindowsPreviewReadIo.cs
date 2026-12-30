using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class WindowsPreviewReadIo
{
    private readonly Func<SafeFileHandle, Memory<byte>, long, CancellationToken, ValueTask<PreviewIoOutcome<int>>> _read;
    internal WindowsPreviewReadIo(Func<SafeFileHandle, Memory<byte>, long, CancellationToken, ValueTask<PreviewIoOutcome<int>>> read)
    {
        _read = read;
    }

    internal static WindowsPreviewReadIo Native { get; } = new(ReadNativeAsync);

    internal ValueTask<PreviewIoOutcome<int>> ReadAsync(SafeFileHandle handle, Memory<byte> bytes, long offset, CancellationToken cancellationToken)
    {
        return _read(handle, bytes, offset, cancellationToken);
    }

    private static async ValueTask<PreviewIoOutcome<int>> ReadNativeAsync(SafeFileHandle handle, Memory<byte> bytes, long offset, CancellationToken cancellationToken)
    {
        try
        {
            return PreviewIoOutcome<int>.Succeeded(await WindowsTransferContentIo.Native.ReadAsync(handle, bytes, offset, cancellationToken).ConfigureAwait(false));
        }
        catch (OperationCanceledException failure) when (cancellationToken.IsCancellationRequested && failure.CancellationToken == cancellationToken)
        {
            return PreviewIoOutcome<int>.Refused(ContentPreviewReadOutcome.Cancelled());
        }
        catch (UnauthorizedAccessException failure)
        {
            return PreviewIoOutcome<int>.Refused(WindowsPreviewFileBoundary.Normalize(failure.HResult));
        }
        catch (IOException failure)
        {
            return PreviewIoOutcome<int>.Refused(WindowsPreviewFileBoundary.Normalize(failure));
        }
    }
}
