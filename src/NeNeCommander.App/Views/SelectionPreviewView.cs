using System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.App.Views;

// Renders immutable content facts; the shared renderer alone owns its image resource.
internal sealed class SelectionPreviewView
{
    private readonly TextBox _text;
    private readonly LiveStatusText _notice;
    private readonly TextBlock _readNotice;
    private readonly TextBlock _displayNotice;
    private readonly ContentControl _imageHost;
    private readonly ViewTextResources _resources;
    private readonly Grid _root;
    private readonly SelectionPreviewAttachment _attachment;
    private string _renderedText = string.Empty;

    internal SelectionPreviewView(Grid root, ViewTextResources resources, SelectionPreviewAttachment attachment)
    {
        _resources = resources;
        _root = root;
        _attachment = attachment;
        _text = (TextBox)root.FindName("SelectionPreviewText");
        TextBlock notice = (TextBlock)root.FindName("SelectionPreviewNotice");
        _notice = new LiveStatusText(notice);
        _readNotice = (TextBlock)root.FindName("SelectionPreviewReadNotice");
        _displayNotice = (TextBlock)root.FindName("SelectionPreviewDisplayNotice");
        _imageHost = (ContentControl)root.FindName("SelectionPreviewImageHost");
        _attachment.Attach(_imageHost, notice);
    }

    // A short dock can scroll its notices. Keep the whole image within one viewport.
    internal void ConstrainImageToViewport(ScrollViewer viewport)
    {
        _imageHost.SetBinding(FrameworkElement.MaxHeightProperty, new Binding
        {
            Source = viewport,
            Path = new PropertyPath(nameof(ScrollViewer.ViewportHeight)),
            Mode = BindingMode.OneWay,
        });
    }

    internal bool ContainsFocus(object? focused)
    {
        DependencyObject? current = focused as DependencyObject;
        while (current is not null)
        {
            if (ReferenceEquals(current, _root))
            {
                return true;
            }
            current = VisualTreeHelper.GetParent(current);
        }
        return false;
    }

    internal void Render(SelectionPreviewObservation observation)
    {
        SelectionPreviewCaption caption = SelectionPreviewPresenter.Present(observation, _resources.GetString);
        _notice.Render(caption.Title);
        _readNotice.Text = caption.ReadNotice;
        _displayNotice.Text = caption.DisplayNotice;
        _readNotice.Visibility = caption.ReadNotice.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        _displayNotice.Visibility = caption.DisplayNotice.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        string text = observation is SelectionPreviewText ready ? ready.Text.Text : string.Empty;
        // WinUI normalizes line endings; compare the last model value to avoid resetting native selection.
        if (!string.Equals(_renderedText, text, StringComparison.Ordinal))
        {
            _text.Text = text;
            _renderedText = text;
        }
        _text.Visibility = observation is SelectionPreviewText ? Visibility.Visible : Visibility.Collapsed;
        _imageHost.Visibility = observation is SelectionPreviewImage ? Visibility.Visible : Visibility.Collapsed;
    }

    internal void Detach()
    {
        _notice.RenderSilently(string.Empty);
        _imageHost.ClearValue(FrameworkElement.MaxHeightProperty);
        _attachment.Detach(_imageHost);
        _text.Text = string.Empty;
        _renderedText = string.Empty;
    }
}
