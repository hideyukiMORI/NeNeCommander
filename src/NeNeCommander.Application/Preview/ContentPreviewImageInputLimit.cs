namespace NeNeCommander.Application.Preview;

/// <summary>Represents the recognized image stopped at the actual input-byte cap fact.</summary>
public sealed record ContentPreviewImageInputLimit : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewImageInputLimit()
    {
    }
}
