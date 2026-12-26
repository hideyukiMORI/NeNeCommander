using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Test-only COM producer. Use framework structures and preserve non-error HRESULTs.
/// Expose just the IDataObject prefix consumed by the reader, with a native 32-bit BOOL slot.</summary>
[ComVisible(true)]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[Guid("0000010e-0000-0000-C000-000000000046")]
public interface IOwnedFileDropOffer
{
    /// <summary>Can transfer one owned medium with a noncanonical success code.</summary>
    [PreserveSig]
    public int GetData(ref FORMATETC format, out STGMEDIUM medium);

    /// <summary>Unsupported slot, an unexpected call fails the fixture.</summary>
    public void GetDataHere(ref FORMATETC format, ref STGMEDIUM medium);

    /// <summary>Reports preference availability independently of the subsequent read.</summary>
    [PreserveSig]
    public int QueryGetData(ref FORMATETC format);

    /// <summary>Unsupported slot, preserves the offset of EnumFormatEtc.</summary>
    [PreserveSig]
    public int GetCanonicalFormatEtc(ref FORMATETC formatIn, out FORMATETC formatOut);

    /// <summary>Inspect the caller's borrowed medium without taking ownership or translating HRESULTs.</summary>
    [PreserveSig]
    public int SetData(System.IntPtr format, System.IntPtr medium, int release);

    /// <summary>Supplies a controlled enumeration of readable formats.</summary>
    [PreserveSig]
    public int EnumFormatEtc(DATADIR direction, out IEnumFORMATETC? formats);
}
