using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.App.Views;

// One native surface keeps its source identity for its entire lifetime.
internal sealed class SelectionPickerBinding
{
    internal SelectionPickerBinding(SelectionSource source, SelectionPickerActions actions, ContentControl overlay)
    {
        Source = source;
        Actions = actions;
        Overlay = overlay;
    }

    internal ContentControl Overlay { get; }
    internal SelectionSource Source { get; }
    internal SelectionPickerActions Actions { get; }
}
