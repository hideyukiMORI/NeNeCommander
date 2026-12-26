namespace NeNeCommander.Application.Preview;

/// <summary>Contains explicit owned cancellation without resources.</summary>
public sealed record ContentPreviewReadCancelled : ContentPreviewReadOutcome
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewReadCancelled()
    {
    }
}
