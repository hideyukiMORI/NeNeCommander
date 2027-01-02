using System.Globalization;
using System.Linq;
using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Application.Settings;
using NeNeCommander.Application.Windowing;

namespace NeNeCommander.App.Views;

internal sealed class ShortcutPlacementView
{
    private readonly ViewTextResources _text;
    private readonly TextBox[] _bounds = [new(), new(), new(), new()];

    internal ShortcutPlacementView(ViewTextResources text)
    {
        _text = text;
        Monitor.Header = text.GetString("ShortcutMonitor");
        Monitor.PlaceholderText = @"\\.\DISPLAY1";
    }

    internal TextBox Monitor { get; } = new();

    internal string Snapshot()
    {
        return Monitor.Text + "\0" + string.Join("\0", _bounds.Select(box => box.Text));
    }

    internal bool HasInput => Monitor.Text.Length != 0 || _bounds.Any(box => box.Text.Length != 0);

    internal StackPanel Build(ShortcutTextEntry text)
    {
        Monitor.Tag = "LauncherMonitor";
        return new StackPanel { Spacing = ShortcutEditor.Gap, Children = { text.Attach(Monitor), BoundsGrid(text) } };
    }

    private Grid BoundsGrid(ShortcutTextEntry text)
    {
        Grid grid = new() { ColumnSpacing = ShortcutEditor.Gap };
        string[] labels = ["X", "Y", _text.GetString("ShortcutWidth"), _text.GetString("ShortcutHeight")];
        for (int index = 0; index < _bounds.Length; index++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition());
            TextBox box = _bounds[index];
            box.Header = labels[index];
            Border frame = text.Attach(box);
            Grid.SetColumn(frame, index);
            grid.Children.Add(frame);
        }
        return grid;
    }

    internal void Populate(AppPlacement? placement)
    {
        Monitor.Text = placement?.Monitor ?? string.Empty;
        WindowBounds? bounds = placement?.Bounds;
        int?[] values = [bounds?.Left, bounds?.Top, bounds?.Width, bounds?.Height];
        for (int index = 0; index < values.Length; index++)
        {
            _bounds[index].Text = values[index]?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        }
    }

    internal AppPlacement? ReadPlacement()
    {
        int[] values = new int[4];
        for (int index = 0; index < values.Length; index++)
        {
            if (!int.TryParse(_bounds[index].Text, NumberStyles.None, CultureInfo.InvariantCulture, out values[index]))
            {
                return null;
            }
        }
        return values[2] > 0 && values[3] > 0
            ? AppPlacement.Create(Monitor.Text.Trim(), WindowBounds.Create(values[0], values[1], values[2], values[3])) : null;
    }
}
