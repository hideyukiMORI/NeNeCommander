using System.Threading.Tasks;

namespace NeNeCommander.Application.Sessions;

/// <summary>Preserves the provider's faults through descendant capture, identity checks and the parent read.</summary>
internal static class DescendantReadCompletion
{
    internal static async Task<T> AwaitAsync<T>(Task<T> read)
    {
        // A plain await exposes only the first error. Cancellation must not mask a separate cleanup fault.
        // Only the non-generic completion supports SuppressThrowing. Keep the typed task for its result.
        Task completion = read;
        await completion.ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext | ConfigureAwaitOptions.SuppressThrowing);
        return read.Exception is { InnerExceptions.Count: > 1 } failures
            ? throw failures : await read;
    }
}
