using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

// Deliberately deliver late results after cancellation, but never strand a test on a missing signal.
internal sealed class ScriptedPasteOffer : IFileClipboardPort
{
    private readonly TaskCompletionSource<FileOperationRequestCreation> _received = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource<PasteNotification> _reported = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _called = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _released = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _disposing = new(TaskCreationOptions.RunContinuationsAsynchronously);

    private readonly TaskCompletionSource<FileClipboardPublication> _publication = new(TaskCreationOptions.RunContinuationsAsynchronously);

    internal FileCutOrigin? Origin { get; set; }
    internal int Publications { get; private set; }
    internal IReadOnlyList<FileSystemPath> Sources { get; private set; } = [];
    internal OperationKind? Preference { get; private set; }
    internal CancellationToken PublicationToken { get; private set; }

    public Task<FileClipboardPublication> PublishAsync(
        IReadOnlyList<FileSystemPath> sources, OperationKind preference, CancellationToken cancellationToken, FileCutOrigin? cutOrigin = null)
    {
        Publications++;
        Origin = cutOrigin;
        Sources = sources;
        Preference = preference;
        PublicationToken = cancellationToken;
        return _publication.Task.WaitAsync(TimeSpan.FromSeconds(15), CancellationToken.None);
    }

    internal void CompletePublication(FileClipboardPublication result)
    {
        _publication.SetResult(result);
    }

    internal void CancelPublication()
    {
        _publication.SetCanceled();
    }

    internal int Acquisitions { get; private set; }
    internal int Notifications { get; private set; }
    internal int Disposals { get; private set; }
    internal Action? DuringRelease { get; init; }
    internal Task Called => _called.Task;
    internal Task Disposing => _disposing.Task;

    public async Task<IFilePasteOffer> AcquireAsync(FileSystemPath destination, CancellationToken cancellationToken)
    {
        Acquisitions++;
        return new Lease(this, await _received.Task.WaitAsync(TimeSpan.FromSeconds(15), CancellationToken.None));
    }

    internal void Supply(FileOperationRequestCreation request)
    {
        _received.SetResult(request);
    }

    internal void Report(PasteNotification result)
    {
        _reported.SetResult(result);
    }

    internal void CancelNotification()
    {
        _reported.SetCanceled();
    }

    internal void FaultNotification(Exception? fault = null)
    {
        _reported.SetException(fault ?? new InvalidOperationException("Advisory transport fault."));
    }

    internal void FaultRelease(Exception? fault = null)
    {
        _released.SetException(fault ?? new InvalidOperationException("Release failed."));
    }

    internal void Release()
    {
        _released.SetResult();
    }

    private sealed class Lease : IFilePasteOffer
    {
        private readonly ScriptedPasteOffer _port;

        internal Lease(ScriptedPasteOffer port, FileOperationRequestCreation creation)
        {
            _port = port;
            Creation = creation;
            CutOrigin = port.Origin;
        }

        public FileCutOrigin? CutOrigin { get; }
        public FileOperationRequestCreation Creation { get; }

        public Task<PasteNotification> NotifyAsync(CancellationToken cancellationToken)
        {
            _port.Notifications++;
            _ = _port._called.TrySetResult();
            return _port._reported.Task.WaitAsync(TimeSpan.FromSeconds(15), CancellationToken.None);
        }

        public ValueTask DisposeAsync()
        {
            _port.Disposals++;
            _port.DuringRelease?.Invoke();
            _ = _port._disposing.TrySetResult();
            return new ValueTask(_port._released.Task.WaitAsync(TimeSpan.FromSeconds(15), CancellationToken.None));
        }
    }
}
