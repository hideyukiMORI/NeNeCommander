using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Tests;

/// <summary>Owns one original source tree with matching, new and destination-only children.</summary>
internal sealed class DirectoryMergeEvidenceTestContext
{
    internal DirectoryMergeEvidenceTestContext()
    {
        TransferDirectoryEntry child = DirectoryMergeTestContext.Directory(@"C:\source\child");
        TransferDirectoryEntry newChild = DirectoryMergeTestContext.Directory(@"C:\source\new");
        SourceRoot = DirectoryMergeTestContext.Contents(@"C:\source", child, newChild,
            DirectoryMergeTestContext.File(@"C:\source\file.txt"));
        SourceChild = TransferDirectorySnapshot.Create(child.Entry,
            [DirectoryMergeTestContext.File(@"C:\source\child\nested.txt")]);
        SourceNew = TransferDirectorySnapshot.Create(newChild.Entry, []);
        Source = TransferSourceTree.Create([SourceRoot, SourceChild, SourceNew]);
        TransferDirectoryEntry targetChild = DirectoryMergeTestContext.Directory(@"D:\destination\source\child");
        TargetRoot = DirectoryMergeTestContext.Contents(@"D:\destination\source", targetChild,
            DirectoryMergeTestContext.File(@"D:\destination\source\keep.txt"),
            DirectoryMergeTestContext.File(@"D:\destination\source\new"));
        TargetChild = TransferDirectorySnapshot.Create(targetChild.Entry,
            [DirectoryMergeTestContext.File(@"D:\destination\source\child\nested.txt"),
                DirectoryMergeTestContext.Directory(@"D:\destination\source\child\retained")]);
        Root = TransferMergeDirectory.Create(SourceRoot, TargetRoot);
        Child = TransferMergeDirectory.Create(SourceChild, TargetChild);
    }

    internal TransferSourceTree Source { get; }
    internal TransferDirectorySnapshot SourceRoot { get; }
    internal TransferDirectorySnapshot SourceChild { get; }
    internal TransferDirectorySnapshot SourceNew { get; }
    internal TransferDirectorySnapshot TargetRoot { get; }
    internal TransferDirectorySnapshot TargetChild { get; }
    internal TransferMergeDirectory Root { get; }
    internal TransferMergeDirectory Child { get; }
}
