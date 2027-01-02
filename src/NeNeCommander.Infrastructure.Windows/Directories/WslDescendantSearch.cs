using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Application.Wsl;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.FileOperations;
using NeNeCommander.Infrastructure.Windows.Wsl;

namespace NeNeCommander.Infrastructure.Windows.Directories;

// The running snapshot is an admission check, not a promise that WSL stays running.
internal static class WslDescendantSearch
{
    internal static async Task<DescendantListing> CaptureAsync(WslPath root, HiddenItemVisibility visibility,
        Action<DescendantListing> publish, (CancellationToken Token, WindowsLocalIoExecutionBoundary Execution) work)
    {
        work.Token.ThrowIfCancellationRequested();
        return root.LinuxPath.Split('/')[1] is "proc" or "sys" or "dev" or "run"
            ? DescendantListing.Refused(SelectionResultStatus.TraversalUnsupported)
            : !await RunningAsync(root, work.Token).ConfigureAwait(false)
                ? DescendantListing.Refused(SelectionResultStatus.TraversalOffline)
                : await work.Execution.ExecuteAsync(() =>
                    new WslDescendantWalk(root, visibility, publish, work.Token).Capture()).ConfigureAwait(false);
    }

    private static async Task<bool> RunningAsync(WslPath root, CancellationToken token)
    {
        WslDistributionCatalogOutcome result = await WslDistributionCatalog.Running().DiscoverAsync(token).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        return result is WslDistributionCatalogSucceeded found && found.Roots.Any(item =>
            string.Equals(item.DistributionName, root.DistributionName, StringComparison.OrdinalIgnoreCase));
    }

    internal static async Task<bool> IsCurrentAsync(DescendantEntry entry, WindowsLocalIoExecutionBoundary execution,
        CancellationToken token)
    {
        try
        {
            return entry.Root is WslPath root && await RunningAsync(root, token).ConfigureAwait(false) &&
                await execution.ExecuteAsync(() => Matches(entry, token)).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return false;
        }
    }

    internal static bool Matches(DescendantEntry entry, CancellationToken token)
    {
        try
        {
            if (entry.Root is not WslPath root || entry.Path is not WslPath path || path.Parent is not WslPath parent)
            {
                return false;
            }
            _ = DirectoryIdentity(parent, token);
            return WindowsWslFileSystem.ObserveSearchEntry(root).Identity == entry.RootIdentity && WindowsWslFileSystem.ObserveSearchEntry(path).Identity == entry.Identity;
        }
        catch (IOException)
        {
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }

    internal static FileObjectIdentity DirectoryIdentity(WslPath path, CancellationToken token)
    {
        System.Collections.Generic.Stack<WslPath> chain = new();
        for (WslPath? current = path; current is not null; current = current.Parent as WslPath)
        {
            chain.Push(current);
        }
        while (true)
        {
            token.ThrowIfCancellationRequested();
            (FileObjectIdentity identity, FileAttributes attributes) = WindowsWslFileSystem.ObserveSearchEntry(chain.Pop());
            if (!attributes.HasFlag(FileAttributes.Directory))
            {
                throw new IOException("Expected a WSL directory.");
            }
            if (chain.Count == 0)
            {
                return identity;
            }
        }
    }

}
