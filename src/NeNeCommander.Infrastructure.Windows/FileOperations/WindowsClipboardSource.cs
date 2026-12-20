using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Publishes and reads OLE data on the clipboard STA. Never clears or flushes another owner's data.</summary>
internal sealed partial class WindowsClipboardSource : IWindowsClipboardSource
{
    public uint ReadSequence()
    {
        return GetClipboardSequenceNumber();
    }

    public uint RegisterPreference()
    {
        return RegisterClipboardFormatW("Preferred DropEffect");
    }

    public int Publish(INativeWindowsFileOffer data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return OleSetClipboard(data);
    }

    public int IsCurrent(INativeWindowsFileOffer data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return OleIsCurrentClipboard(data);
    }

    public int Acquire(out INativeWindowsFileOffer? data)
    {
        return OleGetClipboard(out data);
    }

    [LibraryImport("ole32.dll")]
    private static partial int OleSetClipboard(INativeWindowsFileOffer data);

    [LibraryImport("ole32.dll")]
    private static partial int OleIsCurrentClipboard(INativeWindowsFileOffer data);

    [LibraryImport("user32.dll")]
    private static partial uint GetClipboardSequenceNumber();

    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial uint RegisterClipboardFormatW(string name);

    [LibraryImport("ole32.dll")]
    private static partial int OleGetClipboard(
        [MarshalUsing(typeof(UniqueComInterfaceMarshaller<INativeWindowsFileOffer>))] out INativeWindowsFileOffer? data);
}
