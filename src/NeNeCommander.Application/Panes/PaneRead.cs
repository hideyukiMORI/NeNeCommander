using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Directories;

namespace NeNeCommander.Application.Panes;

/// <summary>
/// Owns one directory read a pane session started (ADR-0058): the token source linked to the
/// caller's token, the provider task, and the abandonment the waiting caller also observes. The
/// waiting caller claims the completed task unless Escape wins first. An unclaimed fault then
/// reaches the session exactly once, regardless of when the release callback runs.
/// </summary>
internal sealed class PaneRead
{
    private readonly TaskCompletionSource<PaneSnapshot> _abandonment;
    private readonly CancellationTokenSource _cancellation;
    private Action<ExceptionDispatchInfo>? _orphanedFault;
    private Task<DirectoryReadOutcome>? _provider;

    internal PaneRead(Action<ExceptionDispatchInfo> orphanedFault, CancellationToken cancellationToken)
    {
        _cancellation = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _orphanedFault = orphanedFault;
        _abandonment = new TaskCompletionSource<PaneSnapshot>(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    /// <summary>Gets the task that completes with the abandoned snapshot when the read is abandoned.</summary>
    internal Task<PaneSnapshot> Abandonment => _abandonment.Task;

    /// <summary>Give the waiting caller sole responsibility for observing the completed task.</summary>
    internal bool TryClaimOutcome()
    {
        if (Abandonment.IsCompleted)
        {
            return false;
        }
        _orphanedFault = null;
        return true;
    }

    /// <summary>
    /// Starts the provider read with a token source linked to the caller's token. The source is
    /// disposed when the provider task completes, or at once when the provider throws synchronously.
    /// </summary>
    internal Task<DirectoryReadOutcome> StartAsync(Func<CancellationToken, Task<DirectoryReadOutcome>> readAsync)
    {
        try
        {
            _provider = readAsync(_cancellation.Token);
        }
        catch
        {
            _cancellation.Dispose();
            throw;
        }
        _provider.GetAwaiter().OnCompleted(Release);
        return _provider;
    }

    /// <summary>
    /// Completes the waiting caller with the abandoned snapshot and cancels the read's own token
    /// while the provider is still running. A provider that already completed may have released its
    /// token source, so it is not touched.
    /// </summary>
    internal void Abandon(PaneSnapshot abandoned)
    {
        _abandonment.SetResult(abandoned);
        // Escape can arrive inside the provider call, before it has returned a task.
        if (_provider is { IsCompleted: true })
        {
            ReportUnclaimedFault();
            return;
        }
        _cancellation.Cancel();
    }

    private void Release()
    {
        _cancellation.Dispose();
        if (Abandonment.IsCompleted)
        {
            ReportUnclaimedFault();
        }
    }

    // Release and Escape can run in either order on the owner, even after the caller saw the fault.
    private void ReportUnclaimedFault()
    {
        if (_orphanedFault is { } report && _provider?.Exception is AggregateException fault)
        {
            _orphanedFault = null;
            Exception cause = fault.InnerExceptions.Count == 1 ? fault.InnerExceptions[0] : fault;
            report(ExceptionDispatchInfo.Capture(cause));
        }
    }
}
