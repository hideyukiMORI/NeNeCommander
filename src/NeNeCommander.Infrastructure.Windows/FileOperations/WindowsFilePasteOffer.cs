using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Hands out only the frozen result and its identity-bound release. COM stays on the STA.</summary>
internal sealed class WindowsFilePasteOffer : IFilePasteOffer
{
    private readonly Func<CancellationToken, Task<PasteNotification>> _notify;
    private readonly Func<ValueTask> _release;

    internal WindowsFilePasteOffer(
        FileOperationRequestCreation creation, Func<CancellationToken, Task<PasteNotification>> notify, Func<ValueTask> release)
    {
        Creation = creation;
        _notify = notify;
        _release = release;
    }

    public FileOperationRequestCreation Creation { get; }

    internal static IFilePasteOffer Refusal { get; } = new WindowsFilePasteOffer(
        FilePasteRequest.InvalidOffer, static _ => Task.FromResult(PasteNotification.Refused), static () => ValueTask.CompletedTask);

    public Task<PasteNotification> NotifyAsync(CancellationToken cancellationToken)
    {
        return _notify(cancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        return _release();
    }
}
