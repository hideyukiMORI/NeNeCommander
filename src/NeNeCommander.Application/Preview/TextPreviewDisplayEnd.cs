namespace NeNeCommander.Application.Preview;

/// <summary>Describes display truncation independently of the actual input EOF or byte cap.</summary>
public abstract record TextPreviewDisplayEnd
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();
    private protected TextPreviewDisplayEnd()
    {
    }
    /// <summary>Gets the whole admitted display fact.</summary>
    public static TextPreviewDisplayEnd Full { get; } = new TextPreviewDisplayEndFull();
    /// <summary>Gets the character-limited display fact.</summary>
    public static TextPreviewDisplayEnd Characters { get; } = new TextPreviewDisplayEndCharacters();
    /// <summary>Gets the logical-line-limited display fact.</summary>
    public static TextPreviewDisplayEnd Lines { get; } = new TextPreviewDisplayEndLines();
}
