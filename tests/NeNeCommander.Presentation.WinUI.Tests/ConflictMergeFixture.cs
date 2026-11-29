using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Creates complete original directory bindings with matched files, nested pairs and destination-only entries.</summary>
internal static class ConflictMergeFixture
{
    internal static TransferConflict Conflict(string name)
    {
        string sourcePath = "C:/left/" + name;
        string targetPath = "D:/right/" + name;
        TransferDirectorySnapshot sourceChild = TransferDirectorySnapshot.Create(Entry(sourcePath + "/nested"), []);
        TransferDirectorySnapshot source = TransferDirectorySnapshot.Create(Entry(sourcePath),
            [TransferDirectoryEntry.Create(sourceChild.Entry, DirectoryEntryKind.Directory), Child(sourcePath + "/file", DirectoryEntryKind.File)]);
        TransferDirectorySnapshot targetChild = TransferDirectorySnapshot.Create(Entry(targetPath + "/nested"),
            [Child(targetPath + "/nested/retained.txt", DirectoryEntryKind.File)]);
        TransferDirectorySnapshot target = TransferDirectorySnapshot.Create(Entry(targetPath),
            [TransferDirectoryEntry.Create(targetChild.Entry, DirectoryEntryKind.Directory), Child(targetPath + "/FILE", DirectoryEntryKind.File),
                Child(targetPath + "/extra-folder", DirectoryEntryKind.Directory)]);
        TransferSourceTree tree = TransferSourceTree.Create([source, sourceChild]);
        TransferDirectoryMergeEvidence evidence = TransferDirectoryMergeEvidence.Create(tree,
            [TransferMergeDirectory.Create(source, target), TransferMergeDirectory.Create(sourceChild, targetChild)]);
        FileEntrySnapshot snapshot = FileEntrySnapshot.Create(source.Entry.Path, source.Entry.Identity, DeletionCapability.NotRequested, source.Entry.ObjectIdentity);
        return TransferConflict.Create(snapshot, TransferConflictTarget.Create(target.Entry.Path,
            TransferOverwriteCapability.Unavailable(TransferOverwriteUnavailableReason.Folder), evidence), DualPaneTestContext.ParsePath(targetPath + " (2)"));
    }

    private static TransferDirectoryEntry Child(string path, DirectoryEntryKind kind)
    {
        return TransferDirectoryEntry.Create(Entry(path), kind);
    }

    private static VerifiedEntrySnapshot Entry(string path)
    {
        FileIdentity identity = Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse(path)).Identity;
        return VerifiedEntrySnapshot.Create(DualPaneTestContext.ParsePath(path), identity, FileObjectIdentity.Create(path));
    }
}
