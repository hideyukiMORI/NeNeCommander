using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Supplies explicit synthetic entry observations without filesystem state.</summary>
internal static class DirectoryMergeTestContext
{
    internal static VerifiedEntrySnapshot Entry(string path)
    {
        FileSystemPath location = GatewayTestContext.ParsePath(path);
        FileIdentity identity = ((FileIdentityAccepted)FileIdentity.Parse("full:" + path)).Identity;
        return VerifiedEntrySnapshot.Create(location, identity, FileObjectIdentity.Create("object:" + path));
    }

    internal static TransferDirectoryEntry File(string path)
    {
        return TransferDirectoryEntry.Create(Entry(path), DirectoryEntryKind.File);
    }

    internal static TransferDirectoryEntry Directory(string path)
    {
        return TransferDirectoryEntry.Create(Entry(path), DirectoryEntryKind.Directory);
    }

    internal static TransferDirectorySnapshot Contents(string path, params TransferDirectoryEntry[] children)
    {
        return TransferDirectorySnapshot.Create(Entry(path), children);
    }
}
