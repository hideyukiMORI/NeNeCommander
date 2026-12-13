using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Application.Panes;

/// <summary>Retains one immutable decoded request and the exact object that supplied it across conflicts.</summary>
internal interface IFilePasteOffer : IAsyncDisposable
{
    public FileOperationRequestCreation Creation { get; }

    // Report expected refusal or ambiguous delivery separately from gateway success.
    public Task<PasteNotification> NotifyAsync(CancellationToken cancellationToken);
}
