using System;
using System.Globalization;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.App.Views;

/// <summary>Renders the existing OperationBarView controls and forwards their typed intents.</summary>
internal sealed class OperationBarView
{
    private readonly Grid _root;
    private readonly ViewTextResources _resources;
    private readonly ConflictModalView _conflict;
    private readonly TransferResultView _transferResult;
    private readonly Border _operationBar;
    private readonly Path _operationWarningIcon;
    private readonly Path _operationNameEntryIcon;
    private readonly TextBlock _operationStatus;
    private readonly LiveStatusText _clipboardStatus;
    private readonly OperationWarning _warning = new();
    private readonly FooterDeadline _deadline;
    // Redraws reuse the same result. Do not retain a completed transfer's file list.
    private WeakReference<OperationActivity>? _lastPasteResult;
    private readonly Border _nameEntryFrame;
    private readonly TextBox _nameEntry;
    private readonly Panel _transferResultSegments;
    private readonly TextBlock _transferResultNotTransferredCount;
    private readonly TextBlock _transferResultCopiedCount;
    private readonly TextBlock _transferResultVerifiedCount;
    private readonly TextBlock _transferResultSourceDeletedCount;
    private readonly TextBlock _transferResultSourcePartiallyDeletedCount;
    private readonly ItemsControl _operationProgressSegments;
    private readonly TextBlock _operationDetailCount;
    private readonly TextBlock _operationProgressSeparator;
    private readonly TextBlock _operationTotal;
    private readonly StackPanel _operationContent;
    private readonly ItemsControl _operationKeyHints;
    private readonly KeyHintWrapPanel _information;
    private readonly Grid _statusGroup;
    private readonly StackPanel _counts;

