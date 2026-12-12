namespace NeNeCommander.Application.Preview;

/// <summary>Contains validated immutable limits.</summary>
public sealed record TextPreviewLimitsAccepted : TextPreviewLimitsCreation
{
    private protected override void RestrictDerivation()
    {
    }
    internal TextPreviewLimitsAccepted(TextPreviewLimits value)
    {
        Limits = value;
    }
    /// <summary>Gets the validated limits.</summary>
    public TextPreviewLimits Limits { get; }
}
