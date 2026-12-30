namespace NeNeCommander.Application.Preview;

/// <summary>Contains validated immutable observation.</summary>
public sealed record ContentPreviewObservationAccepted : ContentPreviewObservationCreation
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewObservationAccepted(ContentPreviewObservation value)
    {
        Observation = value;
    }
    /// <summary>Gets the validated observation.</summary>
    public ContentPreviewObservation Observation { get; }
}
