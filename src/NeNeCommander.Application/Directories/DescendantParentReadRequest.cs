using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Directories;

/// <summary>Requires a held, no-follow parent read bound to the exact selected entry.</summary>
public sealed record DescendantParentReadRequest : DirectoryReadRequest
{
    private protected override void RestrictDerivation() { }

    internal DescendantParentReadRequest(WindowsLocalPath parent, int entryBoundary, DescendantEntry entry)
        : base(parent, entryBoundary)
    {
        Entry = entry;
    }

    /// <summary>Gets the root and descendant evidence for this read only.</summary>
    public DescendantEntry Entry { get; }
}
