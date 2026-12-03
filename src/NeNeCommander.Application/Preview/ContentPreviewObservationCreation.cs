namespace NeNeCommander.Application.Preview;

/// <summary>Represents validated observation or structural rejection.</summary>
public abstract record ContentPreviewObservationCreation
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();
    private protected ContentPreviewObservationCreation()
    {
    }
}
