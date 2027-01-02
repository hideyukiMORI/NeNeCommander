using System.Runtime.InteropServices;

namespace NeNeCommander.Infrastructure.Windows.Launching;

internal static partial class ApplicationWindows
{
    private const string User = "user32.dll";

    [LibraryImport(User)]
    internal static partial int RegisterHotKey(nint window, int id, uint modifiers, uint key);

    [LibraryImport(User)]
    internal static partial int UnregisterHotKey(nint window, int id);

    [LibraryImport(User, EntryPoint = "CreateWindowExW", StringMarshalling = StringMarshalling.Utf16)]
    internal static partial nint CreateWindowEx(uint extended, string type, string title, uint style, int x, int y,
        int width, int height, nint parent, nint menu, nint module, nint data);

    [LibraryImport(User, EntryPoint = "SetWindowLongPtrW")]
    internal static partial nint SetWindowLongPtr(nint window, int index, nint procedure);

    [LibraryImport(User, EntryPoint = "CallWindowProcW")]
    internal static partial nint CallWindowProc(nint previous, nint window, uint message, nuint word, nint data);

    [LibraryImport(User)]
    internal static partial int DestroyWindow(nint window);

    [LibraryImport(User, EntryPoint = "RegisterWindowMessageW", StringMarshalling = StringMarshalling.Utf16)]
    internal static partial uint RegisterWindowMessage(string name);

    [LibraryImport(User)]
    internal static partial nint GetForegroundWindow();

    [LibraryImport(User)]
    internal static partial int SetForegroundWindow(nint window);

    [LibraryImport(User)]
    internal static partial int IsIconic(nint window);

    [LibraryImport(User)]
    internal static partial int ShowWindowAsync(nint window, int command);

    [LibraryImport(User)]
    internal static partial int IsWindowVisible(nint window);

    [LibraryImport(User)]
    internal static partial uint GetWindowThreadProcessId(nint window, out uint process);

    [LibraryImport(User)]
    internal static partial nint GetTopWindow(nint parent);

    [LibraryImport(User)]
    internal static partial nint GetWindow(nint window, uint command);

    [LibraryImport(User)]
    internal static partial int RegisterShellHookWindow(nint window);

    [LibraryImport(User)]
    internal static partial int DeregisterShellHookWindow(nint window);

    [LibraryImport(User)]
    internal static partial nint MonitorFromWindow(nint window, uint flags);

    [LibraryImport(User)]
    internal static partial int EnumDisplayMonitors(nint context, nint clip, nint callback, nint data);

    [LibraryImport(User, EntryPoint = "GetMonitorInfoW")]
    internal static partial int GetMonitorInfo(nint monitor, [In, Out] int[] info);

    [LibraryImport("shcore.dll")]
    internal static partial int GetDpiForMonitor(nint monitor, int type, out uint horizontal, out uint vertical);

    [LibraryImport(User)]
    internal static partial int GetWindowPlacement(nint window, [In, Out] int[] placement);

    [LibraryImport(User)]
    internal static partial int SetWindowPos(nint window, nint after, int left, int top, int width, int height, uint flags);
}
