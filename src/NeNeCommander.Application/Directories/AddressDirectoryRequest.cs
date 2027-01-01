using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Directories;

/// <summary>One bounded local parent observation for an address draft. Never navigates a pane.</summary>
public sealed record AddressDirectoryRequest : DirectoryReadRequest
{
    private protected override void RestrictDerivation() { }

    internal AddressDirectoryRequest(WindowsLocalPath parent)
        : base(parent, DirectoryListing.EntryBoundaryLimit) { }
}
