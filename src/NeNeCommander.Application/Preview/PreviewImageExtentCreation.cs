namespace NeNeCommander.Application.Preview;

/// <summary>Represents the closed result of validating extent for image previews.</summary>
public abstract record PreviewImageExtentCreation
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    private protected PreviewImageExtentCreation()
    {
    }
}
