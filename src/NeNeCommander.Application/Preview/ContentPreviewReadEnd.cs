namespace NeNeCommander.Application.Preview;

/// <summary>Describes the actual read termination; it does not describe text truncation.</summary>
public abstract record ContentPreviewReadEnd
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();
    private protected ContentPreviewReadEnd()
    {
    }
    /// <summary>Gets a fact that the held read returned zero after the admitted bytes.</summary>
    public static ContentPreviewReadEnd Eof { get; } = new ContentPreviewReadEof();
    /// <summary>Gets a fact that the held read returned one additional unvalidated byte beyond its cap.</summary>
    public static ContentPreviewReadEnd ByteCap { get; } = new ContentPreviewReadByteCap();
}
