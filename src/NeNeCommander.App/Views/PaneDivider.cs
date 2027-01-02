using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using NeNeCommander.Application.Input;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.App.Views;

/// <summary>Captures only divider gestures and projects the window's split into two star columns.</summary>
public sealed partial class PaneDivider : ContentControl
{
    private readonly PaneWidth _width = new();
    private uint? _captured;
    private double _offset;

    /// <summary>Creates the non-focusing grip. Its coordinates stay relative to the entire two-pane grid.</summary>
    public PaneDivider()
    {
        ProtectedCursor = InputSystemCursor.Create(InputSystemCursorShape.SizeWestEast);
        PointerPressed += Begin;
        PointerMoved += Move;
        PointerReleased += End;
        PointerCanceled += Cancel;
        PointerCaptureLost += Cancel;
        DoubleTapped += Reset;
        Loaded += Attach;
        Unloaded += Detach;
    }

    private Grid Layout => (Grid)Parent;
    private double Available => Layout.ActualWidth - ActualWidth;
    private static double Minimum => (double)Microsoft.UI.Xaml.Application.Current.Resources["DensityPaneMinimumWidth"];

    private void Attach(object sender, RoutedEventArgs args)
    {
        Layout.SizeChanged += OnResize;
        Apply();
    }

    private void Detach(object sender, RoutedEventArgs args)
    {
        if (Parent is Grid grid)
        {
            grid.SizeChanged -= OnResize;
        }
        _captured = null;
    }

    private void OnResize(object sender, SizeChangedEventArgs args)
    {
        Apply();
    }

    private void Begin(object sender, PointerRoutedEventArgs args)
    {
        PointerPoint point = args.GetCurrentPoint(Layout);
        if (_captured is null && point.Properties.IsLeftButtonPressed && CapturePointer(args.Pointer))
        {
            _captured = point.PointerId;
            _offset = point.Position.X - Layout.ColumnDefinitions[0].ActualWidth;
            args.Handled = true;
        }
    }

    private void Move(object sender, PointerRoutedEventArgs args)
    {
        if (_captured == args.Pointer.PointerId)
        {
            _width.Drag(args.GetCurrentPoint(Layout).Position.X - _offset, Available, Minimum);
            Apply();
            args.Handled = true;
        }
    }

    private void End(object sender, PointerRoutedEventArgs args)
    {
        if (_captured == args.Pointer.PointerId)
        {
            _captured = null;
            ReleasePointerCapture(args.Pointer);
            args.Handled = true;
        }
    }

    private void Cancel(object sender, PointerRoutedEventArgs args)
    {
        if (_captured == args.Pointer.PointerId)
        {
            _captured = null;
        }
    }

    private void Reset(object sender, DoubleTappedRoutedEventArgs args)
    {
        args.Handled = Forward(UserIntent.EqualizePanes);
    }

    internal bool Forward(UserIntent intent)
    {
        if (!_width.Forward(intent, Available, Minimum))
        {
            return false;
        }
        Apply();
        return true;
    }

    private void Apply()
    {
        double fraction = _width.LeftFraction(Available, Minimum);
        Layout.ColumnDefinitions[0].Width = new GridLength(fraction, GridUnitType.Star);
        Layout.ColumnDefinitions[2].Width = new GridLength(1 - fraction, GridUnitType.Star);
    }
}
