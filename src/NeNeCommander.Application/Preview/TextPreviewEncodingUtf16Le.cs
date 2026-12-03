namespace NeNeCommander.Application.Preview;

/// <summary>Represents the BOM-identified strict UTF-16 little-endian fact.</summary>
public sealed record TextPreviewEncodingUtf16Le : TextPreviewEncoding
{
    private protected override void RestrictDerivation()
    {
    }
    internal TextPreviewEncodingUtf16Le()
    {
    }
}
