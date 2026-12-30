using System;
using System.Runtime.InteropServices;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Test-only IDataObject prefix preserving stale out slots verbatim on failure.</summary>
[ComVisible(true)]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[Guid("0000010e-0000-0000-C000-000000000046")]
public interface IFailedFileDropOffer
{
    /// <summary>Allows a failure with a borrowed pointer in the output storage.</summary>
    [PreserveSig]
    public int GetData(IntPtr format, IntPtr medium);

    /// <summary>Unused slot.</summary>
    [PreserveSig]
    public int GetDataHere(IntPtr format, IntPtr medium);

    /// <summary>Requests enumeration by reporting an unavailable preference.</summary>
    [PreserveSig]
    public int QueryGetData(IntPtr format);

    /// <summary>Unused slot.</summary>
    [PreserveSig]
    public int GetCanonicalFormatEtc(IntPtr format, IntPtr canonical);

    /// <summary>Unused slot.</summary>
    [PreserveSig]
    public int SetData(IntPtr format, IntPtr medium, int release);

    /// <summary>Writes to the raw output slot without transferring a reference.</summary>
    [PreserveSig]
    public int EnumFormatEtc(uint direction, IntPtr formats);
}
