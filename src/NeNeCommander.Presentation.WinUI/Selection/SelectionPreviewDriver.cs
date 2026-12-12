using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class SelectionPreviewDriver
{
    private readonly IContentPreviewPort _port;
    private readonly IPreviewImageRenderer _renderer;
    private readonly ContentPreviewPolicy _policy;
    private readonly SelectionPreviewCallbacks _callbacks;

    internal SelectionPreviewDriver(IContentPreviewPort port, IPreviewImageRenderer renderer,
        ContentPreviewPolicy policy, SelectionPreviewCallbacks callbacks)
    {
        _port = port;
        _renderer = renderer;
        _policy = policy;
        _callbacks = callbacks;
    }

    internal async Task<SelectionWorkCompletion<SelectionPreviewRequest, SelectionPreviewPublication>> RunAsync(
        SelectionPreviewRequest request, CancellationToken cancellationToken)
    {
        SelectionWorkFaults faults = new();
        Task<ContentPreviewReadOutcome> reading = _port.ReadAsync(
            ContentPreviewReadRequest.Create(request.Location, _policy), cancellationToken);
        await faults.ObserveAsync(() => reading);
        faults.ThrowIfAny();
        ContentPreviewReadOutcome content = await reading;
        if (content is ContentPreviewReadCancelled)
        {
            return SelectionWorkCancelled<SelectionPreviewRequest, SelectionPreviewPublication>.Instance;
        }
        SelectionPreviewPublication publication = new(request, content, _callbacks);
        // A read can complete with owned pixels after replacement or shutdown.
        // Retire through the same owner before starting any native preparation.
        if (cancellationToken.IsCancellationRequested)
        {
            publication.Dispose();
            return SelectionWorkCancelled<SelectionPreviewRequest, SelectionPreviewPublication>.Instance;
        }
        await faults.ObserveAsync(() => PrepareAsync(publication));
        if (faults.HasFailures)
        {
            faults.Capture(publication.Dispose);
            faults.ThrowIfAny();
        }
        return SelectionWorkCompleted<SelectionPreviewRequest, SelectionPreviewPublication>.Create(request, publication);
    }

    private async Task PrepareAsync(SelectionPreviewPublication publication)
    {
        if (publication.Content is ContentPreviewReadObserved { Content: ContentPreviewImage image })
        {
            SelectionWorkFaults faults = new();
            Task<IPreviewImagePresentation> rendering = _renderer.PrepareAsync(image.Lease);
            await faults.ObserveAsync(() => rendering);
            faults.ThrowIfAny();
            publication.OwnPresentation(await rendering);
        }
    }
}
