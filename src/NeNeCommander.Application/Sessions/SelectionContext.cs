using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Settings;

namespace NeNeCommander.Application.Sessions;

/// <summary>Current pane, settings and input-ownership facts captured together for one selection decision.</summary>
internal sealed record SelectionContext
{
    private SelectionContext(DualPaneSnapshot panes, UserSettings settings, InteractionOwnership ownership)
    {
        Panes = panes;
        Settings = settings;
        Ownership = ownership;
    }

    internal DualPaneSnapshot Panes { get; }
    internal UserSettings Settings { get; }
    internal InteractionOwnership Ownership { get; }

    internal static SelectionContext Create(DualPaneSnapshot panes, UserSettings settings, InteractionOwnership ownership)
    {
        return new SelectionContext(panes, settings, ownership);
    }
}
