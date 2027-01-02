using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Commands;
using NeNeCommander.Presentation.WinUI.Panes;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.App.Views;

// One native input survives source changes. Every projection and row has exact source ownership.
internal sealed class SelectionPickerView
{
    private readonly Grid _root;
    private readonly ContentControl _overlay;
    private readonly ViewTextResources _resources;
    private readonly CommanderSelectionComposition _composition;
    private readonly SelectionPickerActions _actions;
    private SelectionPickerViewState _state;
    private readonly DropDownButton _switch;
    private readonly MenuFlyout _menu;
    private SelectionPickerOpen? _menuOwner;
    private readonly TextBox _query;
    private readonly ListView _rows;
    private readonly Grid _listRegion;
    private readonly Grid _previewRegion;
    private readonly double _wideThreshold;
    private readonly Button _cancel;
    private readonly TextBlock _source;
    private readonly LiveStatusText _status;
    private readonly TextBlock _path;
    private readonly SelectionPreviewView _preview;
    private SelectionPickerRow? _previewed;
    private bool _rendering;
    private bool _visible;

    private SelectionPickerView(Grid root, SelectionViewContent content,
        CommanderSelectionComposition composition, SelectionPickerBinding binding)
    {
        _root = root;
        _overlay = binding.Overlay;
        _resources = content.Text;
        _composition = composition;
        _actions = binding.Actions;
        _state = new SelectionPickerViewState(binding.Projection);
        _query = (TextBox)root.FindName("SelectionPickerQuery");
        _rows = (ListView)root.FindName("SelectionPickerRows");
        _listRegion = (Grid)root.FindName("SelectionPickerListRegion");
        _previewRegion = (Grid)root.FindName("SelectionPickerPreviewRegion");
        _wideThreshold = (double)Microsoft.UI.Xaml.Application.Current.Resources["DensityBookmarkManagerMaxWidth"];
        _cancel = (Button)root.FindName("SelectionPickerCancel");
        _source = (TextBlock)root.FindName("SelectionPickerSource");
        _switch = (DropDownButton)root.FindName("SelectionPickerSwitch");
        _menu = SelectionSourceMenuView.Create(OnSourceClick);
        SelectionSourceMenuView.Localize(_menu, _resources);
        _menu.Opening += OnSourceOpening;
        _switch.Flyout = _menu;
        SetScope(binding.Projection);
        _status = new LiveStatusText((TextBlock)root.FindName("SelectionPickerStatus"));
        _path = (TextBlock)root.FindName("SelectionPickerPath");
        _preview = content.CreatePreview((ContentControl)root.FindName("SelectionPreviewContent"));
        ((ItemsControl)root.FindName("SelectionPickerHints")).ItemsSource = CommandPaletteKeyHintPresenter.Present();
        BindEvents();
    }

    internal static SelectionPickerView? Open(ContentControl overlay, SelectionViewContent content,
        CommanderSelectionComposition composition, SelectionPickerActions actions)
    {
        SelectionPickerProjection? projection = null;
        SelectionPickerOpen? open = composition.Host.Open(actions.Source, source =>
        {
            projection = new SelectionPickerProjection(source, content.Text.GetString);
            return projection.SearchText;
        });
        if (open is null || projection is null)
        {
            return null;
        }
        Grid root = (Grid)((DataTemplate)overlay.Resources["SelectionPickerTemplate"]).LoadContent();
        SelectionPickerView view = new(root, content, composition, new SelectionPickerBinding(projection, actions, overlay));
        overlay.Content = root;
        overlay.Visibility = Visibility.Visible;
        return view;
    }

    internal bool IsComposing { get; private set; }
    internal bool OwnsInput => _state.Owns(_composition.Host.State);
    internal KeyboardContext KeyboardContext => _menu.IsOpen ? KeyboardContext.ContextMenu :
        _preview.ContainsFocus(FocusedElement) || ReferenceEquals(FocusedElement, _cancel) || ReferenceEquals(FocusedElement, _switch)
            ? KeyboardContext.SelectionPreview : KeyboardContext.SelectionPicker;

    private void SetScope(SelectionPickerProjection projection)
    {
        TextBlock scope = (TextBlock)_root.FindName("SelectionPickerScope");
        scope.Text = projection.Scope;
        AutomationProperties.SetHelpText(_query, scope.Text);
    }

