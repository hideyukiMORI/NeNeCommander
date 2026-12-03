using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.Preview;

[GeneratedComInterface(Options = ComInterfaceOptions.ComObjectWrapper)]
[Guid("9EDDE9E7-8DEE-47ea-99DF-E6FAF2ED44BF")]
internal partial interface INativePreviewDecoder
{
    [PreserveSig]
    public int QueryCapability(INativePreviewStream stream, out uint capability);
    [PreserveSig]
    public int Initialize(INativePreviewStream stream, uint options);
    [PreserveSig]
    public int GetContainerFormat(out Guid format);
    [PreserveSig]
    public int GetDecoderInfo(out nint information);
    [PreserveSig]
    public int CopyPalette(nint palette);
    [PreserveSig]
    public int GetMetadataQueryReader(out nint reader);
    [PreserveSig]
    public int GetPreview(out nint source);
    [PreserveSig]
    public int GetColorContexts(uint count, nint contexts, out uint actual);
    [PreserveSig]
    public int GetThumbnail(out nint source);
    [PreserveSig]
    public int GetFrameCount(out uint count);
    [PreserveSig]
    public int GetFrame(uint index, [MarshalUsing(typeof(UniqueComInterfaceMarshaller<INativePreviewFrame>))] out INativePreviewFrame? frame);
}
