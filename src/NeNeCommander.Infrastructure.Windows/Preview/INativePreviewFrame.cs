using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.Preview;

[GeneratedComInterface(Options = ComInterfaceOptions.ComObjectWrapper)]
[Guid("3B16811B-6A43-4ec9-A813-3D930C13B940")]
internal partial interface INativePreviewFrame
{
    [PreserveSig]
    public int GetSize(out uint width, out uint height);
    [PreserveSig]
    public int GetPixelFormat(out Guid format);
    [PreserveSig]
    public int GetResolution(out double x, out double y);
    [PreserveSig]
    public int CopyPalette(nint palette);
    [PreserveSig]
    public int CopyPixels(nint region, uint stride, uint length, [Out, MarshalUsing(CountElementName = nameof(length))] byte[] pixels);
    [PreserveSig]
    public int GetMetadataQueryReader(out nint reader);
    [PreserveSig]
    public int GetColorContexts(uint count, nint contexts, out uint actual);
    [PreserveSig]
    public int GetThumbnail(out nint source);
}
