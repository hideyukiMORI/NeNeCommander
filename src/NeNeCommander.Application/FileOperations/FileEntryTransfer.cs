using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Immutable transfer annotations attached to the same frozen provider entry facts.</summary>
internal sealed record FileEntryTransfer
{
    private FileEntryTransfer(FileSystemPath? target, TransferConflictChoice? choice, TransferDirectoryWork? directoryWork)
    {
        Target = target;
        Choice = choice;
        DirectoryWork = directoryWork;
    }

    internal FileSystemPath? Target { get; }
    internal TransferConflictChoice? Choice { get; }
    internal TransferDirectoryWork? DirectoryWork { get; }

    internal static FileEntryTransfer Create(FileSystemPath? target, TransferConflictChoice? choice, TransferDirectoryWork? directoryWork)
    {
        return new FileEntryTransfer(target, choice, directoryWork);
    }
}
