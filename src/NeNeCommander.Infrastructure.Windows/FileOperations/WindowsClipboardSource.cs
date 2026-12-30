using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Publishes and reads OLE data on the clipboard STA. Never clears or flushes another owner's data.</summary>
internal sealed partial class WindowsClipboardSource : IWindowsClipboardRenderSource
{
    public uint ReadSequence()
    {
        return GetClipboardSequenceNumber();
    }

    public uint RegisterPreference()
    {
        return RegisterClipboardFormatW("Preferred DropEffect");
    }

    public uint RegisterLocalCut()
    {
        return RegisterClipboardFormatW("NeNeCommander.LocalCut");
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

    public IntPtr ReadLocalOwner()
    {
        IntPtr owner = GetClipboardOwner();
        return owner != IntPtr.Zero && GetWindowThreadProcessId(owner, out uint process) != 0
            && process == GetCurrentProcessId() ? owner : IntPtr.Zero;
    }

    public bool TryOpen()
    {
        return OpenClipboard(IntPtr.Zero) != 0;
    }

    public bool TryRequest(uint format)
    {
        // Windows owns the returned handle. Do not dereference, retain or release it.
        return GetClipboardData(format) != IntPtr.Zero;
    }

    public bool TryClose()
    {
        return CloseClipboard() != 0;
    }

    [LibraryImport("user32.dll")]
    private static partial IntPtr GetClipboardOwner();

    [LibraryImport("user32.dll")]
    private static partial uint GetWindowThreadProcessId(IntPtr window, out uint process);

    [LibraryImport("kernel32.dll")]
    private static partial uint GetCurrentProcessId();

    [LibraryImport("user32.dll")]
    private static partial int OpenClipboard(IntPtr window);

    [LibraryImport("user32.dll")]
    private static partial IntPtr GetClipboardData(uint format);

    [LibraryImport("user32.dll")]
    private static partial int CloseClipboard();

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
