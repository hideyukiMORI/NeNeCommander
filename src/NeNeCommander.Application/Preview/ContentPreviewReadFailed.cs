using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Preview;

/// <summary>Contains normalized filesystem/provider failure.</summary>
public sealed record ContentPreviewReadFailed : ContentPreviewReadOutcome
{
    private protected override void RestrictDerivation()
    {
    }
    internal ContentPreviewReadFailed(FileOperationFailureKind failure)
    {
        Failure = failure;
    }
    /// <summary>Gets the immutable failure facts; image ownership follows the single lease.</summary>
    public FileOperationFailureKind Failure { get; }
}
