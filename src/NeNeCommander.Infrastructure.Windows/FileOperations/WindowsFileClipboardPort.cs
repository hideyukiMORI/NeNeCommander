using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>One OLE apartment and one admitted clipboard operation. Never queue a competing clipboard operation.</summary>
public sealed class WindowsFileClipboardPort : IFileClipboardPort, IAsyncDisposable
{
    private readonly Lock _gate = new();
    private readonly AutoResetEvent _wake;
    private readonly CancellationTokenSource _stop;
    private readonly IWindowsClipboardSource _source;
    private readonly WindowsFileDropReader _reader = new(new WindowsFileDropMedium());
    private readonly Action<AutoResetEvent> _pump;
    private readonly Task _lifetime;
    private Attempt? _active;
    private bool _closing;

    /// <summary>Starts the owning OLE apartment for the application's first admitted file clipboard command.</summary>
    public WindowsFileClipboardPort()
        : this(new WindowsClipboardSource())
    {
    }

    internal WindowsFileClipboardPort(IWindowsClipboardSource source)
        : this(source, WindowsClipboardApartment.PumpOnce)
    {
    }

    internal WindowsFileClipboardPort(IWindowsClipboardSource source, Action<AutoResetEvent> pump)
        : this(source, pump, WindowsClipboardApartment.StartAsync)
    {
    }

