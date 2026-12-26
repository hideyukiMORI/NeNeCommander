using System;
using System.Threading.Tasks;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Presentation.WinUI.Selection;

// A private resource owner, never a public view snapshot. Both pixels and native presentation
// become owned here before any publication callback can retire or replace this exact result.
internal sealed class SelectionPreviewPublication : ISelectionPublication
{
    private readonly SelectionPreviewCallbacks _callbacks;
    private IPreviewImagePresentation? _presentation;
    private bool _disposed;

    internal SelectionPreviewPublication(SelectionPreviewRequest request, ContentPreviewReadOutcome content,
        SelectionPreviewCallbacks callbacks)
    {
        Request = request;
        Content = content;
        _callbacks = callbacks;
    }

    internal SelectionPreviewRequest Request { get; }
    internal ContentPreviewReadOutcome? Content { get; private set; }

    internal void OwnPresentation(IPreviewImagePresentation presentation)
    {
        ArgumentNullException.ThrowIfNull(presentation);
        if (_disposed || _presentation is not null)
        {
            throw new InvalidOperationException("A live preview may own only one prepared presentation.");
        }
        _presentation = presentation;
    }

    public async Task<bool> PublishAsync()
    {
        if (_disposed || !_callbacks.IsCurrent(Request))
        {
            return false;
        }
        _presentation?.Attach();
        if (_disposed)
        {
            return false;
        }
        await SelectionWorkFaults.AwaitCallbackAsync(_callbacks.Published);
        return !_disposed;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            throw new InvalidOperationException("A preview publication must be retired exactly once.");
        }
        _disposed = true;
        IPreviewImagePresentation? presentation = _presentation;
        _presentation = null;
        ContentPreviewReadOutcome? content = Content;
        Content = null;
        SelectionWorkFaults faults = new();
        if (presentation is not null)
        {
            faults.Capture(presentation.Dispose);
        }
        if (content is ContentPreviewReadObserved { Content: ContentPreviewImage image })
        {
            faults.Capture(image.Lease.Dispose);
        }
        faults.Capture(_callbacks.Retired);
        faults.ThrowIfAny();
    }
}
