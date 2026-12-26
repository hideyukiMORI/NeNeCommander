using System;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using NeNeCommander.Application.Preview;
using NeNeCommander.Presentation.WinUI.Selection;
using Windows.Graphics.Imaging;

namespace NeNeCommander.App.Preview;

internal sealed class PreviewBitmapRenderer : IPreviewImageRenderer
{
    private readonly Image _image;
    private readonly SynchronizationContext _context;

    private PreviewBitmapRenderer(Image image)
    {
        ArgumentNullException.ThrowIfNull(image);
        _image = image;
        _context = SynchronizationContext.Current ?? throw new InvalidOperationException("A preview UI context is required.");
    }

    internal static IPreviewImageRenderer Create(Image image)
    {
        return new PreviewBitmapRenderer(image);
    }

    public async Task<IPreviewImagePresentation> PrepareAsync(PreviewImageLease pixels)
    {
        ArgumentNullException.ThrowIfNull(pixels);
        if (!ReferenceEquals(SynchronizationContext.Current, _context))
        {
            throw new InvalidOperationException("Preview preparation requires its owning UI context.");
        }
        byte[] copy = PreviewBitmapPixels.CopyPremultipliedBgra(pixels);
        SoftwareBitmapSource source = new();
        SelectionWorkFaults faults = new();
        await faults.ObserveAsync(() => PrepareBitmapAsync(source, pixels.Extent, copy));
        if (faults.HasFailures)
        {
            faults.Capture(source.Dispose);
            faults.ThrowIfAny();
        }
        return new PreviewBitmapPresentation(_image, source, _context);
    }

    private static async Task PrepareBitmapAsync(SoftwareBitmapSource source, PreviewImageExtent extent, byte[] copy)
    {
        SoftwareBitmap? input = null;
        SelectionWorkFaults faults = new();
        faults.Capture(() => input = SoftwareBitmap.CreateCopyFromBuffer(copy.AsBuffer(),
            BitmapPixelFormat.Bgra8, extent.Width, extent.Height, BitmapAlphaMode.Premultiplied));
        Array.Clear(copy);
        if (input is not null)
        {
            await faults.ObserveAsync(() => source.SetBitmapAsync(input).AsTask());
            faults.Capture(input.Dispose);
        }
        faults.ThrowIfAny();
    }
}
