using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Obtains a private wrapper for a single OleGetClipboard result on the clipboard STA.</summary>
internal sealed partial class WindowsClipboardSource : IWindowsClipboardSource
{
    public uint RegisterPreference()
    {
        return RegisterClipboardFormatW("Preferred DropEffect");
    }

    public int Acquire(out INativeWindowsFileOffer? data)
    {
        return OleGetClipboard(out data);
    }

    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterClipboardFormatW(string name);

    [LibraryImport("ole32.dll")]
    private static partial int OleGetClipboard(
        [MarshalUsing(typeof(UniqueComInterfaceMarshaller<INativeWindowsFileOffer>))] out INativeWindowsFileOffer? data);
}
