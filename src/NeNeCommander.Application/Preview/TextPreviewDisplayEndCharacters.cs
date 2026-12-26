namespace NeNeCommander.Application.Preview;

/// <summary>Represents the character-limited display fact.</summary>
public sealed record TextPreviewDisplayEndCharacters : TextPreviewDisplayEnd
{
    private protected override void RestrictDerivation()
    {
    }
    internal TextPreviewDisplayEndCharacters()
    {
    }
}
