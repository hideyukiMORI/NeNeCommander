using NeNeCommander.Application.Panes;

namespace NeNeCommander.Application.Sessions;

/// <summary>Represents the session-owned selection interaction state.</summary>
public abstract record SelectionState
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    /// <summary>Gets the closed state with no pending focus effect.</summary>
    public static SelectionState Closed { get; } = new SelectionClosed(null);

    private protected SelectionState()
    {
    }

    internal static SelectionState CloseFocusing(PaneSide side)
    {
        return new SelectionClosed(side);
    }
}
