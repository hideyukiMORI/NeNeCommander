using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Hands out only the frozen result and its identity-bound release. COM stays on the STA.</summary>
internal sealed class WindowsFilePasteOffer : IFilePasteOffer
{
    private readonly Func<ValueTask> _release;

    internal WindowsFilePasteOffer(FileOperationRequestCreation creation, Func<ValueTask> release)
    {
        Creation = creation;
        _release = release;
    }

    public FileOperationRequestCreation Creation { get; }

    internal static IFilePasteOffer Refusal { get; } = new WindowsFilePasteOffer(
        FilePasteRequest.InvalidOffer, static () => ValueTask.CompletedTask);

    public Task<PasteNotification> NotifyAsync(CancellationToken cancellationToken)
    {
        // ADR-0104 keeps SetData disabled until isolated proof of the notification protocol.
        return Task.FromResult(PasteNotification.Refused);
    }

    public ValueTask DisposeAsync()
    {
        return _release();
    }
}
