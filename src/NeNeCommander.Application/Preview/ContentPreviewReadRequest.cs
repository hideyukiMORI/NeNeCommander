using System;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Preview;

/// <summary>Requests a fresh held-object observation of a validated path under one immutable policy.</summary>
public sealed record ContentPreviewReadRequest
{
    private ContentPreviewReadRequest(FileSystemPath location, ContentPreviewPolicy policy)
    {
        Location = location;
        Policy = policy;
    }
    /// <summary>Gets the exact search evidence required before reading a descendant. Ordinary pane reads have none.</summary>
    public DescendantEntry? Descendant { get; private init; }

    /// <summary>Derives the location from a single file observation without accepting an independent path.</summary>
    public static ContentPreviewReadRequest ForDescendant(DescendantEntry entry, ContentPreviewPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(policy);
        return entry.SupportsPreview ? new ContentPreviewReadRequest(entry.Path, policy) { Descendant = entry }
            : throw new ArgumentException("A descendant file observation is required.", nameof(entry));
    }

    /// <summary>Gets the validated path for this read.</summary>
    public FileSystemPath Location { get; }
    /// <summary>Gets the exact immutable policy supplied for this read.</summary>
    public ContentPreviewPolicy Policy { get; }
    /// <summary>Combines already validated components; no I/O or provider admission occurs here.</summary>
    /// <param name="location">Validated path, without a listing-time identity promise.</param>
    /// <param name="policy">Validated policy shared by both interpretations.</param>
    /// <returns>The immutable read request; null arguments are programmer misuse.</returns>
    public static ContentPreviewReadRequest Create(FileSystemPath location, ContentPreviewPolicy policy)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(policy);
        return new ContentPreviewReadRequest(location, policy);
    }
}
