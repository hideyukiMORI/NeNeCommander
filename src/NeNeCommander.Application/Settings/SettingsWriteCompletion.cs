using System;
using System.Threading.Tasks;

namespace NeNeCommander.Application.Settings;

// Preserve ordered completion even when the preceding persistence attempt faults.
internal static class SettingsWriteCompletion
{
    internal static Task Observe(Task write, Action<Exception> defectObserver)
    {
        TaskCompletionSource completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
        write.GetAwaiter().OnCompleted(() =>
        {
            try
            {
                if (write.Exception is AggregateException aggregate)
                {
                    defectObserver(aggregate.GetBaseException());
                }
            }
            finally
            {
                completion.SetResult();
            }
        });
        return completion.Task;
    }
}
