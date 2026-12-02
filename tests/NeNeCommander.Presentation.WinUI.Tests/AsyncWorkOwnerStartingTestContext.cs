using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Input;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Controls owner completion callbacks and records deterministic disposal barriers.</summary>
internal sealed class AsyncWorkOwnerStartingTestContext
{
    private readonly TaskCompletionSource _firstDisposal = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _secondDisposal = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int _disposals;

    internal AsyncWorkOwnerStartingTestContext(
        Func<CancellationTokenSource>? cancellationFactory = null,
        Action? cancellationDisposed = null,
        Action<Exception>? defectObserver = null)
    {
        Owner = new AsyncWorkOwner(
            defectObserver ?? (_ => Assert.Fail("No asynchronous defect expected.")),
            cancellationFactory ?? (static () => new CancellationTokenSource()),
            () =>
            {
                ObserveDisposal();
                cancellationDisposed?.Invoke();
            });
    }

    internal AsyncWorkOwner Owner { get; }

    internal ControlledSynchronizationContext Context { get; } = new();

    internal int Disposals => Volatile.Read(ref _disposals);

    internal Task FirstDisposal => _firstDisposal.Task;

    internal Task SecondDisposal => _secondDisposal.Task;

    internal bool Start(Func<CancellationToken, Task> work)
    {
        return Invoke(() => Owner.TryStart(work));
    }

    internal bool Interrupt(Func<CancellationToken, Task> work)
    {
        return Invoke(() => Owner.TryStartIntent(UserIntent.Escape, work));
    }

    internal void ExecuteOne()
    {
        _ = Invoke(() =>
        {
            Context.ExecuteOne();
            return true;
        });
    }

    internal async Task CompleteAsync(Task task)
    {
        while (!task.IsCompleted)
        {
            Task posted = Context.NextPosted;
            Task completed = await Task.WhenAny(task, posted);
            if (ReferenceEquals(completed, posted))
            {
                ExecuteOne();
            }
        }
        await task;
    }

    internal bool Invoke(Func<bool> action)
    {
        SynchronizationContext? previous = SynchronizationContext.Current;
        try
        {
            SynchronizationContext.SetSynchronizationContext(Context);
            return action();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }
    }

    private void ObserveDisposal()
    {
        int count = Interlocked.Increment(ref _disposals);
        if (count == 1)
        {
            _firstDisposal.SetResult();
        }
        if (count == 2)
        {
            _secondDisposal.SetResult();
        }
    }
}
