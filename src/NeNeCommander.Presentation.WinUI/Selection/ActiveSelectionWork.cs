using System;
using System.Threading;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class ActiveSelectionWork<TRequest> : IDisposable
    where TRequest : class
{
    private readonly CancellationTokenSource _cancellation = new();
    private bool _cancellationRequested;
    internal ActiveSelectionWork(TRequest request)
    {
        Request = request;
    }

    internal TRequest Request { get; }
    internal CancellationToken Token => _cancellation.Token;
    internal bool Completing { get; set; }

    internal void Cancel()
    {
        if (Completing || _cancellationRequested)
        {
            return;
        }
        _cancellationRequested = true;
        _cancellation.Cancel();
    }

    public void Dispose()
    {
        Completing = true;
        _cancellation.Dispose();
    }
}
