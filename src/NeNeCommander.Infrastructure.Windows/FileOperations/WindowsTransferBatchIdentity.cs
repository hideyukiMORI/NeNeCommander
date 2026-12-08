using System.Collections.Generic;
using System.IO;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Rejects overlapping selected trees and source/target object aliases before any batch effect.</summary>
internal sealed class WindowsTransferBatchIdentity
{
    private readonly Dictionary<FileSystemPath, VerifiedEntrySnapshot> _sources = new(FileSystemPathIdentityComparer.Instance);
    private readonly Dictionary<FileObjectIdentity, FileSystemPath> _sourceObjects = [];
    private readonly Dictionary<FileObjectIdentity, FileSystemPath> _targetObjects = [];

    internal static void RequireSeparateRoots(IReadOnlyList<FileEntrySnapshot> sources, WindowsLocalPath destination)
    {
        for (int index = 0; index < sources.Count; index++)
        {
            RequireSeparatePaths(sources[index].Path, destination);
            for (int other = 0; other < index; other++)
            {
                RequireSeparatePaths(sources[index].Path, sources[other].Path);
            }
        }
    }

    internal void AddSource(TransferSourceTree source)
    {
        foreach (TransferDirectorySnapshot directory in source.Directories)
        {
            AddSource(directory.Entry);
            foreach (TransferDirectoryEntry child in directory.Children)
            {
                AddSource(child.Entry);
            }
        }
    }

    internal void AddSource(VerifiedEntrySnapshot source)
    {
        if (_sources.TryGetValue(source.Path, out VerifiedEntrySnapshot? existing))
        {
            WindowsTransferDirectoryObservation.RequireEntry(existing, source);
            return;
        }
        if (!_sourceObjects.TryAdd(source.ObjectIdentity, source.Path))
        {
            throw new IOException("A selected batch repeats one source object at different paths.");
        }
        _sources.Add(source.Path, source);
    }

    internal void RequireTarget(TransferDirectorySnapshot target)
    {
        RequireTarget(target.Entry);
        foreach (TransferDirectoryEntry child in target.Children)
        {
            RequireTarget(child.Entry);
        }
    }

    internal void RequireTarget(VerifiedEntrySnapshot target)
    {
        if (_sources.ContainsKey(target.Path) || _sourceObjects.ContainsKey(target.ObjectIdentity) ||
            (_targetObjects.TryGetValue(target.ObjectIdentity, out FileSystemPath? previous) &&
                !FileSystemPathIdentityComparer.Instance.Equals(previous, target.Path)))
        {
            throw new IOException("A batch target aliases an original source or another target path.");
        }
        _targetObjects[target.ObjectIdentity] = target.Path;
    }

    private static void RequireSeparatePaths(FileSystemPath first, FileSystemPath second)
    {
        if (ProviderPathContainment.Evaluate(first, second) is ContainedPath || ProviderPathContainment.Evaluate(second, first) is ContainedPath)
        {
            throw new IOException("Qualified directory batches require disjoint source roots and destination region.");
        }
    }
}
