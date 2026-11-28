using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Supplies original empty-directory conflicts with distinct source and target objects.</summary>
internal static class DirectoryMergeConflictTestContext
{
    internal static TransferConflict Conflict(string name)
    {
        TransferDirectorySnapshot source = DirectoryMergeTestContext.Contents(@"C:\source\" + name);
        TransferDirectorySnapshot target = DirectoryMergeTestContext.Contents(@"D:\destination\" + name);
        TransferDirectoryMergeEvidence evidence = TransferDirectoryMergeEvidence.Create(
            TransferSourceTree.Create([source]), [TransferMergeDirectory.Create(source, target)]);
        return TransferConflict.Create(FileEntrySnapshot.Create(source.Entry.Path, source.Entry.Identity, DeletionCapability.NotRequested),
            TransferConflictTarget.Create(target.Entry.Path, TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Folder), evidence),
            GatewayTestContext.ParsePath(@"D:\destination\" + name + " (2)"));
    }
}
