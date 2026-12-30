using System;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;

namespace NeNeCommander.App.Views;

// UI Automation reads the peer's current name, even for an event raised for an earlier
// render. Let short-lived waiting captions settle without delaying the visible text.
internal sealed class LiveStatusText
{
    private readonly TextBlock _control;
    private readonly DispatcherQueueTimer _timer;
    private string _announced = string.Empty;

    internal LiveStatusText(TextBlock control)
    {
        _control = control;
        _timer = control.DispatcherQueue.CreateTimer();
        _timer.IsRepeating = false;
        _timer.Interval = TimeSpan.FromMilliseconds(150);
    }

    internal void Render(string text)
    {
        if (_control.Text == text)
        {
            return;
        }
        Update(text);
    }

    internal void RenderNewResult(string text)
    {
        _announced = string.Empty;
        Update(text);
    }

    private void Update(string text)
    {
        if (text.Length == 0)
        {
            RenderSilently(text);
            return;
        }
        Cancel();
        _control.Text = text;
        if (_control.IsLoaded)
        {
            Schedule();
        }
        else
        {
            _control.Loaded += OnLoaded;
        }
    }

    internal void RenderSilently(string text)
    {
        Cancel();
        _announced = string.Empty;
        _control.Text = text;
    }

    private void OnLoaded(object sender, RoutedEventArgs args)
    {
        _control.Loaded -= OnLoaded;
        Schedule();
    }

    private void Schedule()
    {
        _timer.Tick += OnTick;
        _timer.Start();
    }

    private void Cancel()
    {
        _control.Loaded -= OnLoaded;
        _timer.Stop();
        _timer.Tick -= OnTick;
    }

    private void OnTick(DispatcherQueueTimer sender, object args)
    {
        Cancel();
        if (_control.IsLoaded && _control.Visibility == Visibility.Visible && _control.Text != _announced &&
            AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
        {
            _announced = _control.Text;
            FrameworkElementAutomationPeer.CreatePeerForElement(_control)?.RaiseAutomationEvent(AutomationEvents.LiveRegionChanged);
        }
    }
}
