using System;
using System.Threading;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.App.Preview;

// The publication owns this prepared source before Attach can cause framework reentry.
internal sealed partial class PreviewBitmapPresentation : IPreviewImagePresentation
{
    private readonly Image _image;
    private readonly SynchronizationContext _context;
    private SoftwareBitmapSource? _source;

    internal PreviewBitmapPresentation(Image image, SoftwareBitmapSource source, SynchronizationContext context)
    {
        _image = image;
        _source = source;
        _context = context;
    }

    public void Attach()
    {
        AssertContext();
        ObjectDisposedException.ThrowIf(_source is null, this);
        _image.Source = _source;
    }

    public void Dispose()
    {
        AssertContext();
        SoftwareBitmapSource? source = _source;
        _source = null;
        if (source is null)
        {
            return;
        }
        SelectionWorkFaults faults = new();
        faults.Capture(() => Detach(source));
        faults.Capture(source.Dispose);
        faults.ThrowIfAny();
    }

    private void Detach(SoftwareBitmapSource source)
    {
        if (ReferenceEquals(_image.Source, source))
        {
            _image.Source = null;
        }
    }

    private void AssertContext()
    {
        if (!ReferenceEquals(SynchronizationContext.Current, _context))
        {
            throw new InvalidOperationException("Preview presentation requires its owning UI context.");
        }
    }
}
