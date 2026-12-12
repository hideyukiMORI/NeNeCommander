namespace NeNeCommander.Application.Preview;

/// <summary>Indicates that the actual read reached EOF; metadata alone cannot establish this fact.</summary>
public sealed record ContentPreviewReadEof : ContentPreviewReadEnd
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewReadEof()
    {
    }
}
