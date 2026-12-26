namespace NeNeCommander.Application.Preview;

/// <summary>Represents the unadmitted encoding refusal fact.</summary>
public sealed record ContentPreviewTextUnsupportedEncoding : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewTextUnsupportedEncoding()
    {
    }
}
