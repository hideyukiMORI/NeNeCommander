using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.App.Views;

// One native surface keeps its source identity for its entire lifetime.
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
