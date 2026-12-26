namespace NeNeCommander.Application.Preview;

/// <summary>Represents the strict UTF-8 fact.</summary>
public sealed record TextPreviewEncodingUtf8 : TextPreviewEncoding
{
    private protected override void RestrictDerivation()
    {
    }
    internal TextPreviewEncodingUtf8()
    {
    }
}
