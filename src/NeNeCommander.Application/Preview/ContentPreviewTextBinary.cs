namespace NeNeCommander.Application.Preview;

/// <summary>Represents the recognized binary control-content refusal fact.</summary>
public sealed record ContentPreviewTextBinary : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewTextBinary()
    {
    }
}
