using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Protects every original and reserved directory-plan member before overwrite preparation creates any artifact.</summary>
internal sealed class WindowsTransferArtifactReservations
{
    private readonly ImmutableHashSet<FileSystemPath> _paths;

    private WindowsTransferArtifactReservations(ImmutableHashSet<FileSystemPath> paths)
    {
        _paths = paths;
    }

    internal static WindowsTransferArtifactReservations Empty { get; } = new(ImmutableHashSet.Create<FileSystemPath>(FileSystemPathIdentityComparer.Instance));

    internal static WindowsTransferArtifactReservations FromPlan(TransferDirectoryPlan plan)
    {
        HashSet<FileSystemPath> paths = new(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectorySnapshot source in plan.Source.Directories)
        {
            Add(paths, source);
        }
        foreach (TransferDirectoryPlanEntry entry in plan.Entries)
        {
            _ = paths.Add(entry.Target);
        }
        if (plan.Evidence is TransferDirectoryMergeEvidence evidence)
        {
            foreach (TransferMergeDirectory binding in evidence.Directories)
            {
                Add(paths, binding.Target);
            }
        }
        return new WindowsTransferArtifactReservations(paths.ToImmutableHashSet(FileSystemPathIdentityComparer.Instance));
    }

    internal void RequireSeparate(WindowsTransferArtifactNames names)
    {
        if (_paths.Contains(names.Recovery) || _paths.Contains(names.OriginalBackup) || _paths.Contains(names.PreparedContent))
        {
            throw new IOException("An overwrite preparation candidate collides with an original or reserved plan member.");
        }
    }

    private static void Add(HashSet<FileSystemPath> paths, TransferDirectorySnapshot directory)
    {
        _ = paths.Add(directory.Entry.Path);
        foreach (TransferDirectoryEntry child in directory.Children)
        {
            _ = paths.Add(child.Entry.Path);
        }
    }
}