    private void OnSourceOpening(object? sender, object args)
    {
        _menuOwner = OwnsInput && !IsComposing ? _state.Open : null;
    }

    private void OnSourceClick(object sender, RoutedEventArgs args)
    {
        SelectionPickerOpen? expected = _menuOwner;
        _menuOwner = null;
        if (expected is null || IsComposing || !ReferenceEquals(expected, _state.Open) ||
            sender is not MenuFlyoutItem { IsEnabled: true, Tag: SelectionPickerOpening choice })
        {
            return;
        }
        _ = _composition.Host.SwitchSource(expected, choice.Source, source =>
        {
            SelectionPickerProjection projection = new(source, _resources.GetString);
            _state = new SelectionPickerViewState(projection);
            _previewed = null;
            SetScope(projection);
            return projection.SearchText;
        });
        _composition.Rendering.Render();
        if (OwnsInput && _query.IsEnabled)
        {
            _ = _query.Focus(FocusState.Programmatic);
        }
    }

    private object? FocusedElement => _root.XamlRoot is XamlRoot root ? FocusManager.GetFocusedElement(root) : null;

    private void BindEvents()
    {
        _root.Loaded += OnLoaded;
        _root.SizeChanged += OnSizeChanged;
        _listRegion.SizeChanged += OnListSizeChanged;
        _query.TextChanged += OnQueryChanged;
        _query.TextCompositionStarted += OnCompositionStarted;
        _query.TextCompositionEnded += OnCompositionEnded;
        _rows.SelectionChanged += OnSelectionChanged;
        _rows.ItemClick += OnItemClick;
        _cancel.Click += OnCancel;
        RowAutomationIdentity.Attach<SelectionPickerRow>(_rows, row => "SelectionPickerRow_" + row.Name, row => row.Path);
    }

    private void OnListSizeChanged(object sender, SizeChangedEventArgs args)
    {
        _rows.MaxHeight = RowViewport.Fit(args.NewSize.Height, "DensityPickerRowHeight");
    }

    private void OnSizeChanged(object sender, SizeChangedEventArgs args)
    {
        ArrangeRegions();
    }

    // This template is loaded directly. Keep the two native controls when the window crosses the breakpoint.
    private void ArrangeRegions()
    {
        if (_root.XamlRoot is not XamlRoot root)
        {
            return;
        }
        bool wide = root.Size.Width >= _wideThreshold;
        Grid.SetRowSpan(_listRegion, wide ? 2 : 1);
        Grid.SetColumnSpan(_listRegion, wide ? 1 : 2);
        Grid.SetRow(_previewRegion, wide ? 0 : 1);
        Grid.SetRowSpan(_previewRegion, wide ? 2 : 1);
        Grid.SetColumn(_previewRegion, wide ? 1 : 0);
        Grid.SetColumnSpan(_previewRegion, wide ? 1 : 2);
    }

    private void OnLoaded(object sender, RoutedEventArgs args)
    {
        ArrangeRegions();
        if (OwnsInput)
        {
            _ = _query.Focus(FocusState.Programmatic);
        }
    }

    internal SelectionPickerView? Render(CommanderSnapshot snapshot, DualPanePresentation? panes)
    {
        SelectionObservation observation = _composition.Host.Observe();
        _state.Observe(observation);
        if (!_state.Owns(observation.Scope))
        {
            Close(snapshot);
            return null;
        }
        bool opening = !_visible;
        _visible = true;
        _root.Visibility = Visibility.Visible;
        if (panes is not null && observation.Scope is SelectionPickerOpen)
        {
            PanePresentation pane = _state.Source.Side == PaneSide.Left ? panes.Left : panes.Right;
            _source.Text = SelectionSourcePresenter.Present(_state.Source, pane, _resources.GetString);
        }
        _switch.IsEnabled = observation.Scope is SelectionPickerOpen;
        _query.IsEnabled = observation.Scope is SelectionPickerOpen;
        _rows.IsEnabled = observation.Scope is SelectionPickerOpen;
        _status.Render(SelectionQueryPresenter.Status(observation, _resources.GetString));
        RenderRows();
        if (opening && _query.IsLoaded)
        {
            _ = _query.Focus(FocusState.Programmatic);
        }
        return this;
    }

