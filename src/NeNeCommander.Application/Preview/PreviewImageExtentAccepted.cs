namespace NeNeCommander.Application.Preview;

/// <summary>Contains validated immutable image-preview extent.</summary>
public sealed record PreviewImageExtentAccepted : PreviewImageExtentCreation
{
    private protected override void RestrictDerivation()
    {
    }

    internal PreviewImageExtentAccepted(PreviewImageExtent value)
    {
        Extent = value;
    }

    /// <summary>Gets the validated extent.</summary>
    public PreviewImageExtent Extent { get; }
}
