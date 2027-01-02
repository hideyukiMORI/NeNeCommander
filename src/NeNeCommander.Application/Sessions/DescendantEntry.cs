using System;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Sessions;

/// <summary>One bounded path relative to its observed root with opaque file identities.</summary>
public sealed class DescendantEntry
{
    private DescendantEntry(FileSystemPath root, FileSystemPath path, FileObjectIdentity origin, FileObjectIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(origin);
        ArgumentNullException.ThrowIfNull(identity);
        string prefix = root.Parent is null ? root.CanonicalText : root.CanonicalText + "\\";
        if (root is not (WindowsLocalPath or WslPath) || root.GetType() != path.GetType() ||
            path.CanonicalText.Length <= prefix.Length || !path.CanonicalText.StartsWith(prefix, StringComparison.Ordinal))
        {
            throw new ArgumentException("A strict descendant is required.", nameof(path));
        }
        Root = root;
        Path = path;
        RootIdentity = origin;
        Identity = identity;
        RelativePath = path.CanonicalText[prefix.Length..];
        Name = RelativePath[(RelativePath.LastIndexOf('\\') + 1)..];
    }

    /// <summary>Gets whether the walk explicitly observed a file. Other rows are reveal-only.</summary>
    public bool IsFile { get; private init; }
    /// <summary>Only an observed Windows file supports the held NTFS preview.</summary>
    public bool SupportsPreview => IsFile && Path is WindowsLocalPath;
    /// <summary>Gets the captured root of this search.</summary>
    public FileSystemPath Root { get; }
    /// <summary>Gets the fully qualified target to reveal, never launch.</summary>
    public FileSystemPath Path { get; }
    /// <summary>Gets the captured root identity.</summary>
    public FileObjectIdentity RootIdentity { get; }
    /// <summary>Gets the captured entry identity.</summary>
    public FileObjectIdentity Identity { get; }
    /// <summary>Gets the detail shown for duplicate names.</summary>
    public string RelativePath { get; }
    /// <summary>Gets the leaf label to rank.</summary>
    public string Name { get; }

    /// <summary>Rejects the root itself, sibling prefixes and foreign paths before retention.</summary>
    public static DescendantEntry Create(FileSystemPath root, FileSystemPath path, FileObjectIdentity origin, FileObjectIdentity identity)
    {
        return new DescendantEntry(root, path, origin, identity);
    }

    /// <summary>Captures a non-directory observed by the no-follow walk. Preview must independently verify both identities.</summary>
    public static DescendantEntry CreateFile(FileSystemPath root, FileSystemPath path, FileObjectIdentity origin, FileObjectIdentity identity)
    {
        return new DescendantEntry(root, path, origin, identity) { IsFile = true };
    }
}
