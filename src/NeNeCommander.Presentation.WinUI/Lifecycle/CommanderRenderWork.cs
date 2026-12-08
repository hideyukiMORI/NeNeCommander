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
        Action renderStarted)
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

    private static async Task RenderStartedAsync(Action renderStarted)
    {
        // Invoke the side-effecting synchronous adapter inside the asynchronous exception boundary.
        // This does not schedule rendering on another thread or add a dispatcher turn.
        await InvokeRenderAsync(renderStarted);
    }

    private static Task InvokeRenderAsync(Action renderStarted)
    {
        renderStarted();
        return Task.CompletedTask;
    }
}
