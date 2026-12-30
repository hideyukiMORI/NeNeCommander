using System;

namespace NeNeCommander.Application.Preview;

/// <summary>Contains one shared input cap and immutable text/image limits; no allocation is guaranteed.</summary>
public sealed record ContentPreviewPolicy
{
    private ContentPreviewPolicy(int maximumInputBytes, TextPreviewLimits text, ImagePreviewLimits image)
    {
        MaximumInputBytes = maximumInputBytes;
        Text = text;
        Image = image;
    }
    /// <summary>Gets the positive payload-byte cap, leaving room for one unvalidated probe byte.</summary>
    public int MaximumInputBytes { get; }
    /// <summary>Gets the validated display limits shared by this request.</summary>
    public TextPreviewLimits Text { get; }
    /// <summary>Gets the validated image limits shared by this request.</summary>
    public ImagePreviewLimits Image { get; }
    /// <summary>Validates input-count representability without changing the supplied child limits.</summary>
    /// <param name="maximumInputBytes">Positive payload cap strictly smaller than Int32.MaxValue.</param>
    /// <param name="text">Validated display limits.</param>
    /// <param name="image">Validated image limits.</param>
    /// <returns>One validated policy or a typed input-cap rejection.</returns>
    public static ContentPreviewPolicyCreation Create(int maximumInputBytes, TextPreviewLimits text, ImagePreviewLimits image)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(image);
        return maximumInputBytes is < 1 or int.MaxValue
            ? new ContentPreviewPolicyRejected()
            : new ContentPreviewPolicyAccepted(new ContentPreviewPolicy(maximumInputBytes, text, image));
    }
}
