using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>One OLE apartment and one admitted paste. Never queue a competing clipboard operation.</summary>
internal sealed class WindowsFileClipboardPort : IFileClipboardPort, IAsyncDisposable
{
    private readonly Lock _gate = new();
    private readonly AutoResetEvent _wake = new(false);
    private readonly CancellationTokenSource _stop = new();
    private readonly IWindowsClipboardSource _source;
    private readonly WindowsFileDropReader _reader = new(new WindowsFileDropMedium());
    private readonly Action<AutoResetEvent> _pump;
    private readonly Task _lifetime;
    private Acquisition? _active;
    private bool _closing;

    internal WindowsFileClipboardPort(IWindowsClipboardSource source)
        : this(source, WindowsClipboardApartment.PumpOnce)
    {
    }

    internal WindowsFileClipboardPort(IWindowsClipboardSource source, Action<AutoResetEvent> pump)
    {
        ArgumentNullException.ThrowIfNull(pump);
        _pump = pump;
        ArgumentNullException.ThrowIfNull(source);
        _source = source;
        _lifetime = ObserveAsync(WindowsClipboardApartment.StartAsync(Run));
    }

    public Task<IFilePasteOffer> AcquireAsync(FileSystemPath destination, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(destination);
        lock (_gate)
        {
            if (_closing || _active is not null || cancellationToken.IsCancellationRequested)
            {
                return Task.FromResult(WindowsFilePasteOffer.Refusal);
            }
            _active = new Acquisition(destination, cancellationToken);
            _ = _wake.Set();
            return DeliverAsync(_active);
        }
    }

    private async Task<IFilePasteOffer> DeliverAsync(Acquisition current)
    {
        FileOperationRequestCreation creation = await current.Ready.Task.ConfigureAwait(false);
        return new WindowsFilePasteOffer(creation, () => ReleaseAsync(current));
    }

    public async ValueTask DisposeAsync()
    {
        lock (_gate)
        {
            if (!_closing)
            {
                _closing = true;
                // Only the reader observes this private token. A delivered offer still belongs to the session.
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
        while (Next() is { } current)
        {
            FileOperationRequestCreation result = AcquireOnApartment(current);
            lock (_gate)
            {
                _active = null;
                current.Released.SetResult();
                _ = current.Ready.TrySetResult(result);
            }
        }
    }

    private Acquisition? Next()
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

    private FileOperationRequestCreation AcquireOnApartment(Acquisition current)
    {
        using CancellationTokenSource linked = CancellationTokenSource.CreateLinkedTokenSource(current.Token, _stop.Token);
        try
        {
            linked.Token.ThrowIfCancellationRequested();
            uint format = _source.RegisterPreference();
            if (format is < 0xC000 or > ushort.MaxValue)
            {
                return FilePasteRequest.InvalidOffer;
            }
            linked.Token.ThrowIfCancellationRequested();
            return ReadAndRetain(current, (ushort)format, linked.Token);
        }
        catch (OperationCanceledException) when (linked.IsCancellationRequested && !current.Ready.Task.IsCompleted)
        {
            return FilePasteRequest.InvalidOffer;
        }
        catch (COMException) when (!current.Ready.Task.IsCompleted)
        {
            return FilePasteRequest.InvalidOffer;
        }
    }

    private FileOperationRequestCreation ReadAndRetain(Acquisition current, ushort format, CancellationToken cancellationToken)
    {
        int status = _source.Acquire(out INativeWindowsFileOffer? data);
        try
        {
            if (status != 0 || data is null)
            {
                return FilePasteRequest.InvalidOffer;
            }
            FileOperationRequestCreation creation = _reader.Read(data, format, current.Destination, cancellationToken);
            if (creation is FileOperationRequestRejected)
            {
                return creation;
            }
            Retain(current, creation, cancellationToken);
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

    private void Retain(Acquisition current, FileOperationRequestCreation creation, CancellationToken cancellationToken)
    {
        lock (_gate)
        {
            cancellationToken.ThrowIfCancellationRequested();
            current.Ready.SetResult(creation);
        }
        // Never pump under the gate. Stop cannot tear down an object still owned by a conflict continuation.
        while (!current.ReleaseRequested)
        {
            _pump(_wake);
        }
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

    private sealed class Acquisition
    {
        internal Acquisition(FileSystemPath destination, CancellationToken token)
        {
            Destination = destination;
            Token = token;
        }

        internal FileSystemPath Destination { get; }
        internal CancellationToken Token { get; }
        internal TaskCompletionSource<FileOperationRequestCreation> Ready { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal TaskCompletionSource Released { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal volatile bool ReleaseRequested;

        internal void Fail(AggregateException fault)
        {
            if (!Ready.TrySetException(fault.InnerExceptions))
            {
                _ = Released.TrySetException(fault.InnerExceptions);
            }
        }
    }
}
