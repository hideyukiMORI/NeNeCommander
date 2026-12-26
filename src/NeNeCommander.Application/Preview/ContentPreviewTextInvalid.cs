namespace NeNeCommander.Application.Preview;

/// <summary>Represents the supported strict text validation refusal fact.</summary>
public sealed record ContentPreviewTextInvalid : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewTextInvalid()
    {
    }
}
