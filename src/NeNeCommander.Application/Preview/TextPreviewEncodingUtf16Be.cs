namespace NeNeCommander.Application.Preview;

/// <summary>Represents the BOM-identified strict UTF-16 big-endian fact.</summary>
public sealed record TextPreviewEncodingUtf16Be : TextPreviewEncoding
{
    private protected override void RestrictDerivation()
    {
    }
    internal TextPreviewEncodingUtf16Be()
    {
    }
}
