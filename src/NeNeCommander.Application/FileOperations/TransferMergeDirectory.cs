using System;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Binds one original source directory to a separately observed existing destination directory.</summary>
public sealed record TransferMergeDirectory
{
    private TransferMergeDirectory(TransferDirectorySnapshot source, TransferDirectorySnapshot target)
    {
        Source = source;
        Target = target;
    }

    /// <summary>Gets the original source directory and complete direct membership.</summary>
    public TransferDirectorySnapshot Source { get; }
    /// <summary>Gets the observed existing target and its complete direct membership.</summary>
    public TransferDirectorySnapshot Target { get; }

    /// <summary>Creates a distinct local directory pair without granting native merge capability by itself.</summary>
    public static TransferMergeDirectory Create(TransferDirectorySnapshot source, TransferDirectorySnapshot target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        return source.Entry.Path is not WindowsLocalPath || source.Entry.Path.Parent is null ||
            target.Entry.Path is not WindowsLocalPath || target.Entry.Path.Parent is null ||
            source.Entry.ObjectIdentity == target.Entry.ObjectIdentity ||
            Contains(source.Entry.Path, target.Entry.Path) || Contains(target.Entry.Path, source.Entry.Path)
            ? throw new ArgumentException("Merge requires separate non-root Windows local directory trees.", nameof(target))
            : new TransferMergeDirectory(source, target);
    }

    /// <summary>Derives the ordinary target for one direct source-child observation.</summary>
    public PathParseOutcome TargetOf(TransferDirectoryEntry child)
    {
        ArgumentNullException.ThrowIfNull(child);
        FileSystemPath path = child.Entry.Path;
        if (path.Parent is not FileSystemPath parent ||
            !FileSystemPathIdentityComparer.Instance.Equals(parent, Source.Entry.Path))
        {
            throw new ArgumentException("The mapping requires a direct source child.", nameof(child));
        }
        int offset = parent.CanonicalText.Length + 1;
        return Target.Entry.Path.Child(path.CanonicalText[offset..]);
    }

    private static bool Contains(FileSystemPath root, FileSystemPath path)
    {
        for (FileSystemPath? current = path; current is not null; current = current.Parent)
        {
            if (FileSystemPathIdentityComparer.Instance.Equals(root, current))
            {
                return true;
            }
        }
        return false;
    }
}
