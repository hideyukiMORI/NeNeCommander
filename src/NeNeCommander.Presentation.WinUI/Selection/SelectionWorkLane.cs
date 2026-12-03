using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Selection;

// One serialized latest-request lane, with one active request and one replaceable pending request.
// AsyncWorkOwner remains the task owner; Application.SelectionSession alone grants publication authority.
internal sealed class SelectionWorkLane<TRequest, TPublication>
    where TRequest : class
    where TPublication : class, ISelectionPublication
{
    private readonly Func<TRequest, CancellationToken, Task<SelectionWorkCompletion<TRequest, TPublication>>> _work;
    private readonly Action _retireSource;
    private readonly Func<Task> _terminalNotice;
    private readonly SynchronizationContext _context;
    private readonly SelectionWorkFaults _faults = new();
    private TaskCompletionSource _wake = Signal();
    private TRequest? _pending;
    private ActiveSelectionWork<TRequest>? _active;
    private Task? _stop;
    private Exception? _terminalFault;

    internal SelectionWorkLane(
        Func<TRequest, CancellationToken, Task<SelectionWorkCompletion<TRequest, TPublication>>> work,
        Action retireSource,
        Func<Task> terminalNotice,
        Action<Exception> defectObserver)
    {
        _context = SynchronizationContext.Current ?? throw new InvalidOperationException("A serialized selection context is required.");
        _work = work;
        _retireSource = retireSource;
        _terminalNotice = terminalNotice;
        Owner = new AsyncWorkOwner(defectObserver);
        if (!Owner.TryStart(RunAsync))
        {
            throw new InvalidOperationException("The selection lane owner refused its initial pump.");
        }
    }

    internal AsyncWorkOwner Owner { get; }
    internal TRequest? Current { get; private set; }
    internal TPublication? Published { get; private set; }
    internal bool Stopped { get; private set; }
    internal Exception? Failure => _terminalFault ?? Owner.Fault;

    internal bool Offer(TRequest request)
    {
        AssertContext();
        ArgumentNullException.ThrowIfNull(request);
        if (Stopped)
        {
            return false;
        }
        Current = request;
        _pending = request;
        RetirePublished();
        CancelActive();
        _ = _wake.TrySetResult();
        return true;
    }

    internal void Invalidate()
    {
        AssertContext();
        Current = null;
        _pending = null;
        _faults.Capture(_retireSource);
        RetirePublished();
        CancelActive();
        CloseOnFailure();
    }

    internal Task StopAsync()
    {
        AssertContext();
        if (_stop is not null)
        {
            return _stop;
        }
        TaskCompletionSource admitted = Signal();
        _stop = StopCoreAsync(admitted.Task);
        RequestStop();
        admitted.SetResult();
        return _stop;
    }

    private async Task StopCoreAsync(Task admitted)
    {
        await admitted;
        await Owner.StopAsync();
        if (Owner.Fault is Exception failure)
        {
            ExceptionDispatchInfo.Capture(failure).Throw();
        }
    }

    internal void RequestStop()
    {
        AssertContext();
        if (Stopped)
        {
            return;
        }
        Stopped = true;
        Current = null;
        _pending = null;
        _faults.Capture(_retireSource);
        RetirePublished();
        CancelActive();
        _ = _wake.TrySetResult();
    }

    private void RetirePublished()
    {
        TPublication? publication = Published;
        Published = null;
        if (publication is not null)
        {
            _faults.Capture(publication.Dispose);
            CloseOnFailure();
        }
    }

    private void CancelActive()
    {
        if (_active is ActiveSelectionWork<TRequest> active)
        {
            _faults.Capture(active.Cancel);
            CloseOnFailure();
        }
    }

    private void CloseOnFailure()
    {
        if (_faults.HasFailures)
        {
            RequestStop();
        }
    }

    private async Task RunAsync(CancellationToken cancellationToken)
    {
        using CancellationTokenRegistration registration = cancellationToken.Register(RequestStop);
        while (!Stopped)
        {
            TRequest? request = _pending;
            if (request is null)
            {
                await _wake.Task;
                _wake = Signal();
                continue;
            }
            _pending = null;
            ActiveSelectionWork<TRequest> active = new(request);
            _active = active;
            await ExecuteAsync(active);
            await Task.Yield();
        }
        if (_faults.HasFailures)
        {
            _terminalFault = _faults.CreateFailure();
            await _faults.ObserveAsync(_terminalNotice);
            _terminalFault = _faults.CreateFailure();
            throw _terminalFault;
        }
    }

    private async Task ExecuteAsync(ActiveSelectionWork<TRequest> active)
    {
        try
        {
            await _faults.ObserveAsync(() => CompleteAsync(active));
            active.Completing = true;
            CloseOnFailure();
        }
        finally
        {
            active.Completing = true;
            _faults.Capture(active.Dispose);
            _active = null;
            CloseOnFailure();
        }
    }

    private async Task CompleteAsync(ActiveSelectionWork<TRequest> active)
    {
        Task<SelectionWorkCompletion<TRequest, TPublication>> work = _work(active.Request, active.Token);
        await _faults.ObserveAsync(() => work);
        active.Completing = true;
        if (!work.IsCompletedSuccessfully)
        {
            return;
        }
        SelectionWorkCompletion<TRequest, TPublication> completion = await work;
        if (completion is SelectionWorkCancelled<TRequest, TPublication>)
        {
            return;
        }
        SelectionWorkCompleted<TRequest, TPublication> completed = completion as SelectionWorkCompleted<TRequest, TPublication>
            ?? throw new InvalidOperationException("Unknown selection work completion.");
        TPublication publication = completed.Publication;
        if (!ReferenceEquals(completed.Request, active.Request))
        {
            _faults.Capture(publication.Dispose);
            throw new InvalidOperationException("A foreign selection request cannot publish.");
        }
        if (Stopped || !ReferenceEquals(Current, active.Request))
        {
            _faults.Capture(publication.Dispose);
            return;
        }
        Published = publication;
        Task<bool> publishing = publication.PublishAsync();
        await _faults.ObserveAsync(() => publishing);
        if (publishing.IsCompletedSuccessfully && !await publishing && ReferenceEquals(Published, publication))
        {
            RetirePublished();
        }
    }

    private void AssertContext()
    {
        if (!ReferenceEquals(SynchronizationContext.Current, _context))
        {
            throw new InvalidOperationException("Selection work requires its owning context.");
        }
    }

    private static TaskCompletionSource Signal()
    {
        return new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    }
}
