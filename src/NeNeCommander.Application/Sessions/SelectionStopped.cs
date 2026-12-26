namespace NeNeCommander.Application.Sessions;

/// <summary>The terminal selection state; no later query, result or action can acquire ownership.</summary>
public sealed record SelectionStopped : SelectionState
{
    private SelectionStopped()
    {
    }

    internal static SelectionStopped Create()
    {
        return new SelectionStopped();
    }

    private protected override void RestrictDerivation()
    {
    }
}
