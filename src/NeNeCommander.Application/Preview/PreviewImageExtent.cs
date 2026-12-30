using System;

namespace NeNeCommander.Application.Preview;

/// <summary>Contains one positive admitted image extent and its exact tightly packed RGBA8 byte length.</summary>
public sealed record PreviewImageExtent
{
    private PreviewImageExtent(int width, int height, int byteLength)
    {
        Width = width;
        Height = height;
        ByteLength = byteLength;
    }

    /// <summary>Gets the positive width in pixels.</summary>
    public int Width { get; }

    /// <summary>Gets the positive height in pixels.</summary>
    public int Height { get; }

    /// <summary>Gets the exact width times height times four, representable as Int32.</summary>
    public int ByteLength { get; }

    /// <summary>Validates an extent against the same admitted image policy before storage is allocated.</summary>
    /// <param name="limits">Validated policy limits.</param>
    /// <param name="width">Proposed width in pixels.</param>
    /// <param name="height">Proposed height in pixels.</param>
    /// <returns>A validated extent or typed rejection.</returns>
    public static PreviewImageExtentCreation Create(ImagePreviewLimits limits, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(limits);
        if (width < 1 || height < 1 || width > limits.MaximumDimension || height > limits.MaximumDimension)
        {
            return new PreviewImageExtentRejected();
        }
        long pixels = (long)width * height;
        return pixels > limits.MaximumPixels
            ? new PreviewImageExtentRejected()
            : new PreviewImageExtentAccepted(new PreviewImageExtent(width, height, checked((int)pixels * 4)));
    }
}
