using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Panes;

/// <summary>
/// Identifies how one successful pane read changes the bounded location history. The action is
/// chosen before the read, but <see cref="PaneReducer"/> applies it only after success.
/// </summary>
internal abstract record PaneNavigationAction
{
    /// <summary>Gets the action for a normal location change.</summary>
    internal static PaneNavigationAction Append { get; } = new AppendAction();

    /// <summary>Gets the action for a refresh whose successful read keeps history unchanged.</summary>
    internal static PaneNavigationAction Preserve { get; } = new PreserveAction();

    /// <summary>Gets the action that commits one successful Back read.</summary>
    internal static PaneNavigationAction Back { get; } = new BackAction();

    /// <summary>Gets the action that commits one successful Forward read.</summary>
    internal static PaneNavigationAction Forward { get; } = new ForwardAction();

    internal virtual Task<DirectoryReadOutcome> ReadAsync(IDirectoryReadPort port, DirectoryReadRequest request,
        CancellationToken cancellationToken)
    {
        return port.ReadAsync(request, cancellationToken);
    }

    /// <summary>Keeps the selected identity through the parent read, under the same abandonment token.</summary>
    internal sealed record Reveal : PaneNavigationAction
    {
        private readonly IDescendantSearchPort _descendants;

        internal Reveal(DescendantEntry entry, IDescendantSearchPort descendants)
        {
            Entry = entry;
            _descendants = descendants;
        }

        internal DescendantEntry Entry { get; }
        internal FileSystemPath Target => Entry.Path;

        internal override async Task<DirectoryReadOutcome> ReadAsync(IDirectoryReadPort port, DirectoryReadRequest request,
            CancellationToken cancellationToken)
        {
            // Resume on the pane owner, as for other reads. The provider schedules its own native work.
            DirectoryReadOutcome outcome = await DescendantReadCompletion.AwaitAsync(port.ReadAsync(request, cancellationToken));
            if (outcome is not DirectoryReadSucceeded success)
            {
                return outcome;
            }
            if (cancellationToken.IsCancellationRequested)
            {
                return DirectoryReadOutcome.Cancelled();
            }

            bool current = success.Listing.Location == Target.Parent &&
                await DescendantReadCompletion.AwaitAsync(_descendants.IsCurrentAsync(Entry, cancellationToken));
            return cancellationToken.IsCancellationRequested ? DirectoryReadOutcome.Cancelled()
                : current ? outcome : DirectoryReadOutcome.Failed(FileOperationFailureKind.ProviderUnavailable);
        }
    }

    private PaneNavigationAction()
    {
    }

    private sealed record AppendAction : PaneNavigationAction;
    private sealed record PreserveAction : PaneNavigationAction;
    private sealed record BackAction : PaneNavigationAction;
    private sealed record ForwardAction : PaneNavigationAction;
}
