using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Input;

namespace NeNeCommander.Presentation.WinUI.Lifecycle;

/// <summary>
/// Owns one replaceable asynchronous UI work item, observes defects as soon as work completes,
/// and closes in-flight work in cancel, await, dispose order. While that work runs it admits one
/// interrupt and only for <see cref="UserIntent.Escape"/>, so the user can cancel a running
/// operation (ADR-0018) or abandon a loading pane read (ADR-0058); every other overlap is rejected.
/// Ownership begins before either factory runs, including synchronous reentry.
/// Stop permanently closes admission before cancelling and awaiting owned work.
/// </summary>
public sealed class AsyncWorkOwner
{
    private readonly Action<Exception> _defectObserver;
    private readonly Action _cancellationDisposed;
    private readonly Func<CancellationTokenSource> _cancellationFactory;
    private readonly Lock _sync;
    private Exception? _fault;
    private OwnedRun? _interrupt;
    private OwnedRun? _run;
    private bool _stopped;
    private Task<WorkDrainState>? _stopTask;

    /// <summary>Initializes an owner that reports every observed defect through one host callback.</summary>
    /// <param name="defectObserver">Host callback that publishes an unexpected task defect.</param>
    public AsyncWorkOwner(Action<Exception> defectObserver)
        : this(defectObserver, static () => new CancellationTokenSource(), static () => { })
    {
    }

    internal AsyncWorkOwner(
        Action<Exception> defectObserver,
        Func<CancellationTokenSource> cancellationFactory,
        Action cancellationDisposed)
    {
        ArgumentNullException.ThrowIfNull(defectObserver);
        ArgumentNullException.ThrowIfNull(cancellationFactory);
        ArgumentNullException.ThrowIfNull(cancellationDisposed);
        _defectObserver = defectObserver;
        _cancellationFactory = cancellationFactory;
        _cancellationDisposed = cancellationDisposed;
        _sync = new Lock();
    }

    /// <summary>Gets the original defect, or an aggregate retaining every independently observed run defect.</summary>
    public Exception? Fault
    {
        get
        {
            lock (_sync)
            {
                return _fault;
            }
        }
    }

    // Notify only on the posted turn, never from inline cleanup inside an admission lock.
    internal event Action? Settled;

    internal bool HasOwnedWork
    {
        get
        {
            lock (_sync)
            {
                return _run is { Completion.Task.IsCompleted: false } || _interrupt is { Completion.Task.IsCompleted: false };
            }
        }
    }

    // A read-only admission check does not start a replacement through TryStart.
    // Retire a successful run through the same cleanup before checking ownership.
    internal void CompleteSuccessfulRun()
    {
        lock (_sync)
        {
            if (!_stopped && _interrupt is not { Completion.Task.IsCompleted: false } &&
                _run is { Work.IsCompletedSuccessfully: true } run)
            {
                CompleteRun(run);
            }
        }
    }

    /// <summary>
    /// Starts work only before Stop and when no prior work is running or faulted. A successfully
    /// completed prior run is disposed before its replacement is created.
    /// </summary>
    /// <param name="work">Work factory receiving the token owned by this instance.</param>
    /// <returns><see langword="true"/> when this call started the work.</returns>
    public bool TryStart(Func<CancellationToken, Task> work)
    {
        ArgumentNullException.ThrowIfNull(work);
        lock (_sync)
        {
            if (_stopped || _fault is not null || _run is { IsPending: true } || _interrupt is { IsPending: true })
            {
                return false;
            }
            if (_run is not null)
            {
                CompleteRun(_run);
            }
            if (_interrupt is not null)
            {
                CompleteRun(_interrupt);
            }
            // CompleteRun can reenter Stop through disposal or defect callbacks.
            if (_stopped || _fault is not null || HasOwnedWork)
            {
                return false;
            }
            _run = new OwnedRun();
            return StartRun(_run, work);
        }
    }

    /// <summary>
    /// Starts the work of one intent. With no work running it is an ordinary start. While work runs,
    /// only <see cref="UserIntent.Escape"/> starts, as the single interrupt that runs beside it; a
    /// second interrupt while the first runs, any other intent, and any work after Stop or an
    /// observed defect are rejected.
    /// </summary>
    /// <param name="intent">Intent the work forwards; it decides whether the work may interrupt.</param>
    /// <param name="work">Work factory receiving a token owned by this instance.</param>
    /// <returns><see langword="true"/> when this call started the work.</returns>
    public bool TryStartIntent(UserIntent intent, Func<CancellationToken, Task> work)
    {
        ArgumentNullException.ThrowIfNull(intent);
        ArgumentNullException.ThrowIfNull(work);
        lock (_sync)
        {
            if (_stopped)
            {
                return false;
            }
            if (_run is not { IsPending: true })
            {
                return TryStart(work);
            }
            if (intent != UserIntent.Escape || _interrupt is { IsPending: true })
            {
                return false;
            }
            if (_interrupt is not null)
            {
                CompleteRun(_interrupt);
            }
            // Retiring the prior interrupt can synchronously close admission.
            if (_stopped || _fault is not null || _interrupt is { Completion.Task.IsCompleted: false })
            {
                return false;
            }
            _interrupt = new OwnedRun();
            return StartRun(_interrupt, work);
        }
    }