    internal OperationBarView(Grid root, ViewTextResources resources, Action<UserIntent> forward)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(resources);
        ArgumentNullException.ThrowIfNull(forward);
        _root = root;
        _resources = resources;
        _conflict = new ConflictModalView(Find<Border>("ConflictModal"),
            (DataTemplate)root.Resources["ConflictModalTemplate"], forward, resources);
        _transferResult = new TransferResultView(Find<ScrollViewer>("TransferResultFacts"), Find<ItemsControl>("TransferResultEvidence"), resources);
        _operationBar = Find<Border>("OperationBar");
        _operationWarningIcon = Find<Path>("OperationWarningIcon");
        _operationNameEntryIcon = Find<Path>("OperationNameEntryIcon");
        _operationStatus = Find<TextBlock>("OperationStatus");
        _clipboardStatus = new LiveStatusText(_operationStatus);
        _deadline = new FooterDeadline(root.DispatcherQueue, ExpireWarning);
        _operationBar.Unloaded += (_, _) => _deadline.Cancel();
        _nameEntryFrame = Find<Border>("NameEntryFrame");
        _nameEntry = Find<TextBox>("NameEntry");
        _transferResultSegments = Find<Panel>("TransferResultSegments");
        _transferResultNotTransferredCount = Find<TextBlock>("TransferResultNotTransferredCount");
        _transferResultCopiedCount = Find<TextBlock>("TransferResultCopiedCount");
        _transferResultVerifiedCount = Find<TextBlock>("TransferResultVerifiedCount");
        _transferResultSourceDeletedCount = Find<TextBlock>("TransferResultSourceDeletedCount");
        _transferResultSourcePartiallyDeletedCount = Find<TextBlock>("TransferResultSourcePartiallyDeletedCount");
        _operationProgressSegments = Find<ItemsControl>("OperationProgressSegments");
        _operationDetailCount = Find<TextBlock>("OperationDetailCount");
        _operationProgressSeparator = Find<TextBlock>("OperationProgressSeparator");
        _operationTotal = Find<TextBlock>("OperationTotal");
        _operationContent = Find<StackPanel>("OperationContent");
        _operationKeyHints = Find<ItemsControl>("OperationKeyHints");
        _information = Find<KeyHintWrapPanel>("OperationInformation");
        _statusGroup = Find<Grid>("OperationStatusGroup");
        _counts = Find<StackPanel>("OperationCounts");
    }

    internal void Render(DualPanePresentation presentation, OperationActivity activity)
    {
        if (_warning.Observe(activity))
        {
            _deadline.Start();
        }
        else if (!_warning.Active)
        {
            _deadline.Cancel();
        }
        OperationStatus status = _warning.Hidden ? OperationStatus.Idle : presentation.OperationStatus;
        RenderActivityStatus(presentation, activity, status);
        RenderDetail(_warning.Hidden ? OperationDetail.None : presentation.Detail);
        RenderHints(presentation, activity);
        RenderNameEntry(presentation.NameEntry);
        RenderInformationVisibility();
        FocusNameEntry();
        _conflict.Render(presentation.ConflictModal);
    }

    private void RenderActivityStatus(DualPanePresentation presentation, OperationActivity activity, OperationStatus status)
    {
        string message = _resources.GetString(status.ResourceKey);
        if (activity is OperationAwaitingConfirmation pending && pending.Request.Sources.Count == 1)
        {
            message = pending.Request.Sources[0].CanonicalText + "\r\n" + message;
        }
        RenderStatus(status, activity, message);
        AutomationProperties.SetAutomationId(_operationContent, presentation.DeletionConfirmationAutomationId);
        RenderTone(_warning.Hidden ? OperationBarTone.Idle : presentation.Tone);
        if (activity is OperationAwaitingConfirmation)
        {
            _operationBar.BorderBrush = ResolveBrush("StatusDangerBrush");
        }
    }

    private void RenderHints(DualPanePresentation presentation, OperationActivity activity)
    {
        if (!ReferenceEquals(_operationKeyHints.ItemsSource, presentation.KeyHints))
        {
            _operationKeyHints.ItemsSource = presentation.KeyHints;
        }
        Find<TextBlock>("ConfirmationCountLabel").Visibility = activity is OperationAwaitingConfirmation ? Visibility.Visible : Visibility.Collapsed;
        _operationKeyHints.Visibility = activity is OperationAwaitingConflict or OperationAwaitingConfirmation
            ? Visibility.Collapsed : Visibility.Visible;
    }

    private void RenderStatus(OperationStatus status, OperationActivity activity, string text)
    {
        if (status == OperationStatus.ClipboardPending)
        {
            _clipboardStatus.Render(text);
        }
        else if (activity is OperationCompleted { IsPasteResult: true } ||
            (activity is OperationRequestRejected rejection && rejection.Kind == OperationKind.Paste))
        {
            if (_lastPasteResult is not null && _lastPasteResult.TryGetTarget(out OperationActivity? previous) &&
                ReferenceEquals(activity, previous))
            {
                _clipboardStatus.Render(text);
                return;
            }
            _lastPasteResult = new WeakReference<OperationActivity>(activity);
            _clipboardStatus.RenderNewResult(text);
        }
        else
        {
            _clipboardStatus.RenderSilently(text);
        }
    }

    private void ExpireWarning()
    {
        _warning.Expire();
        _clipboardStatus.RenderSilently(string.Empty);
        RenderTone(OperationBarTone.Idle);
        RenderDetail(OperationDetail.None);
        RenderInformationVisibility();
    }

    internal void RenderPublication(OperationStatus status)
    {
        _deadline.Cancel();
        _warning.Expire();
        if (status.PublicationTone == OperationBarTone.Failure)
        {
            _deadline.Start();
        }
        _clipboardStatus.Render(_resources.GetString(status.ResourceKey));
        RenderTone(status.PublicationTone);
        RenderDetail(OperationDetail.None);
        RenderInformationVisibility();
    }

    private void RenderInformationVisibility()
    {
        _statusGroup.Visibility = _operationStatus.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        _counts.Visibility = _operationDetailCount.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        _information.Visibility = _information.Children.Any(static child => child.Visibility == Visibility.Visible)
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void RenderTone(OperationBarTone tone)
    {
        _operationBar.Background = ResolveBrush(OperationBarTone.Idle.SurfaceBrushResourceKey);
        _information.Background = ResolveBrush(tone.SurfaceBrushResourceKey);
        _operationBar.BorderBrush = ResolveBrush(tone.BorderBrushResourceKey);
        Brush foreground = ResolveBrush(tone.ForegroundBrushResourceKey);
        _operationStatus.Foreground = foreground;
        _operationDetailCount.Foreground = foreground;
        _operationProgressSeparator.Foreground = foreground;
        _operationTotal.Foreground = foreground;
        _operationWarningIcon.Stroke = foreground;
        _operationNameEntryIcon.Stroke = foreground;
        RenderToneIcon(tone.Icon);
    }

    private void RenderToneIcon(OperationBarIcon icon)
    {
        _operationWarningIcon.Visibility = icon == OperationBarIcon.Warning
            ? Visibility.Visible
            : Visibility.Collapsed;
        _operationNameEntryIcon.Visibility = icon == OperationBarIcon.NameEntry
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void RenderDetail(OperationDetail detail)
    {
        _transferResult.Render(detail);
        _operationProgressSegments.Visibility = detail is OperationProgressDetail
            ? Visibility.Visible
            : Visibility.Collapsed;
        _transferResultSegments.Visibility = detail is TransferResultDetail
            ? Visibility.Visible
            : Visibility.Collapsed;
        switch (detail)
        {
            case OperationItemCountDetail count:
                _operationProgressSegments.ItemsSource = null;
                _operationDetailCount.Text = count.Count.ToString(CultureInfo.CurrentCulture);
                _operationProgressSeparator.Text = string.Empty;
                _operationTotal.Text = string.Empty;
                break;
            case OperationProgressDetail progress:
                _operationProgressSegments.ItemsSource = progress.Segments;
                _operationDetailCount.Text = progress.Completed.ToString(CultureInfo.CurrentCulture);
                _operationProgressSeparator.Text = _resources.GetString("OperationProgressSeparator");
                _operationTotal.Text = progress.Total.ToString(CultureInfo.CurrentCulture);
                break;
            case TransferResultDetail result:
                _operationProgressSegments.ItemsSource = null;
                _operationDetailCount.Text = string.Empty;
                _operationProgressSeparator.Text = string.Empty;
                _operationTotal.Text = string.Empty;
                _transferResultNotTransferredCount.Text = result.NotTransferred.ToString(CultureInfo.CurrentCulture);
                _transferResultCopiedCount.Text = result.Copied.ToString(CultureInfo.CurrentCulture);
                _transferResultVerifiedCount.Text = result.Verified.ToString(CultureInfo.CurrentCulture);
                _transferResultSourceDeletedCount.Text = result.SourceDeleted.ToString(CultureInfo.CurrentCulture);
                _transferResultSourcePartiallyDeletedCount.Text = result.SourcePartiallyDeleted.ToString(CultureInfo.CurrentCulture);
                break;
            default:
                _operationProgressSegments.ItemsSource = null;
                _operationDetailCount.Text = string.Empty;
                _operationProgressSeparator.Text = string.Empty;
                _operationTotal.Text = string.Empty;
                break;
        }
    }

    private void RenderNameEntry(NameEntryPresentation nameEntry)
    {
        if (nameEntry is not ActiveNameEntry active)
        {
            _nameEntryFrame.Visibility = Visibility.Collapsed;
            return;
        }
        if (_nameEntryFrame.Visibility == Visibility.Collapsed)
        {
            _nameEntry.Text = active.InitialText.Resolve(_resources.GetString("NameEntryTextFileDefault"));
            _nameEntryFrame.Visibility = Visibility.Visible;
        }
    }

    private void FocusNameEntry()
    {
        if (_nameEntryFrame.Visibility == Visibility.Visible)
        {
            _ = _nameEntry.Focus(FocusState.Programmatic);
            _nameEntry.SelectAll();
        }
    }

    private static Brush ResolveBrush(string resourceKey)
    {
        return (Brush)Microsoft.UI.Xaml.Application.Current.Resources[resourceKey];
    }

    private T Find<T>(string name)
        where T : DependencyObject
    {
        return _root.FindName(name) is T control
            ? control
            : throw new InvalidOperationException($"Operation bar control '{name}' is missing.");
    }
}
