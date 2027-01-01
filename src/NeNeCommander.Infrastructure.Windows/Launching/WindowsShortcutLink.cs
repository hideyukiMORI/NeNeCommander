using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.Launching;

/// <summary>Reads link metadata without invoking the link, searching for a moved target or running an argument.</summary>
internal static partial class WindowsShortcutLink
{
    internal static string? Read(string path)
    {
        Guid iid = typeof(INativeShortcutProperties).GUID;
        if (SHGetPropertyStoreFromParsingName(path, 0, 0, iid, out INativeShortcutProperties? properties) < 0 ||
            properties is null)
        {
            return null;
        }
        try
        {
            return Value(properties, "System.Link.Arguments") == string.Empty
                ? Value(properties, "System.Link.TargetParsingPath") : null;
        }
        finally
        {
            ((ComObject)(object)properties).FinalRelease();
        }
    }

    private static string? Value(INativeShortcutProperties properties, string name)
    {
        // PROPERTYKEY occupies 20 bytes. PROPVARIANT occupies 24 bytes on Win64.
        nint buffer = Marshal.AllocCoTaskMem(56);
        nint variant = buffer + 24;
        try
        {
            Marshal.WriteInt16(variant, 0);
            return PSGetPropertyKeyFromName(name, buffer) < 0 || properties.GetValue(buffer, variant) < 0
                ? null : Marshal.ReadInt16(variant) switch
                {
                    0 => string.Empty,
                    31 => Marshal.PtrToStringUni(Marshal.ReadIntPtr(variant, 8)),
                    _ => null,
                };
        }
        finally
        {
            _ = PropVariantClear(variant);
            Marshal.FreeCoTaskMem(buffer);
        }
    }

    [LibraryImport("shell32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int SHGetPropertyStoreFromParsingName(string path, nint context, uint flags, in Guid id,
        [MarshalUsing(typeof(UniqueComInterfaceMarshaller<INativeShortcutProperties>))] out INativeShortcutProperties? properties);

    [LibraryImport("propsys.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int PSGetPropertyKeyFromName(string name, nint key);

    [LibraryImport("ole32.dll")]
    private static partial int PropVariantClear(nint value);
}
