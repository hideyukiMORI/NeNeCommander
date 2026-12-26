using System;
using System.Threading;
using System.Threading.Tasks;

namespace NeNeCommander.Presentation.WinUI.Tests;

internal sealed class SelectionTestDispatcher
{
    private readonly ControlledSynchronizationContext _context = new();

    internal T Invoke<T>(Func<T> callback)
    {
        SynchronizationContext? previous = SynchronizationContext.Current;
        try
        {
            SynchronizationContext.SetSynchronizationContext(_context);
            return callback();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(previous);
        }
    }

    internal async Task UntilAsync(Func<bool> complete)
    {
        while (!complete())
        {
            await _context.NextPosted;
            _ = Invoke(() =>
            {
                _context.ExecuteOne();
                return true;
            });
        }
    }

    internal async Task CompleteAsync(Task task)
    {
        while (!task.IsCompleted)
        {
            Task posted = _context.NextPosted;
            Task ready = await Task.WhenAny(task, posted);
            if (ReferenceEquals(ready, posted))
            {
                _ = Invoke(() =>
                {
                    _context.ExecuteOne();
                    return true;
                });
            }
        }
        await task;
    }
}
