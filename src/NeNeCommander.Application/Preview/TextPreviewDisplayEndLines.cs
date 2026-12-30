namespace NeNeCommander.Application.Preview;

/// <summary>Represents the logical-line-limited display fact.</summary>
public sealed record TextPreviewDisplayEndLines : TextPreviewDisplayEnd
{
    private protected override void RestrictDerivation()
    {
    }
    internal TextPreviewDisplayEndLines()
    {
    }
}
