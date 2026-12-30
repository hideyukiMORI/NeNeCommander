namespace NeNeCommander.Application.Preview;

/// <summary>Represents the closed result of validating limits for image previews.</summary>
public abstract record ImagePreviewLimitsCreation
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    private protected ImagePreviewLimitsCreation()
    {
    }
}
