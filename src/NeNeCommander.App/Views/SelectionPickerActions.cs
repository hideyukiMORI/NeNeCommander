using System;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.App.Views;

// Existing host callbacks have no independent work or dispatch ownership.
internal sealed class SelectionPickerActions
{
    internal SelectionPickerActions(ICommanderProgressObserver progress, Action<PaneSide?> focus, Action<UserIntent> forward, SelectionSourceKind source)
    {
        Source = source;
        Progress = progress;
        Focus = focus;
        Forward = forward;
    }

    internal SelectionSourceKind Source { get; }
    internal ICommanderProgressObserver Progress { get; }
    internal Action<PaneSide?> Focus { get; }
    internal Action<UserIntent> Forward { get; }
}
