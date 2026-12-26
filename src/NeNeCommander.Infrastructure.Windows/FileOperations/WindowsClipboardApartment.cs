using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Runs the sole OLE loop on an STA. Its task completes only after OleUninitialize.</summary>
internal static partial class WindowsClipboardApartment
{
    private const uint AllInput = 0x04FF;
    private const uint InputAvailable = 4;
    private const uint RemoveMessage = 1;

    internal static Task StartAsync(Action loop)
    {
        Task lifetime = new(() => Run(loop), CancellationToken.None, TaskCreationOptions.DenyChildAttach);
        Thread thread = new(() => lifetime.RunSynchronously(TaskScheduler.Default));
        thread.SetApartmentState(ApartmentState.STA);
        thread.IsBackground = true;
        thread.Start();
        return lifetime;
    }

    // The port owns the event until the entire apartment has returned. No monitor spans a pumping wait.
    internal static void PumpOnce(AutoResetEvent wake)
    {
        IntPtr handle = wake.SafeWaitHandle.DangerousGetHandle();
        uint result = MsgWaitForMultipleObjectsEx(1, in handle, uint.MaxValue, AllInput, InputAvailable);
        if (result == 0)
        {
            return;
        }
        if (result != 1)
        {
            throw new Win32Exception(Marshal.GetLastPInvokeError());
        }
        // Dispatch at most one message before checking ownership and release again.
        // MSG takes 48 bytes on 64-bit Windows and fits in the same buffer on 32-bit Windows.
        IntPtr message = Marshal.AllocHGlobal(48);
        try
        {
            if (PeekMessageW(message, IntPtr.Zero, 0, 0, RemoveMessage) != 0)
            {
                _ = TranslateMessage(message);
                _ = DispatchMessageW(message);
            }
        }
        finally
        {
            Marshal.FreeHGlobal(message);
        }
    }

    private static void Run(Action loop)
    {
        Marshal.ThrowExceptionForHR(OleInitialize(IntPtr.Zero));
        try
        {
            loop();
        }
        finally
        {
            OleUninitialize();
        }
    }

    [LibraryImport("ole32.dll")]
    private static partial int OleInitialize(IntPtr reserved);

    [LibraryImport("ole32.dll")]
    private static partial void OleUninitialize();

    [LibraryImport("user32.dll", SetLastError = true)]
    private static partial uint MsgWaitForMultipleObjectsEx(uint count, in IntPtr handles, uint timeout, uint mask, uint flags);

    [LibraryImport("user32.dll")]
    private static partial int PeekMessageW(IntPtr message, IntPtr window, uint first, uint last, uint remove);

    [LibraryImport("user32.dll")]
    private static partial int TranslateMessage(IntPtr message);

    [LibraryImport("user32.dll")]
    private static partial IntPtr DispatchMessageW(IntPtr message);
}
