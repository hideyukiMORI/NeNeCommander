namespace NeNeCommander.Application.Preview;

/// <summary>Contains positive display limits without selecting product defaults.</summary>
public sealed record TextPreviewLimits
{
    private TextPreviewLimits(int maximumCharacters, int maximumLines)
    {
        MaximumCharacters = maximumCharacters;
        MaximumLines = maximumLines;
    }
    /// <summary>Gets the maximum displayed UTF-16 code-unit count; scalar values must remain whole.</summary>
    public int MaximumCharacters { get; }
    /// <summary>Gets the maximum logical-line count, with CRLF counted as one separator.</summary>
    public int MaximumLines { get; }
    /// <summary>Validates positive limits without allocating display storage.</summary>
    /// <param name="maximumCharacters">Positive UTF-16 code-unit limit.</param>
    /// <param name="maximumLines">Positive logical-line limit.</param>
    /// <returns>Validated limits or typed numeric rejection.</returns>
    public static TextPreviewLimitsCreation Create(int maximumCharacters, int maximumLines)
    {
        return maximumCharacters < 1 || maximumLines < 1
            ? new TextPreviewLimitsRejected()
            : new TextPreviewLimitsAccepted(new TextPreviewLimits(maximumCharacters, maximumLines));
    }
}
