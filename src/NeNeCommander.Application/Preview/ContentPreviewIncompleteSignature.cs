namespace NeNeCommander.Application.Preview;

/// <summary>Represents the recognized prefix insufficient to identify interpretation fact.</summary>
public sealed record ContentPreviewIncompleteSignature : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewIncompleteSignature()
    {
    }
}
