using System;

namespace NeNeCommander.Application.Preview;

/// <summary>Contains structurally consistent admitted/observed counts and the exact policy used to validate them.</summary>
public sealed record ContentPreviewObservation
{
    private ContentPreviewObservation(ContentPreviewPolicy policy, int payloadBytes, int observedBytes, ContentPreviewReadEnd end)
    {
        Policy = policy;
        PayloadBytes = payloadBytes;
        ObservedBytes = observedBytes;
        End = end;
    }
    /// <summary>Gets the immutable request policy retained for later content compatibility checks.</summary>
    public ContentPreviewPolicy Policy { get; }
    /// <summary>Gets the admitted byte count; the probe byte never belongs to this payload.</summary>
    public int PayloadBytes { get; }
    /// <summary>Gets the actual positive-read byte total, including the sole cap probe when present.</summary>
    public int ObservedBytes { get; }
    /// <summary>Gets the read's EOF/cap fact, independent of display completeness.</summary>
    public ContentPreviewReadEnd End { get; }
    /// <summary>Validates count relationships under the exact request policy; does not certify native provenance.</summary>
    /// <param name="request">Validated request whose policy remains attached to this observation.</param>
    /// <param name="payloadBytes">Admitted count; nonnegative and within the shared cap.</param>
    /// <param name="observedBytes">Actual positive-read total, with the optional unvalidated probe.</param>
    /// <param name="end">EOF or positive cap-probe fact from the owned read.</param>
    /// <returns>Consistent observation or typed rejection without taking any resource ownership.</returns>
    public static ContentPreviewObservationCreation Create(ContentPreviewReadRequest request, int payloadBytes, int observedBytes, ContentPreviewReadEnd end)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(end);
        int cap = request.Policy.MaximumInputBytes;
        bool valid = end switch
        {
            ContentPreviewReadEof => payloadBytes >= 0 && payloadBytes <= cap && observedBytes == payloadBytes,
            ContentPreviewReadByteCap => payloadBytes == cap && observedBytes == cap + 1,
            _ => throw new InvalidOperationException("Unknown preview read-end case.")
        };
        return !valid
            ? new ContentPreviewObservationRejected()
            : new ContentPreviewObservationAccepted(new ContentPreviewObservation(request.Policy, payloadBytes, observedBytes, end));
    }
}
