namespace NeNeCommander.Application.Preview;

/// <summary>Represents the image dimension limit fact.</summary>
public sealed record ContentPreviewImageDimensionLimit : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewImageDimensionLimit()
    {
    }
}
