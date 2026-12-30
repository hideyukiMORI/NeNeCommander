namespace NeNeCommander.Application.FileOperations;

/// <summary>
/// Identifies one closed request-construction failure.
/// </summary>
public abstract record FileOperationRequestFailureKind
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    /// <summary>Gets the failure for an empty source set.</summary>
    public static FileOperationRequestFailureKind EmptySources { get; } = new EmptySourcesFailure();

    /// <summary>Gets the failure for a source set exceeding the fixed operation boundary.</summary>
    public static FileOperationRequestFailureKind TooManySources { get; } = new TooManySourcesFailure();

    /// <summary>Gets the failure for a null source element.</summary>
    public static FileOperationRequestFailureKind NullSource { get; } = new NullSourceFailure();

    /// <summary>Gets the failure for a duplicate source.</summary>
    public static FileOperationRequestFailureKind DuplicateSource { get; } = new DuplicateSourceFailure();

    /// <summary>Gets the failure for a destination equal to a source.</summary>
    public static FileOperationRequestFailureKind DestinationIsSource { get; } = new DestinationIsSourceFailure();

    /// <summary>Gets the failure for a directory name the domain path rules reject.</summary>
    public static FileOperationRequestFailureKind InvalidName { get; } = new InvalidNameFailure();

    /// <summary>Gets the failure for a source that is a provider root and therefore has no parent to rename it in.</summary>
    public static FileOperationRequestFailureKind SourceIsRoot { get; } = new SourceIsRootFailure();

    /// <summary>Gets the failure for malformed or ambiguous clipboard input.</summary>
    public static FileOperationRequestFailureKind InvalidOffer { get; } = new InvalidOfferFailure();

    /// <summary>Gets the refusal when the clipboard could not be opened during Paste.</summary>
    public static FileOperationRequestFailureKind ClipboardOpenFailed { get; } = new ClipboardOpenFailure();

    /// <summary>Gets the refusal when two available clipboard sequence samples differ during Paste.</summary>
    public static FileOperationRequestFailureKind ClipboardChanged { get; } = new ClipboardChangedFailure();

    /// <summary>Gets the refusal when Paste could not confirm the session's single-use Cut.</summary>
    public static FileOperationRequestFailureKind CutNotRetained { get; } = new CutNotRetainedFailure();

    /// <summary>Gets the refusal for a Move offered outside the private Cut session.</summary>
    public static FileOperationRequestFailureKind ExternalMoveUnsupported { get; } = new ExternalMoveUnsupportedFailure();

    private sealed record CutNotRetainedFailure : FileOperationRequestFailureKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record ExternalMoveUnsupportedFailure : FileOperationRequestFailureKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record ClipboardChangedFailure : FileOperationRequestFailureKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record ClipboardOpenFailure : FileOperationRequestFailureKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private sealed record InvalidOfferFailure : FileOperationRequestFailureKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }

    private FileOperationRequestFailureKind()
    {
    }

    private sealed record EmptySourcesFailure : FileOperationRequestFailureKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record TooManySourcesFailure : FileOperationRequestFailureKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record NullSourceFailure : FileOperationRequestFailureKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record DuplicateSourceFailure : FileOperationRequestFailureKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record DestinationIsSourceFailure : FileOperationRequestFailureKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record InvalidNameFailure : FileOperationRequestFailureKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
    private sealed record SourceIsRootFailure : FileOperationRequestFailureKind
    {
        private protected override void RestrictDerivation()
        {
        }
    }
}
