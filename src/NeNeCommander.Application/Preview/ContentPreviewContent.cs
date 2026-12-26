using System;

namespace NeNeCommander.Application.Preview;

/// <summary>Contains interpreted facts; an image result aliases one explicit resource lifetime.</summary>
public abstract record ContentPreviewContent
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();
    private protected ContentPreviewContent()
    {
    }
    /// <summary>Creates immutable supported text; syntax is validated, while request compatibility is checked by Observed.</summary>
    /// <param name="text">Strict display text with whole scalar values and permitted controls.</param>
    /// <param name="encoding">Recognized encoding fact from the interpreter.</param>
    /// <param name="displayEnd">Display completion fact, independent of read EOF.</param>
    /// <returns>Text facts without a resource owner.</returns>
    /// <exception cref="ArgumentException">The trusted producer supplied invalid display syntax.</exception>
    public static ContentPreviewContent Text(string text, TextPreviewEncoding encoding, TextPreviewDisplayEnd displayEnd)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(encoding);
        ArgumentNullException.ThrowIfNull(displayEnd);
        PreviewTextValidation.RequireSyntax(text);
        return new ContentPreviewText(text, encoding, displayEnd);
    }
    /// <summary>Describes one provisional image lease without taking ownership or copying pixels.</summary>
    /// <param name="lease">Caller-owned live lease; transfer occurs only after a completed read result returns.</param>
    /// <returns>Image facts aliasing the same lease; the caller retains ownership on construction failure.</returns>
    public static ContentPreviewContent Image(PreviewImageLease lease)
    {
        ArgumentNullException.ThrowIfNull(lease);
        lease.RequireLive();
        return new ContentPreviewImage(lease);
    }
    /// <summary>Gets the recognized prefix insufficient to identify interpretation fact, without content or resources.</summary>
    public static ContentPreviewContent IncompleteSignature { get; } = new ContentPreviewIncompleteSignature();
    /// <summary>Gets the supported strict text validation refusal fact, without content or resources.</summary>
    public static ContentPreviewContent TextInvalid { get; } = new ContentPreviewTextInvalid();
    /// <summary>Gets the recognized binary control-content refusal fact, without content or resources.</summary>
    public static ContentPreviewContent TextBinary { get; } = new ContentPreviewTextBinary();
    /// <summary>Gets the unadmitted encoding refusal fact, without content or resources.</summary>
    public static ContentPreviewContent TextUnsupportedEncoding { get; } = new ContentPreviewTextUnsupportedEncoding();
    /// <summary>Gets the recognized image stopped at the actual input-byte cap fact, without content or resources.</summary>
    public static ContentPreviewContent ImageInputLimit { get; } = new ContentPreviewImageInputLimit();
    /// <summary>Gets the parser-proven invalid admitted image fact, without content or resources.</summary>
    public static ContentPreviewContent ImageInvalid { get; } = new ContentPreviewImageInvalid();
    /// <summary>Gets the unadmitted image variant without asserting corruption fact, without content or resources.</summary>
    public static ContentPreviewContent ImageUnadmitted { get; } = new ContentPreviewImageUnadmitted();
    /// <summary>Gets the image dimension limit fact, without content or resources.</summary>
    public static ContentPreviewContent ImageDimensionLimit { get; } = new ContentPreviewImageDimensionLimit();
    /// <summary>Gets the image pixel-count limit fact, without content or resources.</summary>
    public static ContentPreviewContent ImagePixelLimit { get; } = new ContentPreviewImagePixelLimit();
    /// <summary>Gets the encoded image chunk-count limit fact, without content or resources.</summary>
    public static ContentPreviewContent ImageChunkLimit { get; } = new ContentPreviewImageChunkLimit();
    /// <summary>Gets the reviewed native payload-call refusal fact, without content or resources.</summary>
    public static ContentPreviewContent ImageDecoderRefused { get; } = new ContentPreviewImageDecoderRefused();
    /// <summary>Gets the native output disagreement with validated image facts fact, without content or resources.</summary>
    public static ContentPreviewContent ImageMismatch { get; } = new ContentPreviewImageMismatch();
}