    private void Close(CommanderSnapshot snapshot)
    {
        Retire();
        if (snapshot.Scopes.Selection is SelectionClosed closed)
        {
            PaneSide? target = closed.FileListFocusSide;
            if (target is null && PanePointerMapper.CanReturnFocus(snapshot, snapshot.Panes.ActiveSide, KeyboardContext.FileList))
            {
                target = snapshot.Panes.ActiveSide;
            }
            _actions.Focus(target);
        }
    }

    internal void Retire()
    {
        _root.SizeChanged -= OnSizeChanged;
        _listRegion.SizeChanged -= OnListSizeChanged;
        _root.Loaded -= OnLoaded;
        _menuOwner = null;
        _menu.Opening -= OnSourceOpening;
        _menu.Hide();
        _visible = false;
        _root.Visibility = Visibility.Collapsed;
        IsComposing = false;
        _previewed = null;
        _status.RenderSilently(string.Empty);
        _preview.Detach();
        if (ReferenceEquals(_overlay.Content, _root))
        {
            _overlay.Visibility = Visibility.Collapsed;
            _overlay.Content = null;
        }
    }

    private void RenderRows()
    {
        _rendering = true;
        if (!ReferenceEquals(_rows.ItemsSource, _state.Rows))
        {
            _rows.ItemsSource = _state.Rows;
        }
        _rows.SelectedItem = _state.Selected;
        _rows.IsTabStop = _state.Rows.Count > 0;
        _rendering = false;
        PathCaption.SetFullPath(_path, _state.Selected?.Path);
        if (_state.Selected is SelectionPickerRow selected && !ReferenceEquals(selected, _previewed))
        {
            _previewed = selected;
            _rows.ScrollIntoView(selected);
            if (selected.Candidate is PaneSelectionCandidate or DescendantSelectionCandidate)
            {
                _ = _composition.Host.SelectPreview(selected.Open, selected.Results, selected.Candidate);
            }
        }
        _preview.Render(_composition.Host.Observe().Preview);
    }

    internal bool Forward(CommandPaletteKeyAction action)
    {
        if (!OwnsInput || IsComposing || action == CommandPaletteKeyAction.MoveFocus)
        {
            return false;
        }
        if (action == CommandPaletteKeyAction.Cancel)
        {
            Cancel();
        }
        else if (_state.Open is not null)
        {
            ForwardSelection(action);
        }
        return true;
    }

    private void ForwardSelection(CommandPaletteKeyAction action)
    {
        if (action == CommandPaletteKeyAction.Execute)
        {
            Submit(_state.Selected);
            return;
        }
        if (action == CommandPaletteKeyAction.MoveNext)
        {
            _state.MoveNext();
        }
        else if (action == CommandPaletteKeyAction.MovePrevious)
        {
            _state.MovePrevious();
        }
        RenderRows();
    }

    private void OnQueryChanged(object sender, TextChangedEventArgs args)
    {
        if (!_rendering && OwnsInput && _state.Open is SelectionPickerOpen open)
        {
            _ = _composition.Host.Query(open, _query.Text);
            _composition.Rendering.Render();
        }
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs args)
    {
        if (!_rendering && OwnsInput && _rows.SelectedItem is SelectionPickerRow row && _state.Select(row))
        {
            RenderRows();
        }
    }

    private void OnItemClick(object sender, ItemClickEventArgs args)
    {
        Submit(args.ClickedItem as SelectionPickerRow);
    }

    private void Submit(SelectionPickerRow? row)
    {
        if (OwnsInput && !IsComposing && row is not null && _state.Select(row))
        {
            _ = _composition.Host.Submit(row.Open, row.Results, row.Candidate, _actions.Progress);
            _composition.Rendering.Render();
        }
    }

    private void Cancel()
    {
        if (OwnsInput && !IsComposing)
        {
            _actions.Forward(UserIntent.Escape);
            _composition.Rendering.Render();
        }
    }

    private void OnCancel(object sender, RoutedEventArgs args)
    {
        Cancel();
    }

    private void OnCompositionStarted(TextBox sender, TextCompositionStartedEventArgs args)
    {
        IsComposing = true;
    }

    private void OnCompositionEnded(TextBox sender, TextCompositionEndedEventArgs args)
    {
        IsComposing = false;
    }
}
