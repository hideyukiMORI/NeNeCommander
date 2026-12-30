using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal sealed class WindowsPreviewByteReader
{
    private readonly WindowsPreviewReadIo _io;
    internal WindowsPreviewByteReader(WindowsPreviewReadIo io)
    {
        _io = io;
    }

    internal async Task<PreviewIoOutcome<PreviewInputBytes>> ReadAsync(SafeFileHandle handle, long hintedLength, int byteLimit, CancellationToken cancellationToken)
    {
        PreviewReadBuffer buffer = new(hintedLength, byteLimit);
        while (true)
        {
            PreviewIoOutcome<int> read = await _io.ReadAsync(handle, buffer.NextBuffer, buffer.Filled, cancellationToken).ConfigureAwait(false);
            if (read is PreviewIoRefused<int> refused)
            {
                return PreviewIoOutcome<PreviewInputBytes>.Refused(refused.Outcome);
            }

            PreviewReadProgress progress = buffer.Consume(((PreviewIoSucceeded<int>)read).Value);
            if (progress != PreviewReadProgress.Continue)
            {
                return PreviewIoOutcome<PreviewInputBytes>.Succeeded(buffer.Finish(progress));
            }
        }
    }
}
