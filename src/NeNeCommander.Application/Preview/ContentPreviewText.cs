namespace NeNeCommander.Application.Preview;

/// <summary>Contains immutable strict display text and its independent encoding/display-end facts.</summary>
public sealed record ContentPreviewText : ContentPreviewContent
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewText(string text, TextPreviewEncoding encoding, TextPreviewDisplayEnd displayEnd)
    {
        Text = text;
        Encoding = encoding;
        DisplayEnd = displayEnd;
    }
    /// <summary>Gets immutable display text, with no refused partial payload.</summary>
    public new string Text { get; }
    /// <summary>Gets the recognized strict encoding.</summary>
    public TextPreviewEncoding Encoding { get; }
    /// <summary>Gets display completeness; Full alone does not imply input EOF.</summary>
    public TextPreviewDisplayEnd DisplayEnd { get; }
}
