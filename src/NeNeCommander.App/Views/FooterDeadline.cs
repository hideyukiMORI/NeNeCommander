using System;
using Microsoft.UI.Dispatching;

namespace NeNeCommander.App.Views;

/// <summary>One replaceable footer deadline. A queued tick cannot dismiss a newer message.</summary>
internal sealed class FooterDeadline
{
    private readonly DispatcherQueue _dispatcher;
    private readonly Action _expire;
    private DispatcherQueueTimer? _timer;

    internal FooterDeadline(DispatcherQueue dispatcher, Action expire)
    {
        _dispatcher = dispatcher;
        _expire = expire;
    }

    internal void Start()
    {
        Cancel();
        _timer = _dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(5);
        _timer.IsRepeating = false;
        _timer.Tick += Tick;
        _timer.Start();
    }

    internal void Cancel()
    {
        if (_timer is not null)
        {
            _timer.Stop();
            _timer.Tick -= Tick;
            _timer = null;
        }
    }

    private void Tick(DispatcherQueueTimer sender, object args)
    {
        if (ReferenceEquals(_timer, sender))
        {
            Cancel();
            _expire();
        }
    }
}
