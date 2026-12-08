using NeNeCommander.Application.Preview;

namespace NeNeCommander.Application.Tests;

// A trusted-friend defect fixture; external consumers cannot derive a read-end case.
internal sealed record UnsupportedContentPreviewReadEnd : ContentPreviewReadEnd
{
    private protected override void RestrictDerivation()
    {
    }
}
