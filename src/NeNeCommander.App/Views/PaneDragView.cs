using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using NeNeCommander.App.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.App.Views;

internal sealed class PaneDragView
{
    private readonly PaneDragHost _host;
    private readonly PaneSide _side;
    private readonly CommanderPaneView _pane;
    private readonly ViewTextResources _resources;
    private PaneDropTarget? _hover;
    private OperationKind? _action;

    internal PaneDragView(PaneDragHost host, PaneSide side, CommanderPaneView pane, ViewTextResources resources)
    {
        _host = host;
        _side = side;
        _pane = pane;
        _resources = resources;
    }

    internal void Attach(ListView list)
    {
        list.AllowDrop = true;
        list.ContainerContentChanging += OnContainer;
        list.DragOver += Over;
        list.DragLeave += (_, _) => Clear();
        list.Drop += Drop;
        foreach (object item in list.Items)
        {
            if (list.ContainerFromItem(item) is ListViewItem container)
            {
                Bind(container);
            }
        }
    }

    private void OnContainer(ListViewBase sender, ContainerContentChangingEventArgs args)
    {
        if (!args.InRecycleQueue)
        {
            Bind(args.ItemContainer);
        }
    }

    private void Bind(UIElement container)
    {
        container.CanDrag = true;
        container.DragStarting -= Start;
        container.DragStarting += Start;
        container.DropCompleted -= End;
        container.DropCompleted += End;
    }

    private void Start(UIElement sender, DragStartingEventArgs args)
    {
        if (!_host.Work.TryStart(token => StartAsync(sender, args, token)))
        {
            args.Cancel = true;
        }
    }

    private async Task StartAsync(UIElement sender, DragStartingEventArgs args, CancellationToken token)
    {
        if (sender is not ListViewItem { Content: PaneRow row } ||
            _host.Current is not DualPaneSnapshot current || !_pane.SelectDragRow(row, current, _side))
        {
            args.Cancel = true;
            return;
        }
        DragOperationDeferral deferral = args.GetDeferral();
        try
        {
            args.AllowedOperations = DataPackageOperation.Copy;
            args.Cancel = !await _host.StartAsync(_side, row.Entry, args.Data, token);
        }
        catch (COMException)
        {
            _host.Retire();
            args.Cancel = true;
        }
        finally
        {
            deferral.Complete();
        }
    }

    private void End(UIElement sender, DropCompletedEventArgs args)
    {
        _host.Retire();
        Clear();
    }

    private void Clear()
    {
        _hover = null;
        _action = null;
    }

    private PaneDropTarget? Resolve(ListView list, DragEventArgs args)
    {
        DependencyObject? hit = PanePointerView.FindPassiveTarget(args.OriginalSource as DependencyObject, list);
        return _host.Current is DualPaneSnapshot current && _host.Admits(args.DataView, current) &&
            (args.AllowedOperations & DataPackageOperation.Copy) != 0 &&
            (ReferenceEquals(hit, list) || hit is ListViewItem { Content: PaneRow })
                ? PaneDropTarget.Capture(current, _side, ((hit as ListViewItem)?.Content as PaneRow)?.Entry) : null;
    }

    private void Over(object sender, DragEventArgs args)
    {
        args.Handled = true;
        args.AcceptedOperation = DataPackageOperation.None;
        Clear();
        try
        {
            if (Resolve((ListView)sender, args) is PaneDropTarget target &&
                PaneDragMapper.Resolve(_host.Origin, target, WinUiPanePointerTranslator.GetModifier()) is OperationKind kind)
            {
                _hover = target;
                _action = kind;
                args.AcceptedOperation = DataPackageOperation.Copy;
                args.DragUIOverride.IsGlyphVisible = false;
                string key = kind == OperationKind.Move ? "IntentLabelMove" : "IntentLabelCopy";
                args.DragUIOverride.Caption = _resources.GetString(key) + " → " + target.Directory.CanonicalText;
            }
        }
        catch (COMException)
        {
            Clear();
            args.AcceptedOperation = DataPackageOperation.None;
        }
    }

    private void Drop(object sender, DragEventArgs args)
    {
        args.Handled = true;
        args.AcceptedOperation = DataPackageOperation.None;
        _ = _host.Work.TryStart(token => DropAsync(sender, args, token));
    }

    private async Task DropAsync(object sender, DragEventArgs args, CancellationToken token)
    {
        args.Handled = true;
        args.AcceptedOperation = DataPackageOperation.None;
        DragOperationDeferral deferral = args.GetDeferral();
        try
        {
            PaneDropTarget? shown = _hover;
            OperationKind? kind = _action;
            Clear();
            if (shown is not null && kind is not null && shown.SameAs(Resolve((ListView)sender, args)) &&
                kind == PaneDragMapper.Resolve(_host.Origin, shown, WinUiPanePointerTranslator.GetModifier()) &&
                await _host.DropAsync(args.DataView, shown, kind, token))
            {
                args.AcceptedOperation = DataPackageOperation.Copy;
            }
        }
        catch (COMException)
        {
            args.AcceptedOperation = DataPackageOperation.None;
        }
        finally
        {
            deferral.Complete();
        }
    }
}
