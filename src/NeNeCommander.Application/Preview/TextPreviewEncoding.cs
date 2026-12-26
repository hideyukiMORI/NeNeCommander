namespace NeNeCommander.Application.Preview;

/// <summary>Describes the closed recognized text encodings, independent of native code pages.</summary>
public abstract record TextPreviewEncoding
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();
    private protected TextPreviewEncoding()
    {
    }
    /// <summary>Gets the strict UTF-8 fact.</summary>
    public static TextPreviewEncoding Utf8 { get; } = new TextPreviewEncodingUtf8();
    /// <summary>Gets the BOM-identified strict UTF-16 little-endian fact.</summary>
    public static TextPreviewEncoding Utf16Le { get; } = new TextPreviewEncodingUtf16Le();
    /// <summary>Gets the BOM-identified strict UTF-16 big-endian fact.</summary>
    public static TextPreviewEncoding Utf16Be { get; } = new TextPreviewEncodingUtf16Be();
}
