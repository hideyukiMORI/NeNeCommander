using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Directories;

/// <summary>One bounded local or WSL parent observation for an address draft. Never navigates a pane.</summary>
public sealed record AddressDirectoryRequest : DirectoryReadRequest
{
    private protected override void RestrictDerivation() { }

    internal AddressDirectoryRequest(FileSystemPath parent)
        : base(parent, DirectoryListing.EntryBoundaryLimit) { }
}
