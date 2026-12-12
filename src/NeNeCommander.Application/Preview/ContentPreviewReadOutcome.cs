using System;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Preview;

/// <summary>Represents a completed held observation, target refusal, explicit owned cancellation or normalized filesystem failure.</summary>
public abstract record ContentPreviewReadOutcome
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();
    private protected ContentPreviewReadOutcome()
    {
    }
    /// <summary>Constructs compatible observed facts without copying or prematurely retiring a provisional lease.</summary>
    /// <param name="observation">Counts and policy from the same completed held read.</param>
    /// <param name="content">Interpreted facts derived from that read; an image lease remains provisional until task return.</param>
    /// <returns>A result whose record copies alias the same image lifetime.</returns>
    /// <exception cref="ArgumentException">Trusted producers supplied incompatible facts; ownership remains with the caller.</exception>
    /// <exception cref="ObjectDisposedException">The image lease had already retired at validation; ownership is not revived.</exception>
    public static ContentPreviewReadOutcome Observed(ContentPreviewObservation observation, ContentPreviewContent content)
    {
        ArgumentNullException.ThrowIfNull(observation);
        ArgumentNullException.ThrowIfNull(content);
        PreviewContentCompatibility.Require(observation, content);
        return new ContentPreviewReadObserved(observation, content);
    }
    /// <summary>Creates a target refusal without fabricating byte counts, content, availability or historical identity.</summary>
    /// <param name="reason">Validated root syntax or an actual owned filesystem admission fact.</param>
    /// <returns>A target refusal without resources.</returns>
    public static ContentPreviewReadOutcome NotApplicable(ContentPreviewTargetReason reason)
    {
        ArgumentNullException.ThrowIfNull(reason);
        return new ContentPreviewReadNotApplicable(reason);
    }
    /// <summary>Creates explicit owned cancellation only after resources retire; independent faults must still escape.</summary>
    /// <returns>A cancellation without content or resources.</returns>
    public static ContentPreviewReadOutcome Cancelled()
    {
        return new ContentPreviewReadCancelled();
    }
    /// <summary>Creates a normalized filesystem/provider refusal, never an arbitrary callback or decoder failure.</summary>
    /// <param name="failure">Existing canonical failure kind established by the fixed adapter boundary.</param>
    /// <returns>A failure without content or resources.</returns>
    public static ContentPreviewReadOutcome Failed(FileOperationFailureKind failure)
    {
        ArgumentNullException.ThrowIfNull(failure);
        return new ContentPreviewReadFailed(failure);
    }
}
