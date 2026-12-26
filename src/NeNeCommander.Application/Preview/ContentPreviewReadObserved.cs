namespace NeNeCommander.Application.Preview;

/// <summary>Contains observed read and compatible interpretation.</summary>
public sealed record ContentPreviewReadObserved : ContentPreviewReadOutcome
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewReadObserved(ContentPreviewObservation observation, ContentPreviewContent content)
    {
        Observation = observation;
        Content = content;
    }
    /// <summary>Gets the immutable observation facts; image ownership follows the single lease.</summary>
    public ContentPreviewObservation Observation { get; }
    /// <summary>Gets the immutable content facts; image ownership follows the single lease.</summary>
    public ContentPreviewContent Content { get; }
}
