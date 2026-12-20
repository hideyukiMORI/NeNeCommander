using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Panes;

/// <summary>Publishes or acquires one bounded file offer. No file operation runs through this port.</summary>
public interface IFileClipboardPort
{
    /// <summary>Capture the complete ordered list before returning. Never serialize the optional local Cut origin. Cancellation cannot undo a submitted publication.</summary>
    public Task<FileClipboardPublication> PublishAsync(
        IReadOnlyList<FileSystemPath> sources, OperationKind preference, CancellationToken cancellationToken, FileCutOrigin? cutOrigin = null);

    /// <summary>Retain one offer until disposed. Never dispatch file operations or substitute another clipboard on cancellation.</summary>
    public Task<IFilePasteOffer> AcquireAsync(FileSystemPath destination, CancellationToken cancellationToken);
}
