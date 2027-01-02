using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.Paths;

namespace NeNeCommander.Infrastructure.Windows.Directories;

/// <summary>
/// Reads direct entries from the Windows-side WSL namespace through the extended-length text of
/// <see cref="WslWin32PathText"/> (ADR-0060), so an entry such as <c>foo.</c> is listed under the
/// name a later existence check, copy, and verification address.
/// </summary>
internal sealed class WslDirectoryReader : IDirectoryReadPort
{
    private readonly IWindowsDirectoryEnumerator _enumerator;
    private readonly WindowsLocalIoExecutionBoundary _executionBoundary;

    internal WslDirectoryReader(WindowsLocalIoExecutionBoundary executionBoundary)
        : this(executionBoundary, new WindowsDirectoryEnumerator())
    {
    }

    internal WslDirectoryReader(
        WindowsLocalIoExecutionBoundary executionBoundary,
        IWindowsDirectoryEnumerator enumerator)
    {
        ArgumentNullException.ThrowIfNull(executionBoundary);
        ArgumentNullException.ThrowIfNull(enumerator);
        _executionBoundary = executionBoundary;
        _enumerator = enumerator;
    }

    public Task<DirectoryReadOutcome> ReadAsync(
        DirectoryReadRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request.Location is WslPath location
            ? _executionBoundary.ExecuteAsync(() => Read(request, location, cancellationToken))
            : Task.FromResult(DirectoryReadOutcome.Failed(FileOperationFailureKind.ProviderUnavailable));
    }

    private DirectoryReadOutcome Read(DirectoryReadRequest request, WslPath location, CancellationToken token)
    {
        try
        {
            WindowsDirectoryReadOperation operation = new(
                () => _enumerator.Enumerate(WslWin32PathText.Resolve(location)),
                ClassifyVisibility,
                () => null);
            return request is DescendantParentReadRequest parent && !WslDescendantSearch.Matches(parent.Entry, token)
                ? DirectoryReadOutcome.Failed(FileOperationFailureKind.ProviderUnavailable)
                : operation.Read(request, token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return DirectoryReadOutcome.Cancelled();
        }
    }

    private static EntryVisibility ClassifyVisibility(WindowsDirectoryEntrySnapshot snapshot)
    {
        return snapshot.Name[0] == '.'
            ? EntryVisibility.Hidden
            : EntryVisibility.Normal;
    }
}
