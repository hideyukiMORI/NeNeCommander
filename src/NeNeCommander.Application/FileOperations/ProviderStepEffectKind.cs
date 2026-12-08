namespace NeNeCommander.Application.FileOperations;

/// <summary>
/// Identifies a confirmed provider effect or explicit native-copy uncertainty independently of step completion.
/// </summary>
public abstract record ProviderStepEffectKind
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    /// <summary>
    /// Gets the effect indicating that the copy target entry now exists but its contents may be
    /// incomplete because the copy step failed.
    /// </summary>
    public static ProviderStepEffectKind CopyTargetCreated { get; } = new CopyTargetCreatedEffect();

    /// <summary>Gets uncertainty entered before an exclusive native copy that did not establish whether a partial target was created.</summary>
    public static ProviderStepEffectKind CopyTargetCreationUncertain { get; } = new CopyTargetCreationUncertainEffect();

    /// <summary>Gets a confirmed recycle recorded by the provider.</summary>
    public static ProviderStepEffectKind Recycled { get; } = new RecycledEffect();

    /// <summary>Gets confirmed descendant removal before verified source deletion stopped.</summary>
    public static ProviderStepEffectKind SourcePartiallyDeleted { get; } = new SourcePartiallyDeletedEffect();

    /// <summary>Gets confirmed removal of the exact source entry named by one directory-child receipt.</summary>
    public static ProviderStepEffectKind SourceEntryRemoved { get; } = new SourceEntryRemovedEffect();

    private ProviderStepEffectKind()
    {
    }

    private sealed record CopyTargetCreatedEffect : ProviderStepEffectKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record CopyTargetCreationUncertainEffect : ProviderStepEffectKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record RecycledEffect : ProviderStepEffectKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SourcePartiallyDeletedEffect : ProviderStepEffectKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SourceEntryRemovedEffect : ProviderStepEffectKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }

}
