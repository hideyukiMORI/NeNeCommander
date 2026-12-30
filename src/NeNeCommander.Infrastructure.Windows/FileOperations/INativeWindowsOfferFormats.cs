using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>The first IEnumFORMATETC slot. The reader requests exactly one descriptor per call.</summary>
[GeneratedComInterface(Options = ComInterfaceOptions.ComObjectWrapper)]
[Guid("00000103-0000-0000-C000-000000000046")]
internal partial interface INativeWindowsOfferFormats
{
    [PreserveSig]
    public int Next(uint count, IntPtr format, out uint fetched);
}
