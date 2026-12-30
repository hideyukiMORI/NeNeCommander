using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Launching;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Presentation.WinUI.Tests;

internal sealed class SelectionRecordingLauncher : IFileLauncher
{
    internal List<FileSystemPath> Requests { get; } = [];

    public Task<FileLaunchOutcome> LaunchAsync(FileSystemPath target, CancellationToken cancellationToken)
    {
        Requests.Add(target);
        return Task.FromResult(FileLaunchOutcome.Accepted());
    }

    public Task<FileLaunchOutcome> RevealAsync(FileSystemPath target, CancellationToken cancellationToken)
    {
        return LaunchAsync(target, cancellationToken);
    }
}
