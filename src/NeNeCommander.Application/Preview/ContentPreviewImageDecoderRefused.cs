namespace NeNeCommander.Application.Preview;

/// <summary>Represents the reviewed native payload-call refusal fact.</summary>
public sealed record ContentPreviewImageDecoderRefused : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewImageDecoderRefused()
    {
    }
}
