using System;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Lifecycle;

/// <summary>
/// Joins initial window rendering with the already-started coordinator task. The existing
/// AsyncWorkOwner owns the returned task until both complete; rendering cannot abandon work.
/// </summary>
internal static class CommanderRenderWork
{
    internal static async Task<CommanderSnapshot> AwaitAsync(
        Task<CommanderSnapshot> work,
        Func<Task> renderStarted)
    {
        ArgumentNullException.ThrowIfNull(work);
        ArgumentNullException.ThrowIfNull(renderStarted);
        Task rendering = RenderStartedAsync(renderStarted);
        Task completion = Task.WhenAll(rendering, work);
        await completion.ConfigureAwait(
            ConfigureAwaitOptions.ContinueOnCapturedContext | ConfigureAwaitOptions.SuppressThrowing);
        if (completion.Exception is AggregateException failures)
        {
            if (failures.InnerExceptions.Count == 1)
            {
                ExceptionDispatchInfo.Capture(failures.InnerExceptions[0]).Throw();
            }
            throw failures;
        }
        await rendering;
        return await work;
    }

    private static async Task RenderStartedAsync(Func<Task> renderStarted)
    {
        // Invoke the side-effecting render adapter inside the asynchronous exception boundary.
        // An asynchronous renderer stays joined with the exact coordinator work.
        Task rendering = renderStarted();
        ArgumentNullException.ThrowIfNull(rendering);
        await rendering.ConfigureAwait(
            ConfigureAwaitOptions.ContinueOnCapturedContext | ConfigureAwaitOptions.SuppressThrowing);
        if (rendering.Exception is AggregateException failures)
        {
            if (failures.InnerExceptions.Count == 1)
            {
                ExceptionDispatchInfo.Capture(failures.InnerExceptions[0]).Throw();
            }
            throw failures;
        }
        await rendering;
    }

}
