namespace NeNeCommander.Application.Preview;

/// <summary>Contains validated immutable policy.</summary>
public sealed record ContentPreviewPolicyAccepted : ContentPreviewPolicyCreation
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewPolicyAccepted(ContentPreviewPolicy value)
    {
        Policy = value;
    }
    /// <summary>Gets the validated policy.</summary>
    public ContentPreviewPolicy Policy { get; }
}
