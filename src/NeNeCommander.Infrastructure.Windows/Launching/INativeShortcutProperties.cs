using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.Launching;

/// <summary>Read-only prefix of IPropertyStore, used only inside the shell apartment.</summary>
[GeneratedComInterface(Options = ComInterfaceOptions.ComObjectWrapper)]
[Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99")]
internal partial interface INativeShortcutProperties
{
    [PreserveSig]
    public int GetCount(out uint count);

    [PreserveSig]
    public int GetAt(uint index, nint key);

    [PreserveSig]
    public int GetValue(nint key, nint value);
}
