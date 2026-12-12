namespace NeNeCommander.Application.Preview;

/// <summary>Indicates that the supplied numbers violate the image-preview limits contract.</summary>
public sealed record ImagePreviewLimitsRejected : ImagePreviewLimitsCreation
{
    private protected override void RestrictDerivation()
    {
    }

    internal ImagePreviewLimitsRejected()
    {
    }
}
