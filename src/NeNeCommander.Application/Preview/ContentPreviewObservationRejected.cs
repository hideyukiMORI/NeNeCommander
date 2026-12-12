namespace NeNeCommander.Application.Preview;

/// <summary>Indicates structural rejection; no content or resource ownership is transferred.</summary>
public sealed record ContentPreviewObservationRejected : ContentPreviewObservationCreation
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewObservationRejected()
    {
    }
}
