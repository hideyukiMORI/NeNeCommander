using System;
using System.Runtime.InteropServices;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal static class WindowsPreviewNativeResult
{
    internal static WindowsPreviewNativeStatus Observe(WindowsPreviewNativeCall call, int hresult)
    {
        if (hresult >= 0)
        {
            return WindowsPreviewNativeStatus.Accepted;
        }

        if (call != WindowsPreviewNativeCall.CreateDecoder && hresult is unchecked((int)0x88982f07) or unchecked((int)0x88982f60) or unchecked((int)0x88982f61) or unchecked((int)0x88982f70) or unchecked((int)0x88982f80))
        {
            return WindowsPreviewNativeStatus.Refused;
        }

        Marshal.ThrowExceptionForHR(hresult, new IntPtr(-1));
        throw new InvalidOperationException("A negative HRESULT must fail.");
    }
}