    private bool StartRun(OwnedRun run, Func<CancellationToken, Task> work)
    {
        try
        {
            CancellationTokenSource cancellation = _cancellationFactory();
            ArgumentNullException.ThrowIfNull(cancellation);
            run.Cancellation = cancellation;
            if (!_stopped && _fault is null)
            {
                Task startedWork = work(cancellation.Token);
                ArgumentNullException.ThrowIfNull(startedWork);
                run.Work = startedWork;
            }
        }
        catch
        {
            CompleteRun(run);
            throw;
        }
        if (run.Work is not Task started)
        {
            CompleteRun(run);
            return false;
        }
        started.GetAwaiter().OnCompleted(() =>
        {
            CompleteRun(run);
            if (Settled is Action settled && !HasOwnedWork && Fault is null)
            {
                settled();
            }
        });
        return true;
    }

    /// <summary>
    /// Closes admission, cancels both runs and awaits their cleanup and token disposal. Repeated or
    /// reentrant calls share one terminal task, retaining every cancellation callback failure.
    /// </summary>
    /// <returns>The observed-worker-defect state after cleanup; cancellation failures fault this same task.</returns>
    public Task<WorkDrainState> StopAsync()
    {
        lock (_sync)
        {
            if (_stopTask is not null)
            {
                return _stopTask;
            }
            _stopped = true;
            OwnedRun? run = _run;
            OwnedRun? interrupt = _interrupt;
            TaskCompletionSource cancelled = new(TaskCreationOptions.RunContinuationsAsynchronously);
            _stopTask = AwaitStoppedAsync(cancelled.Task, run, interrupt);
            Exception? runFailure = CancelRunning(run);
            Exception? interruptFailure = CancelRunning(interrupt);
            if (runFailure is not null && interruptFailure is not null)
            {
                cancelled.SetException(new AggregateException(runFailure, interruptFailure));
            }
            else if ((runFailure ?? interruptFailure) is Exception failure)
            {
                cancelled.SetException(failure);
            }
            else
            {
                cancelled.SetResult();
            }
            return _stopTask;
        }
    }

    private async Task<WorkDrainState> AwaitStoppedAsync(Task cancelled, OwnedRun? run, OwnedRun? interrupt)
    {
        try
        {
            await cancelled;
        }
        finally
        {
            try
            {
                await AwaitCompletionAsync(run);
            }
            finally
            {
                await AwaitCompletionAsync(interrupt);
            }
        }
        return Fault is null ? WorkDrainState.NoObservedTaskDefect : WorkDrainState.TaskDefectObserved;
    }

    private static Exception? CancelRunning(OwnedRun? run)
    {
        try
        {
            if (run is { IsPending: true })
            {
                run.Cancellation?.Cancel();
            }
            return null;
        }
        catch (AggregateException failure)
        {
            return failure;
        }
        catch (ObjectDisposedException failure)
        {
            return failure;
        }
    }

    private static Task AwaitCompletionAsync(OwnedRun? run)
    {
        return run is null ? Task.CompletedTask : run.Completion.Task;
    }

    private void CompleteRun(OwnedRun run)
    {
        Exception? defect = null;
        bool claimed = false;
        try
        {
            lock (_sync)
            {
                if (run.IsCompleting)
                {
                    return;
                }
                run.IsCompleting = true;
                claimed = true;
                defect = RecordFault(run);
                if (run.Cancellation is CancellationTokenSource cancellation)
                {
                    cancellation.Dispose();
                    _cancellationDisposed();
                }
            }
            if (defect is not null)
            {
                _defectObserver(defect);
            }
        }
        finally
        {
            if (claimed)
            {
                lock (_sync)
                {
                    // A completed run releases its heavy inputs, never the parent's admission slots.
                    run.Work = null;
                    run.Cancellation = null;
                    run.Completion.SetResult();
                }
            }
        }
    }

    private Exception? RecordFault(OwnedRun run)
    {
        if (run.Work is not { IsFaulted: true, Exception: AggregateException aggregate })
        {
            return null;
        }
        Exception defect = aggregate.InnerExceptions.Count == 1 ? aggregate.InnerException! : aggregate;
        _fault = _fault is null ? defect : new AggregateException(_fault, defect);
        return defect;
    }

    private sealed class OwnedRun
    {
        internal CancellationTokenSource? Cancellation { get; set; }

        internal TaskCompletionSource Completion { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

        internal bool IsCompleting { get; set; }

        internal bool IsPending => !IsCompleting && (Work is null || !Work.IsCompleted);

        internal Task? Work { get; set; }
    }
}
