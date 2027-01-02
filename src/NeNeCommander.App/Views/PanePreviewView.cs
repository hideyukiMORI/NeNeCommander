using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Input;

namespace NeNeCommander.App.Views;

// Only a fixed dock moves focus on load. Both docks render the current authorized content.
internal sealed class PanePreviewView
{
    private readonly Grid _root;
    private readonly CommanderSelectionComposition _composition;
    private readonly PanePreviewBinding _binding;
    private readonly SelectionPreviewView _preview;
    private readonly Button _close;
    private readonly TextBlock _path;

    internal PanePreviewView(Grid root, CommanderSelectionComposition composition,
        SelectionViewContent content, PanePreviewBinding binding)
    {
        _root = root;
        _composition = composition;
        _binding = binding;
        _preview = content.CreatePreview((ContentControl)root.FindName("PanePreviewContent"));
        _preview.ConstrainImageToViewport((ScrollViewer)root.FindName("PanePreviewScroll"));
        _close = (Button)root.FindName("PanePreviewClose");
        _path = (TextBlock)root.FindName("PanePreviewPath");
        if (binding.Receipt is null)
        {
            LocalizedText.SetTextKey((TextBlock)root.FindName("PanePreviewHeading"), "FollowingPreviewTitle");
            LocalizedText.SetNameKey((ScrollViewer)root.FindName("PanePreviewScroll"), "FollowingPreviewTitle");
        }
        _close.Click += OnClose;
        _root.Loaded += OnLoaded;
        binding.Dock.Content = root;
        binding.Dock.Visibility = Visibility.Visible;
        binding.Row.Height = new GridLength(1, GridUnitType.Star);
    }

    private bool IsCurrent => ReferenceEquals(_binding.Dock.Content, _root) &&
        (_binding.Receipt is null ? _composition.Host.FollowingPreview :
            ReferenceEquals(_composition.Host.CurrentPanePreview, _binding.Receipt));
    internal KeyboardContext? Context => IsCurrent && ContainsFocus ? KeyboardContext.SelectionPreview : null;
    private object? FocusedElement => _root.XamlRoot is XamlRoot root ? FocusManager.GetFocusedElement(root) : null;
    private bool ContainsFocus => ReferenceEquals(FocusedElement, _close) || _preview.ContainsFocus(FocusedElement);

    private void OnLoaded(object sender, RoutedEventArgs args)
    {
        if (IsCurrent && _binding.Receipt is not null)
        {
            _ = _close.Focus(FocusState.Programmatic);
        }
    }

    internal PanePreviewView? Render(CommanderSnapshot snapshot)
    {
        if (!IsCurrent)
        {
            bool returningFocus = ContainsFocus;
            Retire();
            if (returningFocus && PanePointerMapper.CanReturnFocus(snapshot, snapshot.Panes.ActiveSide, KeyboardContext.FileList))
            {
                _binding.Focus(snapshot.Panes.ActiveSide);
            }
            return null;
        }
        PathCaption.SetFullPath(_path, _composition.Host.CurrentPanePreview?.Entry.Path.CanonicalText);
        _preview.Render(_composition.Host.Observe().Preview);
        return this;
    }

    internal bool Dismiss()
    {
        if (!IsCurrent)
        {
            return false;
        }
        if (_binding.Receipt is PanePreviewReceipt receipt)
        {
            if (!_composition.Host.DismissPanePreview(receipt))
            {
                return false;
            }
        }
        else
        {
            _composition.Host.ToggleFollowingPreview();
        }
        Retire();
        _binding.Focus(_binding.Receipt?.Side ?? _composition.Host.ActiveSide);
        _composition.Rendering.Render();
        return true;
    }

    private void OnClose(object sender, RoutedEventArgs args)
    {
        _ = Dismiss();
    }

    internal void Retire()
    {
        _preview.Detach();
        _root.Visibility = Visibility.Collapsed;
        if (ReferenceEquals(_binding.Dock.Content, _root))
        {
            _binding.Dock.Content = null;
            _binding.Dock.Visibility = Visibility.Collapsed;
            _binding.Row.Height = new GridLength(0);
        }
    }
}
