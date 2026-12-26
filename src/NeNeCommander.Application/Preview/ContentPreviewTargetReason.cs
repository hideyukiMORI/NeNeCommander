namespace NeNeCommander.Application.Preview;

/// <summary>Explains why an admitted request has no applicable content-read route; it does not prove existence.</summary>
public abstract record ContentPreviewTargetReason
{
    private protected abstract void RestrictDerivation();
    private ContentPreviewTargetReason()
    {
    }
    /// <summary>A validated provider-root path cannot name file content. No filesystem observation is implied.</summary>
    public static ContentPreviewTargetReason Root { get; } = new RootReason();
    /// <summary>The owned filesystem boundary observed a directory at the requested terminal entry.</summary>
    public static ContentPreviewTargetReason Directory { get; } = new DirectoryReason();
    /// <summary>The owned boundary observed an excluded shape in the entry or an ancestor; this does not identify a symbolic link.</summary>
    public static ContentPreviewTargetReason ExcludedPath { get; } = new ExcludedPathReason();
    private sealed record RootReason : ContentPreviewTargetReason
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record DirectoryReason : ContentPreviewTargetReason
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record ExcludedPathReason : ContentPreviewTargetReason
    {
        private protected override void RestrictDerivation()
        {
        }
    }
}
