using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Observes complete original source trees and only relevant existing target containers without recursive calls.</summary>
internal sealed class WindowsTransferTreeObservation
{
    private readonly WindowsDriveBoundary _driveBoundary;

    internal WindowsTransferTreeObservation(WindowsDriveBoundary driveBoundary)
    {
        ArgumentNullException.ThrowIfNull(driveBoundary);
        _driveBoundary = driveBoundary;
    }

    internal TransferSourceTree CaptureSource(FileEntrySnapshot source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        TransferDirectorySnapshot root = CaptureDirectory(source.Path, cancellationToken);
        if (root.Entry.Identity != source.Identity)
        {
            throw new IOException("The original source root changed before tree observation.");
        }
        List<TransferDirectorySnapshot> directories = [root];
        for (int index = 0; index < directories.Count; index++)
        {
            foreach (TransferDirectoryEntry child in directories[index].Children)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (child.Kind == DirectoryEntryKind.Directory)
                {
                    TransferDirectorySnapshot directory = CaptureDirectory(child.Entry.Path, cancellationToken);
                    WindowsTransferDirectoryObservation.RequireEntry(child.Entry, directory.Entry);
                    directories.Add(directory);
                }
            }
        }
        TransferSourceTree tree = TransferSourceTree.Create(directories);
        RevalidateSource(tree, cancellationToken);
        return tree;
    }

    internal void RevalidateSource(TransferSourceTree source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        foreach (TransferDirectorySnapshot original in source.Directories)
        {
            WindowsTransferDirectoryObservation.RequireMatch(original, CaptureDirectory(original.Entry.Path, cancellationToken));
        }
    }

    internal TransferDirectoryMergeEvidence CaptureMerge(
        TransferSourceTree source, WindowsLocalPath target, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        RevalidateSource(source, cancellationToken);
        List<TransferMergeDirectory> directories = [TransferMergeDirectory.Create(source.Root, CaptureDirectory(target, cancellationToken))];
        for (int index = 0; index < directories.Count; index++)
        {
            AppendTargetDirectories(source, directories[index], directories, cancellationToken);
        }
        TransferDirectoryMergeEvidence evidence = TransferDirectoryMergeEvidence.Create(source, directories);
        RevalidateSource(source, cancellationToken);
        RevalidateTargets(evidence, cancellationToken);
        return evidence;
    }

    internal void RevalidateTargets(TransferDirectoryMergeEvidence evidence, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        foreach (TransferMergeDirectory binding in evidence.Directories)
        {
            WindowsTransferDirectoryObservation.RequireMatch(binding.Target, CaptureDirectory(binding.Target.Entry.Path, cancellationToken));
        }
    }

    private void AppendTargetDirectories(TransferSourceTree source, TransferMergeDirectory parent,
        List<TransferMergeDirectory> directories, CancellationToken cancellationToken)
    {
        Dictionary<FileSystemPath, TransferDirectoryEntry> targets = new(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectoryEntry target in parent.Target.Children)
        {
            targets.Add(target.Entry.Path, target);
        }
        foreach (TransferDirectoryEntry child in parent.Source.Children)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (child.Kind == DirectoryEntryKind.Directory && parent.TargetOf(child) is PathParseSuccess ordinary &&
                targets.TryGetValue(ordinary.Path, out TransferDirectoryEntry? target) && target.Kind == DirectoryEntryKind.Directory)
            {
                TransferDirectorySnapshot sourceDirectory = source.FindDirectory(child.Entry.Path)
                    ?? throw new IOException("An original source directory is missing.");
                TransferDirectorySnapshot targetDirectory = CaptureDirectory(target.Entry.Path, cancellationToken);
                WindowsTransferDirectoryObservation.RequireEntry(target.Entry, targetDirectory.Entry);
                directories.Add(TransferMergeDirectory.Create(sourceDirectory, targetDirectory));
            }
        }
    }

    private TransferDirectorySnapshot CaptureDirectory(FileSystemPath path, CancellationToken cancellationToken)
    {
        return path is WindowsLocalPath local
            ? WindowsTransferDirectoryObservation.Capture(local, _driveBoundary, cancellationToken)
            : throw new IOException("Directory merge requires a Windows local path.");
    }
}
