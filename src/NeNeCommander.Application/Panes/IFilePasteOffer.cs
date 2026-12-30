using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Panes;

/// <summary>Retains one immutable decoded request and the exact object that supplied it across conflicts.</summary>
public interface IFilePasteOffer : IAsyncDisposable
{
    /// <summary>Gets the frozen request or refusal without consulting the clipboard again.</summary>
    public FileOperationRequestCreation Creation { get; }

    /// <summary>Gets the process-local origin only for a proven original Cut object.</summary>
    public FileCutOrigin? CutOrigin { get; }

    /// <summary>Report advisory delivery separately from gateway success. Cancellation cannot undo a transfer.</summary>
    public Task<PasteNotification> NotifyAsync(CancellationToken cancellationToken);
}
