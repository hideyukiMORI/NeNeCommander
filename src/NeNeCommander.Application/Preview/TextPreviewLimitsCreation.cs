namespace NeNeCommander.Application.Preview;

/// <summary>Represents validated limits or structural rejection.</summary>
public abstract record TextPreviewLimitsCreation
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();
    private protected TextPreviewLimitsCreation()
    {
    }
}
