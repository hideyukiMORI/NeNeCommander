namespace NeNeCommander.Application.Preview;

/// <summary>Represents the parser-proven invalid admitted image fact.</summary>
public sealed record ContentPreviewImageInvalid : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewImageInvalid()
    {
    }
}
