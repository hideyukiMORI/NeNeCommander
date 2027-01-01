using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Wsl;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.App.Views;

/// <summary>Checks WSL before address completion and before either location picker submits a path.</summary>
internal sealed class WslStartGuard
{
    private readonly FrameworkElement _owner;
    private readonly CommanderSession _session;
    private readonly Func<string, string> _localize;
    private readonly Func<string> _submission;
    private ContentDialog? _dialog;
    private string? _declined;
    private bool _navigating;
    private bool _stopped;

    internal WslStartGuard(FrameworkElement owner, CommanderSession session, Func<string, string> localize, Func<string> submission)
    {
        _owner = owner;
        _session = session;
        _localize = localize;
        _submission = submission;
    }

    internal bool IsOpen => _dialog is not null;

    internal void ResetPreview()
    {
        _declined = null;
    }

    internal void Stop()
    {
        _stopped = true;
        _dialog?.Hide();
    }

    internal Task NavigateAsync(UserIntent intent, Func<Task> submit, CancellationToken token)
    {
        WslPath? target = intent switch
        {
            LocationSelection { Item.Location: WslPath selected } => selected,
            AddressSubmission address when FileSystemPath.Parse(address.RawText) is PathParseSuccess { Path: WslPath typed } => typed,
            _ => null,
        };
        return target is null ? submit() : SubmitAsync(intent, target, submit, token);
    }

    private bool Current(UserIntent intent)
    {
        return intent switch
        {
            LocationSelection selection => ReferenceEquals(selection.ExpectedState, _session.Current.Scopes.Locations),
            AddressSubmission address => ReferenceEquals(address.ExpectedState, _session.Current.Scopes.AddressEditor)
                && address.RawText == _submission(),
            _ => false,
        };
    }

    private async Task SubmitAsync(UserIntent intent, WslPath target, Func<Task> submit, CancellationToken token)
    {
        _navigating = true;
        try
        {
            if (await AllowAsync(target, () => Current(intent), token))
            {
                await submit();
            }
        }
        finally
        {
            _navigating = false;
        }
    }

    internal async Task<bool> PreviewAsync(WslPath target, Func<bool> current, CancellationToken token)
    {
        if (string.Equals(_declined, target.DistributionName, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }
        bool allowed = await AllowAsync(target, () => !_navigating && current(), token);
        if (!allowed && !_navigating && current())
        {
            _declined = target.DistributionName;
        }
        return allowed;
    }

    private async Task<bool> AllowAsync(WslPath target, Func<bool> current, CancellationToken token)
    {
        bool Active()
        {
            return !_stopped && !token.IsCancellationRequested && current();
        }
        if (!Active() || IsOpen)
        {
            return false;
        }
        WslDistributionCatalogOutcome? snapshot = _session.RunningDistributions is IWslDistributionCatalog running
            ? await running.DiscoverAsync(token) : null;
        if (!Active() || IsOpen || snapshot is WslDistributionCatalogCancelled)
        {
            return false;
        }
        string name = target.DistributionName;
        if (snapshot is WslDistributionCatalogSucceeded list &&
            list.Roots.Any(root => root.DistributionName.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }
        string message = snapshot is WslDistributionCatalogSucceeded ? "WslStartStopped" : "WslStartUnknown";
        return await ConfirmAsync(name, message) && Active();
    }

    private async Task<bool> ConfirmAsync(string name, string message)
    {
        _dialog = new ContentDialog
        {
            XamlRoot = _owner.XamlRoot,
            RequestedTheme = _owner.ActualTheme,
            Background = (Microsoft.UI.Xaml.Media.Brush)Microsoft.UI.Xaml.Application.Current.Resources["SurfacePaneBrush"],
            Title = name,
            Content = _localize(message),
            PrimaryButtonText = _localize("WslStartApprove"),
            CloseButtonText = _localize("ConflictCancel.Content"),
            DefaultButton = ContentDialogButton.Close,
        };
        ResourceDictionary tokens = Microsoft.UI.Xaml.Application.Current.Resources;
        _dialog.Resources["AccentButtonBackground"] = tokens["FocusRingBrush"];
        _dialog.Resources["AccentButtonForeground"] = tokens["SurfacePaneBrush"];
        try
        {
            return await _dialog.ShowAsync() == ContentDialogResult.Primary;
        }
        finally
        {
            _dialog = null;
        }
    }
}
