namespace NeNeCommander.Application.Preview;

/// <summary>Contains positive image limits; these structural bounds do not select product defaults.</summary>
public sealed record ImagePreviewLimits
{
    private ImagePreviewLimits(int maximumDimension, int maximumPixels, int maximumChunks)
    {
        MaximumDimension = maximumDimension;
        MaximumPixels = maximumPixels;
        MaximumChunks = maximumChunks;
    }

    /// <summary>Gets the greatest admitted width or height in pixels.</summary>
    public int MaximumDimension { get; }

    /// <summary>Gets the greatest admitted pixel count, leaving room for an exact RGBA byte length.</summary>
    public int MaximumPixels { get; }

    /// <summary>Gets the positive admitted encoded-chunk count.</summary>
    public int MaximumChunks { get; }

    /// <summary>Validates structural storage limits without allocating image storage.</summary>
    /// <param name="maximumDimension">Positive greatest width or height.</param>
    /// <param name="maximumPixels">Positive pixel count no greater than one quarter of Int32.MaxValue.</param>
    /// <param name="maximumChunks">Positive encoded-chunk count.</param>
    /// <returns>Validated limits or a typed numeric rejection.</returns>
    public static ImagePreviewLimitsCreation Create(int maximumDimension, int maximumPixels, int maximumChunks)
    {
        return maximumDimension < 1 || maximumPixels < 1 || maximumPixels > int.MaxValue / 4 || maximumChunks < 1
            ? new ImagePreviewLimitsRejected()
            : new ImagePreviewLimitsAccepted(new ImagePreviewLimits(maximumDimension, maximumPixels, maximumChunks));
    }
}
