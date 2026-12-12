using System;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Sessions;

/// <summary>One bounded path relative to its observed root with opaque file identities.</summary>
public sealed class DescendantEntry
{
    private DescendantEntry(WindowsLocalPath root, WindowsLocalPath path, FileObjectIdentity origin, FileObjectIdentity identity)
    {
        Root = root;
        Path = path;
        RootIdentity = origin;
        Identity = identity;
        RelativePath = path.CanonicalText[(root.CanonicalText.Length + 1)..];
        Name = RelativePath[(RelativePath.LastIndexOf('\\') + 1)..];
    }

    /// <summary>Gets the non-drive root of this search.</summary>
    public WindowsLocalPath Root { get; }
    /// <summary>Gets the fully qualified target to reveal, never launch.</summary>
    public WindowsLocalPath Path { get; }
    /// <summary>Gets the captured root identity.</summary>
    public FileObjectIdentity RootIdentity { get; }
    /// <summary>Gets the captured entry identity.</summary>
    public FileObjectIdentity Identity { get; }
    /// <summary>Gets the detail shown for duplicate names.</summary>
    public string RelativePath { get; }
    /// <summary>Gets the leaf label to rank.</summary>
    public string Name { get; }

    /// <summary>Rejects drive roots, sibling prefixes and foreign paths before retention.</summary>
    public static DescendantEntry Create(WindowsLocalPath root, WindowsLocalPath path, FileObjectIdentity origin, FileObjectIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(origin);
        ArgumentNullException.ThrowIfNull(identity);
        return root.Parent is null || !path.CanonicalText.StartsWith(root.CanonicalText + "\\", StringComparison.Ordinal)
            ? throw new ArgumentException("A strict descendant is required.", nameof(path))
            : new DescendantEntry(root, path, origin, identity);
    }
}
