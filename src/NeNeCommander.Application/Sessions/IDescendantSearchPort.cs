using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Sessions;

/// <summary>Reads bounded descendant names and checks a selected identity before reveal.</summary>
public interface IDescendantSearchPort
{
    /// <summary>Emits disjoint batches in order and returns the final tail or traversal refusal. The callback finishes before return.</summary>
    public Task<DescendantListing> CaptureAsync(WindowsLocalPath root, HiddenItemVisibility visibility, Action<DescendantListing> publish, CancellationToken cancellationToken);

    /// <summary>Checks the captured root and target under the same no-follow policy.</summary>
    public Task<bool> IsCurrentAsync(DescendantEntry entry, CancellationToken cancellationToken);
}
