using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using NeNeCommander.Application.Directories;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Retains one complete original source tree and its exact existing-directory target observations.</summary>
public sealed record TransferDirectoryMergeEvidence
{
    private readonly ImmutableDictionary<FileSystemPath, TransferMergeDirectory> _bySource;

    private TransferDirectoryMergeEvidence(
        TransferSourceTree source,
        ImmutableList<TransferMergeDirectory> directories,
        ImmutableDictionary<FileSystemPath, TransferMergeDirectory> bySource)
    {
        Source = source;
        Directories = directories;
        _bySource = bySource;
    }

    /// <summary>Gets the complete source tree frozen before a merge decision.</summary>
    public TransferSourceTree Source { get; }
    /// <summary>Gets the root binding, followed by the other relevant existing-directory observations.</summary>
    public IReadOnlyList<TransferMergeDirectory> Directories { get; }
    /// <summary>Gets the exact observed source and existing target roots.</summary>
    public TransferMergeDirectory Root => Directories[0];

    /// <summary>Finds the original target binding for one source directory, or absence for a new target subtree.</summary>
    public TransferMergeDirectory? Find(FileSystemPath source)
    {
        ArgumentNullException.ThrowIfNull(source);
        return _bySource.TryGetValue(source, out TransferMergeDirectory? directory) ? directory : null;
    }

    /// <summary>Validates complete relevant mapping against the exact owned source and target observations.</summary>
    public static TransferDirectoryMergeEvidence Create(
        TransferSourceTree source,
        IReadOnlyList<TransferMergeDirectory> directories)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(directories);
        ImmutableList<TransferMergeDirectory> snapshot = [.. directories];
        if (snapshot.Count == 0)
        {
            throw new ArgumentException("Merge evidence requires the original root binding.", nameof(directories));
        }
        Dictionary<FileSystemPath, TransferMergeDirectory> index = Index(source, snapshot);
        if (!ReferenceEquals(snapshot[0].Source, source.Root))
        {
            throw new ArgumentException("The first binding must retain the exact original source root.", nameof(directories));
        }
        ValidateCoverage(snapshot, index);
        return new TransferDirectoryMergeEvidence(source, snapshot,
            index.ToImmutableDictionary(FileSystemPathIdentityComparer.Instance));
    }

    private static Dictionary<FileSystemPath, TransferMergeDirectory> Index(
        TransferSourceTree source, ImmutableList<TransferMergeDirectory> directories)
    {
        Dictionary<FileSystemPath, TransferMergeDirectory> index = new(FileSystemPathIdentityComparer.Instance);
        HashSet<FileSystemPath> targets = new(FileSystemPathIdentityComparer.Instance);
        HashSet<FileObjectIdentity> targetObjects = [];
        HashSet<FileObjectIdentity> sourceObjects = SourceObjects(source);
        foreach (TransferMergeDirectory directory in directories)
        {
            ArgumentNullException.ThrowIfNull(directory);
            if (!ReferenceEquals(source.FindDirectory(directory.Source.Entry.Path), directory.Source) ||
                !index.TryAdd(directory.Source.Entry.Path, directory) || !targets.Add(directory.Target.Entry.Path) ||
                !targetObjects.Add(directory.Target.Entry.ObjectIdentity))
            {
                throw new ArgumentException("Merge bindings must retain unique exact source directories and target objects.", nameof(directories));
            }
            RequireSeparateTargets(directory.Target, sourceObjects);
        }
        return index;
    }

    private static HashSet<FileObjectIdentity> SourceObjects(TransferSourceTree source)
    {
        HashSet<FileObjectIdentity> objects = [];
        foreach (TransferDirectorySnapshot directory in source.Directories)
        {
            if (!objects.Add(directory.Entry.ObjectIdentity))
            {
                throw new ArgumentException("A merge source tree cannot repeat a directory object.", nameof(source));
            }
        }
        return objects;
    }

    private static void RequireSeparateTargets(
        TransferDirectorySnapshot target, HashSet<FileObjectIdentity> sourceObjects)
    {
        if (sourceObjects.Contains(target.Entry.ObjectIdentity))
        {
            throw new ArgumentException("A merge target cannot alias an original source directory.", nameof(target));
        }
        foreach (TransferDirectoryEntry child in target.Children)
        {
            if (child.Kind == DirectoryEntryKind.Directory && sourceObjects.Contains(child.Entry.ObjectIdentity))
            {
                throw new ArgumentException("A retained target directory cannot alias the source tree.", nameof(target));
            }
        }
    }

    private static void ValidateCoverage(
        ImmutableList<TransferMergeDirectory> directories,
        Dictionary<FileSystemPath, TransferMergeDirectory> index)
    {
        foreach (TransferMergeDirectory directory in directories)
        {
            if (!ReferenceEquals(directory, directories[0]))
            {
                FileSystemPath? parent = directory.Source.Entry.Path.Parent;
                ArgumentNullException.ThrowIfNull(parent);
                if (!index.ContainsKey(parent))
                {
                    throw new ArgumentException("Every nested merge binding requires its original parent binding.", nameof(directories));
                }
            }
            ValidateChildren(directory, index);
        }
    }

    private static void ValidateChildren(
        TransferMergeDirectory directory, Dictionary<FileSystemPath, TransferMergeDirectory> index)
    {
        Dictionary<FileSystemPath, TransferDirectoryEntry> targets = new(FileSystemPathIdentityComparer.Instance);
        foreach (TransferDirectoryEntry target in directory.Target.Children)
        {
            targets.Add(target.Entry.Path, target);
        }
        foreach (TransferDirectoryEntry child in directory.Source.Children.Where(child => child.Kind == DirectoryEntryKind.Directory))
        {
            ValidateDirectoryChild(directory, child, targets, index);
        }
    }

    private static void ValidateDirectoryChild(
        TransferMergeDirectory parent,
        TransferDirectoryEntry source,
        Dictionary<FileSystemPath, TransferDirectoryEntry> targets,
        Dictionary<FileSystemPath, TransferMergeDirectory> index)
    {
        if (parent.TargetOf(source) is not PathParseSuccess ordinary)
        {
            throw new ArgumentException("The ordinary merged child target is not representable.", nameof(source));
        }
        _ = index.TryGetValue(source.Entry.Path, out TransferMergeDirectory? child);
        if (targets.TryGetValue(ordinary.Path, out TransferDirectoryEntry? target) &&
            target.Kind == DirectoryEntryKind.Directory
            ? child is null || !Matches(target.Entry, child.Target.Entry)
            : child is not null)
        {
            throw new ArgumentException("Nested merge coverage must match the exact ordinary target directory.", nameof(source));
        }
    }

    private static bool Matches(VerifiedEntrySnapshot expected, VerifiedEntrySnapshot actual)
    {
        return FileSystemPathIdentityComparer.Instance.Equals(expected.Path, actual.Path) &&
            expected.Identity == actual.Identity && expected.ObjectIdentity == actual.ObjectIdentity;
    }
}
