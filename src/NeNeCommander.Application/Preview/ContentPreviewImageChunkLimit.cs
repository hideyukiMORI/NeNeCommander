namespace NeNeCommander.Application.Preview;

/// <summary>Represents the encoded image chunk-count limit fact.</summary>
public sealed record ContentPreviewImageChunkLimit : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewImageChunkLimit()
    {
    }
}
