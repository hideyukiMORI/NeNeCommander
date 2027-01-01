using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.App.Views;

// Owns native search/preview surfaces and their shared image parent, not selection or work state.
internal sealed class CommanderSelectionView
{
    private readonly ContentControl _pickerOverlay;
    private readonly ContentControl _paneDock;
    private readonly RowDefinition _paneRow;
    private readonly DataTemplate _paneTemplate;
    private readonly CommanderSelectionComposition _composition;
    private readonly CommanderSelectionViewActions _actions;
    private readonly SelectionViewContent _content;
    private SelectionPickerView? _picker;
    private PanePreviewView? _pane;

    internal CommanderSelectionView(Grid surface, ViewTextResources resources,
        CommanderSelectionComposition composition, CommanderSelectionViewActions actions)
    {
        _pickerOverlay = (ContentControl)surface.FindName("SelectionPickerOverlay");
        _paneDock = (ContentControl)surface.FindName("PanePreviewDock");
        _paneRow = (RowDefinition)surface.FindName("PanePreviewRow");
        _paneTemplate = (DataTemplate)surface.Resources["PanePreviewTemplate"];
        _composition = composition;
        _actions = actions;
        _content = new SelectionViewContent(resources, (DataTemplate)surface.Resources["SelectionPreviewTemplate"], composition.Image);
    }

    internal bool OwnsPickerInput => _picker is { OwnsInput: true };
    internal bool IsComposing => _picker is { OwnsInput: true, IsComposing: true };
    internal KeyboardContext PickerContext => _picker?.KeyboardContext ?? KeyboardContext.SelectionPreview;
    internal KeyboardContext? PaneContext => _pane?.Context;

    internal bool Forward(CommandPaletteKeyAction action)
    {
        return _picker?.Forward(action) ?? false;
    }

    internal bool Forward(UserIntent intent)
    {
        if (intent is SelectionPickerOpening opening)
        {
            OpenPicker(opening.Source);
            return true;
        }
        if (intent == UserIntent.ToggleFollowingPreview)
        {
            _composition.Host.ToggleFollowingPreview();
            if (_composition.Host.FollowingPreview)
            {
                ShowPane(null);
            }
            _composition.Rendering.Render();
            return true;
        }
        if (intent == UserIntent.OpenPanePreview)
        {
            OpenPane();
            return true;
        }
        return intent == UserIntent.Escape && PaneContext is not null && _pane is not null && _pane.Dismiss();
    }

    private void OpenPicker(SelectionSourceKind source)
    {
        SelectionPickerView? opened = SelectionPickerView.Open(_pickerOverlay, _content, _composition,
            new SelectionPickerActions(_actions.Progress, _actions.Focus, _actions.Forward, source));
        if (opened is not null)
        {
            _picker?.Retire();
            _picker = opened;
            _composition.Rendering.Render();
        }
    }

    private void OpenPane()
    {
        if (!_composition.Host.RequestPanePreview() || _composition.Host.CurrentPanePreview is not PanePreviewReceipt receipt)
        {
            return;
        }
        ShowPane(receipt);
        _composition.Rendering.Render();
    }

    private void ShowPane(PanePreviewReceipt? receipt)
    {
        _pane?.Retire();
        Grid root = (Grid)_paneTemplate.LoadContent();
        _pane = new PanePreviewView(root, _composition, _content,
            new PanePreviewBinding(_paneDock, _paneRow, receipt, _actions.Focus));
    }

    internal void Render(CommanderSnapshot snapshot, DualPanePresentation? presentation)
    {
        _picker = _picker?.Render(snapshot, presentation);
        _pane = _pane?.Render(snapshot);
    }

    internal void Retire()
    {
        _picker?.Retire();
        _pane?.Retire();
        _picker = null;
        _pane = null;
    }
}
