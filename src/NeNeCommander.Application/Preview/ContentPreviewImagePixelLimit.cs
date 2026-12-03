namespace NeNeCommander.Application.Preview;

/// <summary>Represents the image pixel-count limit fact.</summary>
public sealed record ContentPreviewImagePixelLimit : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewImagePixelLimit()
    {
    }
}
