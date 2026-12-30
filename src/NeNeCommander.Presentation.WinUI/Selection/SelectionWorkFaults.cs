using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Presentation.WinUI.Selection;

// The lane's exception boundary preserves original defects through complete retirement.
// It does not normalize a defect into cancellation or create another work owner.
internal sealed class SelectionWorkFaults
{
    private readonly List<Exception> _failures = [];

    internal bool HasFailures => _failures.Count != 0;

    internal void Add(Exception failure)
    {
        IEnumerable<Exception> originals = failure is AggregateException aggregate ? aggregate.Flatten().InnerExceptions : [failure];
        foreach (Exception original in originals)
        {
            if (!_failures.Contains(original, ReferenceEqualityComparer.Instance))
            {
                _failures.Add(original);
            }
        }
    }

    internal Exception CreateFailure()
    {
        return new AggregateException("Selection work failed after owned retirement.", _failures);
    }

    internal void ThrowIfAny()
    {
        if (HasFailures)
        {
            throw CreateFailure();
        }
    }

    internal void Capture(Action callback)
    {
        Task invocation = InvokeAsync(() => InvokeSynchronous(callback));
        if (!invocation.IsCompleted)
        {
            throw new InvalidOperationException("A synchronous selection callback must complete before returning.");
        }
        Collect(invocation);
    }

    internal static async Task AwaitCallbackAsync(Func<Task> callback)
    {
        SelectionWorkFaults faults = new();
        await faults.ObserveAsync(callback);
        faults.ThrowIfAny();
    }

    // Retains independent cleanup failures while returning only the worker-observation state.
    // Callers decide when final cleanup is complete and then use the existing ThrowIfAny.
    internal async Task<WorkDrainState> DrainAsync(
        Func<Task<WorkDrainState>> first, Func<Task<WorkDrainState>> second)
    {
        WorkDrainState firstState = WorkDrainState.NoObservedTaskDefect;
        WorkDrainState secondState = WorkDrainState.NoObservedTaskDefect;
        Task firstWork = ObserveAsync(async () =>
        {
            WorkDrainState state = await first();
            ArgumentNullException.ThrowIfNull(state);
            firstState = state;
        });
        Task secondWork = ObserveAsync(async () =>
        {
            WorkDrainState state = await second();
            ArgumentNullException.ThrowIfNull(state);
            secondState = state;
        });
        await Task.WhenAll(firstWork, secondWork);
        return WorkDrainState.Combine(firstState, secondState);
    }

    internal async Task ObserveAsync(Func<Task> callback)
    {
        Task invocation = InvokeAsync(callback);
        await invocation.ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext | ConfigureAwaitOptions.SuppressThrowing);
        Collect(invocation);
    }

    private async Task InvokeAsync(Func<Task> callback)
    {
        Task? started = null;
        try
        {
            started = callback();
            ArgumentNullException.ThrowIfNull(started);
            await started.ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext | ConfigureAwaitOptions.SuppressThrowing);
            if (started.IsCanceled)
            {
                await started;
            }
        }
        catch (OperationCanceledException failure)
        {
            // Expected cancellation uses the closed completion case. Preserve unexpected OCE identity.
            Add(failure);
        }
        finally
        {
            if (started is not null)
            {
                Collect(started);
            }
        }
    }

    private static Task InvokeSynchronous(Action callback)
    {
        callback();
        return Task.CompletedTask;
    }

    private void Collect(Task completed)
    {
        if (completed.Exception is AggregateException failure)
        {
            Add(failure);
        }
    }
}
