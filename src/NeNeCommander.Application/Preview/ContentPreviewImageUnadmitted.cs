namespace NeNeCommander.Application.Preview;

/// <summary>Represents the unadmitted image variant without asserting corruption fact.</summary>
public sealed record ContentPreviewImageUnadmitted : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewImageUnadmitted()
    {
    }
}
