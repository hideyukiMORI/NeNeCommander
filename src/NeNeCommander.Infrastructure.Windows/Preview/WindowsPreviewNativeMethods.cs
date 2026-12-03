using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal static partial class WindowsPreviewNativeMethods
{
    [LibraryImport("ole32.dll")]
    internal static partial int CoCreateInstance(in Guid clsid, nint outer, uint context, in Guid iid, [MarshalUsing(typeof(UniqueComInterfaceMarshaller<INativePreviewDecoder>))] out INativePreviewDecoder? decoder);
    [LibraryImport("shlwapi.dll")]
    [return: MarshalUsing(typeof(UniqueComInterfaceMarshaller<INativePreviewStream>))]
    internal static partial INativePreviewStream? SHCreateMemStream([In, MarshalUsing(CountElementName = nameof(length))] byte[] bytes, uint length);
}
