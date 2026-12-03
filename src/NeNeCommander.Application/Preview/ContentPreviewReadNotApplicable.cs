namespace NeNeCommander.Application.Preview;

/// <summary>Contains an admitted target refusal without content, a read observation or a resource lease.</summary>
public sealed record ContentPreviewReadNotApplicable : ContentPreviewReadOutcome
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewReadNotApplicable(ContentPreviewTargetReason reason)
    {
        Reason = reason;
    }
    /// <summary>Gets the bounded refusal facts; only Root is a syntactic fact independent of filesystem observation.</summary>
    public ContentPreviewTargetReason Reason { get; }
}
