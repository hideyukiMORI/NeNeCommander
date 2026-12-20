using System;
using System.Runtime.InteropServices;
using System.Threading;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>STA-local publication identity. Only a confirmed submission can be observed again at normal close.</summary>
internal sealed class WindowsClipboardPublisher
{
    private readonly IWindowsClipboardSource _source;
    private FileClipboardPublication _last = FileClipboardPublication.Refused;
    private WindowsClipboardData? _confirmed;

    internal WindowsClipboardPublisher(IWindowsClipboardSource source)
    {
        _source = source;
    }

    internal FileClipboardPublication Submit(
        ReadOnlySpan<FileSystemPath> sources, OperationKind preference, CancellationToken token, CancellationToken stop)
    {
        if (stop.IsCancellationRequested || token.IsCancellationRequested ||
            (preference == OperationKind.Move && !_source.IsIsolatedMoveTrial))
        {
            return FileClipboardPublication.Refused;
        }

        uint format;
        try
        {
            format = _source.RegisterPreference();
        }
        catch (COMException)
        {
            return FileClipboardPublication.Refused;
        }
        FileOperationRequestFailureKind? failure = WindowsClipboardData.Create(
            sources, preference, format, out WindowsClipboardData? data);
        return failure is null && data is not null && !stop.IsCancellationRequested && !token.IsCancellationRequested
            ? SubmitOnce(data)
            : FileClipboardPublication.Refused;
    }

    // OleSetClipboard owns a reference for delayed rendering. Never infer non-delivery from a
    // late error, retry the write, or compensate by clearing or restoring a global clipboard.
    private FileClipboardPublication SubmitOnce(WindowsClipboardData data)
    {
        _confirmed = null;
        _last = FileClipboardPublication.Uncertain;
        try
        {
            if (_source.Publish(data) == 0)
            {
                _last = Observe(data);
                if (_last == FileClipboardPublication.Published)
                {
                    _confirmed = data;
                }
            }
        }
        catch (COMException)
        {
            return FileClipboardPublication.Uncertain;
        }
        return _last;
    }

    // This observation cannot authorize a later flush. Another writer can win even before IsCurrent returns.
    internal FileClipboardPublication ObserveAtClose()
    {
        return _confirmed is null ? _last : Observe(_confirmed);
    }

    private FileClipboardPublication Observe(WindowsClipboardData data)
    {
        try
        {
            return _source.IsCurrent(data) switch
            {
                0 => FileClipboardPublication.Published,
                1 => FileClipboardPublication.Replaced,
                _ => FileClipboardPublication.Uncertain,
            };
        }
        catch (COMException)
        {
            return FileClipboardPublication.Uncertain;
        }
    }
}
