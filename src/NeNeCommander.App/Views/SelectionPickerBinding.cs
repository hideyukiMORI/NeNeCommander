using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.App.Views;

// The initial projection and shared actions for one native picker surface.
internal sealed class SelectionPickerBinding
{
    internal SelectionPickerBinding(SelectionPickerProjection projection, SelectionPickerActions actions, ContentControl overlay)
    {
        Projection = projection;
        Actions = actions;
        Overlay = overlay;
    }

    internal ContentControl Overlay { get; }
    internal SelectionPickerProjection Projection { get; }
    internal SelectionPickerActions Actions { get; }
}