    // A synchronous throw means no worker started. After launch the task owns every failure.
    internal WindowsFileClipboardPort(IWindowsClipboardSource source, Action<AutoResetEvent> pump, Func<Action, Task> start)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(pump);
        ArgumentNullException.ThrowIfNull(source);
        _pump = pump;
        _source = source;
        Task worker;
        _wake = new(false);
        try
        {
            _stop = new();
            worker = start(Run);
        }
        catch
        {
            // No worker owns these signals until the starter returns its lifetime.
            _wake.Dispose();
            _stop?.Dispose();
            throw;
        }
        _lifetime = ObserveAsync(worker);
    }

    // The last submitted offer, observed after drain. Never report ownership from a faulted or still-running STA.
    internal FileClipboardPublication ExitPublication
    {
        get => _lifetime.IsCompletedSuccessfully ? field : FileClipboardPublication.Uncertain;
        private set;
    } = FileClipboardPublication.Uncertain;

    /// <inheritdoc />
    public Task<FileClipboardPublication> PublishAsync(
        IReadOnlyList<FileSystemPath> sources, OperationKind preference, CancellationToken cancellationToken, FileCutOrigin? cutOrigin = null)
    {
        ArgumentNullException.ThrowIfNull(sources);
        ArgumentNullException.ThrowIfNull(preference);
        int count = sources.Count;
        if (count is < 1 or > FilePasteRequest.MaximumItems || cancellationToken.IsCancellationRequested ||
            (cutOrigin is not null && preference != OperationKind.Move))
        {
            return Task.FromResult(FileClipboardPublication.Refused);
        }

        // No caller-controlled list access under the admission lock or on the OLE apartment.
        FileSystemPath[] snapshot = new FileSystemPath[count];
        for (int index = 0; index < count; index++)
        {
            snapshot[index] = sources[index];
        }
        Publication current = new(snapshot, preference, cutOrigin, cancellationToken);
        return Admit(current) ? current.Ready.Task : Task.FromResult(FileClipboardPublication.Refused);
    }

    /// <inheritdoc />
    public Task<IFilePasteOffer> AcquireAsync(FileSystemPath destination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(destination);
        return DeliverAsync(new Acquisition(destination, cancellationToken));
    }

    private bool Admit(Attempt current)
    {
        lock (_gate)
        {
            if (_closing || _active is not null || current.Token.IsCancellationRequested)
            {
                return false;
            }
            _active = current;
            _ = _wake.Set();
            return true;
        }
    }

    private async Task<IFilePasteOffer> DeliverAsync(Acquisition current)
    {
        if (!Admit(current))
        {
            return WindowsFilePasteOffer.Refusal;
        }
        FileOperationRequestCreation creation = await current.Ready.Task.ConfigureAwait(false);
        return new WindowsFilePasteOffer(creation, current.CutOrigin, token => NotifyAsync(current, token), () => ReleaseAsync(current));
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        lock (_gate)
        {
            if (!_closing)
            {
                _closing = true;
                // Only the STA observes this private token. A delivered offer still belongs to the session.
                _stop.Cancel();
                _ = _wake.Set();
            }
        }
        try
        {
            await _lifetime.ConfigureAwait(false);
        }
        finally
        {
            lock (_gate)
            {
                _wake.Dispose();
                _stop.Dispose();
            }
        }
    }

    private async Task ObserveAsync(Task worker)
    {
        try
        {
            await worker.ConfigureAwait(false);
        }
        finally
        {
            lock (_gate)
            {
                _closing = true;
                if (_active is { } active && worker.Exception is { } fault)
                {
                    active.Fail(fault);
                }
                _active = null;
            }
        }
    }

    private void Run()
    {
        WindowsClipboardPublisher publisher = new(_source, _stop.Token);
        while (Next() is { } current)
        {
            if (current is Publication publication)
            {
                FileClipboardPublication result = publication.Submit(publisher);
                lock (_gate)
                {
                    _active = null;
                    publication.Ready.SetResult(result);
                }
            }
            else
            {
                CompleteAcquisition((Acquisition)current, publisher);
            }
        }
        ExitPublication = publisher.ObserveAtClose();
    }

    private void CompleteAcquisition(Acquisition current, WindowsClipboardPublisher publisher)
    {
        FileOperationRequestCreation result = AcquireOnApartment(current, publisher);
        lock (_gate)
        {
            _active = null;
            _ = current.Notified?.TrySetResult(PasteNotification.Refused);
            current.Released.SetResult();
            _ = current.Ready.TrySetResult(result);
        }
    }

    private Attempt? Next()
    {
        while (true)
        {
            lock (_gate)
            {
                if (_active is not null || _closing)
                {
                    return _active;
                }
            }
            _pump(_wake);
        }
    }

    private FileOperationRequestCreation AcquireOnApartment(Acquisition current, WindowsClipboardPublisher publisher)
    {
        using CancellationTokenSource linked = CancellationTokenSource.CreateLinkedTokenSource(current.Token, _stop.Token);
        try
        {
            linked.Token.ThrowIfCancellationRequested();
            FileOperationRequestCreation? local = publisher.TakeLocal(current.Destination, out FileCutOrigin? origin);
            linked.Token.ThrowIfCancellationRequested();
            if (local is not null)
            {
                if (local is FileOperationRequestAccepted accepted)
                {
                    current.CutOrigin = origin;
                    Retain(current, accepted, null, linked.Token);
                }
                return local;
            }
            uint format = _source.RegisterPreference();
            if (format is < 0xC000 or > ushort.MaxValue)
            {
                return FilePasteRequest.InvalidOffer;
            }
            linked.Token.ThrowIfCancellationRequested();
            return ReadAndRetain(current, (ushort)format, publisher, linked.Token);
        }
        catch (OperationCanceledException) when (linked.IsCancellationRequested && !current.Ready.Task.IsCompleted)
        {
            return FilePasteRequest.InvalidOffer;
        }
        catch (COMException error) when (!current.Ready.Task.IsCompleted)
        {
            return WindowsFileDropMedium.RejectRead(error.HResult);
        }
    }

    private FileOperationRequestCreation ReadAndRetain(
        Acquisition current, ushort format, WindowsClipboardPublisher publisher, CancellationToken cancellationToken)
    {
        // A retained OLE wrapper may consult a changing clipboard for separate formats.
        // A stable sample cannot prove identity. Reject a changed or unavailable sample without retry.
        uint sequence = _source.ReadSequence();
        if (sequence == 0)
        {
            return FilePasteRequest.InvalidOffer;
        }
        cancellationToken.ThrowIfCancellationRequested();
        int status = _source.Acquire(out INativeWindowsFileOffer? data);
        try
        {
            if (status != 0 || data is null)
            {
                return WindowsFileDropMedium.RejectRead(status);
            }
            if (CheckSequence(sequence) is { } acquisitionFailure)
            {
                return acquisitionFailure;
            }
            FileOperationRequestCreation creation = _reader.Read(data, format, current.Destination, cancellationToken);
            if (creation is not FileOperationRequestAccepted accepted)
            {
                return creation;
            }
            // Keep the decoded intent exact. Refuse an unbound Move before handing a request to the session.
            if (accepted.Request is MoveRequest && !_source.IsIsolatedMoveTrial)
            {
                return FilePasteRequest.ExternalMoveUnsupported;
            }
            current.CutOrigin = accepted.Request is MoveRequest ? publisher.ResolveCut(data, sequence) : null;
            if (CheckSequence(sequence) is { } readFailure)
            {
                return readFailure;
            }
            Retain(current, accepted, new WindowsPasteAdvisory(data, format), cancellationToken);
            return creation;
        }
        finally
        {
            object? native = data;
            if (native is not null)
            {
                ((ComObject)native).FinalRelease();
            }
        }
    }

    private FileOperationRequestRejected? CheckSequence(uint expected)
    {
        return _source.ReadSequence() switch
        {
            0 => FilePasteRequest.InvalidOffer,
            uint current when current == expected => null,
            _ => FilePasteRequest.ClipboardChanged,
        };
    }

    private void Retain(
        Acquisition current, FileOperationRequestAccepted creation, WindowsPasteAdvisory? advisory, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            cancellationToken.ThrowIfCancellationRequested();
            current.HasAdvisory = advisory is not null;
            current.Ready.SetResult(creation);
        }
        // Never pump under the gate. Stop cannot tear down an object still owned by a conflict continuation.
        while (!current.ReleaseRequested)
        {
            _pump(_wake);
            if (advisory is not null)
            {
                DispatchAdvisory(current, creation.Request, advisory, cancellationToken);
            }
        }
    }

    private Task<PasteNotification> NotifyAsync(Acquisition current, CancellationToken token)
    {
        lock (_gate)
        {
            if (_closing || current.ReleaseRequested || !ReferenceEquals(current, _active) ||
                current.Notified is not null || !current.HasAdvisory || _source is not IIsolatedPasteSource)
            {
                return Task.FromResult(PasteNotification.Refused);
            }

            // Claim once before any callback. Even a cancelled claim cannot be replayed.
            current.NotificationToken = token;
            current.Notified = new(TaskCreationOptions.RunContinuationsAsynchronously);
            _ = _wake.Set();
            return current.Notified.Task;
        }
    }

    private void DispatchAdvisory(
        Acquisition current, FileOperationRequest request, WindowsPasteAdvisory advisory, CancellationToken lifetime)
    {
        TaskCompletionSource<PasteNotification>? pending;
        lock (_gate)
        {
            pending = current.Notified;
        }
        if (pending is null || pending.Task.IsCompleted)
        {
            return;
        }
        // Only the STA dispatches. Release, stop and Escape can interrupt between calls, never free a borrowed medium.
        PasteNotification result = advisory.Send((IIsolatedPasteSource)_source, request,
            () => current.ReleaseRequested || lifetime.IsCancellationRequested || current.NotificationToken.IsCancellationRequested);
        pending.SetResult(result);
    }

    private ValueTask ReleaseAsync(Acquisition current)
    {
        lock (_gate)
        {
            if (ReferenceEquals(current, _active) && !current.ReleaseRequested)
            {
                current.ReleaseRequested = true;
                _ = _wake.Set();
            }
            return new ValueTask(current.Released.Task);
        }
    }

    private abstract class Attempt
    {
        private protected Attempt(CancellationToken token)
        {
            Token = token;
        }

        internal CancellationToken Token { get; }
        internal abstract void Fail(AggregateException fault);
    }

    private sealed class Publication : Attempt
    {
        private readonly FileSystemPath[] _sources;
        private readonly OperationKind _preference;
        private readonly FileCutOrigin? _origin;

        internal Publication(FileSystemPath[] sources, OperationKind preference, FileCutOrigin? origin, CancellationToken token)
            : base(token)
        {
            _sources = sources;
            _preference = preference;
            _origin = origin;
        }

        internal TaskCompletionSource<FileClipboardPublication> Ready { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        internal override void Fail(AggregateException fault)
        {
            _ = Ready.TrySetException(fault.InnerExceptions);
        }

        internal FileClipboardPublication Submit(WindowsClipboardPublisher publisher)
        {
            return publisher.Submit(_sources, _preference, _origin, Token);
        }
    }

    private sealed class Acquisition : Attempt
    {
        internal Acquisition(FileSystemPath destination, CancellationToken token)
            : base(token)
        {
            Destination = destination;
        }

        internal FileSystemPath Destination { get; }
        internal FileCutOrigin? CutOrigin { get; set; }
        internal TaskCompletionSource<FileOperationRequestCreation> Ready { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal TaskCompletionSource Released { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal bool HasAdvisory { get; set; }
        internal volatile bool ReleaseRequested;
        internal CancellationToken NotificationToken { get; set; }
        internal TaskCompletionSource<PasteNotification>? Notified { get; set; }

        internal override void Fail(AggregateException fault)
        {
            if (!Ready.TrySetException(fault.InnerExceptions))
            {
                _ = Notified?.TrySetException(fault.InnerExceptions);
                _ = Released.TrySetException(fault.InnerExceptions);
            }
        }
    }
}
