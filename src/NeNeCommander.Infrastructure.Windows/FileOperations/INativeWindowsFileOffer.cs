using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Shared IDataObject ABI for borrowed imports and immutable exports on the OLE STA.</summary>
[GeneratedComInterface]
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
    public int EnumFormatEtc(uint direction, out IntPtr formats);
    [PreserveSig]
    public int DAdvise(IntPtr format, uint flags, IntPtr sink, out uint connection);
    [PreserveSig]
    public int DUnadvise(uint connection);
    [PreserveSig]
    public int EnumDAdvise(out IntPtr connections);
}
