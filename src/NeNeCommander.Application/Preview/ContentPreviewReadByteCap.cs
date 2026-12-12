namespace NeNeCommander.Application.Preview;

/// <summary>Indicates that one extra observed byte established the payload cap; metadata alone cannot establish this fact.</summary>
public sealed record ContentPreviewReadByteCap : ContentPreviewReadEnd
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewReadByteCap()
    {
    }
}
