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
    private readonly CancellationToken _stop;
    private FileCutOrigin? _origin;
    private uint _cutSequence;
    private LocalCut? _localCut;
    private FileClipboardPublication _last = FileClipboardPublication.Refused;
    private WindowsClipboardData? _confirmed;
    private WindowsClipboardCopyRendering? _copy;

    internal WindowsClipboardPublisher(IWindowsClipboardSource source, CancellationToken stop)
    {
        _source = source;
        _stop = stop;
    }

    internal FileClipboardPublication Submit(
        ReadOnlySpan<FileSystemPath> sources, OperationKind preference, FileCutOrigin? origin, CancellationToken token)
    {
        _localCut = null;
        _origin = null;
        if (_stop.IsCancellationRequested || token.IsCancellationRequested)
        {
            return FileClipboardPublication.Refused;
        }

        uint format;
        try
        {
            if (preference == OperationKind.Move && !_source.IsIsolatedMoveTrial)
            {
                return origin is null ? FileClipboardPublication.Refused : SubmitLocal(sources, origin, token);
            }
            format = _source.RegisterPreference();
        }
        catch (COMException)
        {
            return FileClipboardPublication.Refused;
        }
        FileOperationRequestFailureKind? failure = WindowsClipboardData.Create(
            sources, preference, format, out WindowsClipboardData? data);
        return failure is null && data is not null && !_stop.IsCancellationRequested && !token.IsCancellationRequested
            ? SubmitOnce(data, origin, preference, format)
            : FileClipboardPublication.Refused;
    }

    private FileClipboardPublication SubmitLocal(ReadOnlySpan<FileSystemPath> sources, FileCutOrigin origin, CancellationToken token)
    {
        if (!WindowsFileDrop.CanPublishLocally(sources))
        {
            return FileClipboardPublication.Refused;
        }
        uint preference = _source.RegisterPreference();
        if (preference is < 0xC000 or > ushort.MaxValue || token.IsCancellationRequested || _stop.IsCancellationRequested)
        {
            return FileClipboardPublication.Refused;
        }
        WindowsClipboardData? marker = WindowsClipboardData.LocalMarker(_source.RegisterLocalCut(), preference);
        if (marker is null || token.IsCancellationRequested || _stop.IsCancellationRequested)
        {
            return FileClipboardPublication.Refused;
        }
        FileClipboardPublication result = SubmitOnce(marker, null, OperationKind.Move, preference);
        if (result == FileClipboardPublication.Published && !token.IsCancellationRequested && !_stop.IsCancellationRequested)
        {
            _localCut = new LocalCut(sources, origin, marker, _cutSequence);
        }
        return result;
    }

    // Consume before observing ownership. A replacement may be read independently as a normal Copy.
    internal FileOperationRequestCreation? TakeLocal(FileSystemPath destination, out FileCutOrigin? origin)
    {
        origin = null;
        if (_localCut is not { } cut)
        {
            return null;
        }
        _localCut = null;
        FileClipboardPublication owner = ObserveStableOwner(cut.Marker, out uint sequence);
        if (owner == FileClipboardPublication.Replaced)
        {
            return null;
        }
        if (owner != FileClipboardPublication.Published || sequence != cut.Sequence)
        {
            return FilePasteRequest.CutNotRetained;
        }
        origin = cut.Origin;
        return cut.CreateRequest(destination);
    }

    // OleSetClipboard owns a reference for delayed rendering. Never infer non-delivery from a
    // late error, retry the write, or compensate by clearing or restoring a global clipboard.
    private FileClipboardPublication SubmitOnce(
        WindowsClipboardData data, FileCutOrigin? origin, OperationKind preference, uint format)
    {
        _confirmed = null;
        _copy = null;
        _origin = null;
        _last = FileClipboardPublication.Uncertain;
        try
        {
            if (_source.Publish(data) == 0)
            {
                _last = ObserveStableOwner(data, out uint sequence);
                if (_last == FileClipboardPublication.Published)
                {
                    _copy = preference == OperationKind.Copy && _source is IWindowsClipboardRenderSource source
                        ? new WindowsClipboardCopyRendering(source, sequence, format) : null;
                    _confirmed = data;
                    _origin = origin;
                    _cutSequence = sequence;
                }
            }
        }
        catch (COMException)
        {
            _last = FileClipboardPublication.Uncertain;
        }
        return _last;
    }

    // Require the actual managed exporter behind this acquired COM wrapper. An OLE proxy, matching
    // filenames or a later owner check alone cannot identify a publication. Never export the origin.
    // Even the same exporter can be republished. Consume the origin before checking for a changed sequence.
    internal FileCutOrigin? ResolveCut(INativeWindowsFileOffer acquired, uint sequence)
    {
        FileCutOrigin? origin = _origin;
        _origin = null;
        if (origin is null || sequence != _cutSequence || _confirmed is null ||
            !ComWrappers.TryGetComInstance(acquired, out IntPtr pointer))
        {
            return null;
        }
        try
        {
            return ComWrappers.TryGetObject(pointer, out object? exporter) && ReferenceEquals(exporter, _confirmed) &&
                Observe(_confirmed) == FileClipboardPublication.Published ? origin : null;
        }
        finally
        {
            _ = Marshal.Release(pointer);
        }
    }

    // This observation cannot authorize a later flush. Another writer can win even before IsCurrent returns.
    internal FileClipboardPublication ObserveAtClose()
    {
        if (_confirmed is null)
        {
            return _last;
        }
        FileClipboardPublication observed = ObserveStableOwner(_confirmed, out uint sequence);
        return observed == FileClipboardPublication.Published && _copy is not null && !_copy.TryRender(sequence)
            ? FileClipboardPublication.Uncertain : observed;
    }

    private FileClipboardPublication ObserveStableOwner(WindowsClipboardData data, out uint before)
    {
        before = 0;
        try
        {
            before = _source.ReadSequence();
            if (before == 0)
            {
                return FileClipboardPublication.Uncertain;
            }
            FileClipboardPublication observed = Observe(data);
            // A change vetoes a positive observation. Equality cannot guarantee persistence or authorize a flush.
            return observed == FileClipboardPublication.Published && _source.ReadSequence() != before
                ? FileClipboardPublication.Uncertain : observed;
        }
        catch (COMException)
        {
            return FileClipboardPublication.Uncertain;
        }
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

    private sealed class LocalCut
    {
        private readonly FileSystemPath[] _sources;

        internal LocalCut(ReadOnlySpan<FileSystemPath> sources, FileCutOrigin origin, WindowsClipboardData marker, uint sequence)
        {
            _sources = sources.ToArray();
            Origin = origin;
            Marker = marker;
            Sequence = sequence;
        }

        internal FileCutOrigin Origin { get; }
        internal WindowsClipboardData Marker { get; }
        internal uint Sequence { get; }

        internal FileOperationRequestCreation CreateRequest(FileSystemPath destination)
        {
            return MoveRequest.Create(_sources, destination);
        }
    }
}
