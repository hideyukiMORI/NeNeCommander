using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Borrowed IDataObject on the owning STA. Preserve the ABI through EnumFormatEtc.</summary>
[GeneratedComInterface(Options = ComInterfaceOptions.ComObjectWrapper)]
[Guid("0000010e-0000-0000-C000-000000000046")]
internal partial interface INativeWindowsFileOffer
{
    [PreserveSig]
    public int GetData(IntPtr format, IntPtr medium);
    [PreserveSig]
    public int GetDataHere(IntPtr format, IntPtr medium);
    [PreserveSig]
    public int QueryGetData(IntPtr format);
    [PreserveSig]
    public int GetCanonicalFormatEtc(IntPtr format, IntPtr canonical);
    [PreserveSig]
    public int SetData(IntPtr format, IntPtr medium, int release);
    [PreserveSig]
    public int EnumFormatEtc(uint direction,
        [MarshalUsing(typeof(UniqueComInterfaceMarshaller<INativeWindowsOfferFormats>))] out INativeWindowsOfferFormats? formats);
}
