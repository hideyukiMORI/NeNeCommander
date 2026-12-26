namespace NeNeCommander.Application.Preview;

/// <summary>Contains validated immutable image-preview limits.</summary>
public sealed record ImagePreviewLimitsAccepted : ImagePreviewLimitsCreation
{
    private protected override void RestrictDerivation()
    {
    }

    internal ImagePreviewLimitsAccepted(ImagePreviewLimits value)
    {
        Limits = value;
    }

    /// <summary>Gets the validated limits.</summary>
    public ImagePreviewLimits Limits { get; }
}
