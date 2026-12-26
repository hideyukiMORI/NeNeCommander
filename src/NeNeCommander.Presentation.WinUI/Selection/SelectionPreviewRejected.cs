using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed record SelectionPreviewRejected : SelectionPreviewObservation
{
    internal SelectionPreviewRejected(FileOperationFailureKind failure)
    {
        Failure = failure;
    }

    internal FileOperationFailureKind Failure { get; }
}
