using System;
using System.Runtime.InteropServices;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Isolated SetData trial. Borrows the exact retained object on its owning STA. Never performs file work.</summary>
internal sealed class WindowsPasteAdvisory
{
    private readonly INativeWindowsFileOffer _data;
    private readonly ushort _preference;
    private readonly WindowsFileDropMedium _medium;

    internal WindowsPasteAdvisory(INativeWindowsFileOffer data, ushort preference)
        : this(data, preference, new WindowsFileDropMedium())
    {
    }

    internal WindowsPasteAdvisory(INativeWindowsFileOffer data, ushort preference, WindowsFileDropMedium medium)
    {
        _medium = medium;
        _data = data;
        _preference = preference;
    }

    internal PasteNotification Send(IIsolatedPasteSource source, FileOperationRequest request, Func<bool> cancelled)
    {
        if (cancelled())
        {
            return PasteNotification.Refused;
        }
        uint performed = source.PerformedFormat;
        if (!Valid(performed))
        {
            return PasteNotification.Refused;
        }
        if (request is CopyRequest)
        {
            return SendEffect((ushort)performed, 1, cancelled);
        }
        uint succeeded = source.SucceededFormat;
        if (request is not MoveRequest || !Valid(succeeded) || performed == succeeded)
        {
            return PasteNotification.Refused;
        }

        // Never report PerformedDropEffect=Move. A partial sequence is not a clean refusal.
        PasteNotification first = SendEffect((ushort)performed, 0, cancelled);
        if (first != PasteNotification.Delivered)
        {
            return first;
        }
        PasteNotification last = SendEffect((ushort)succeeded, 2, cancelled);
        return last == PasteNotification.Delivered ? last : PasteNotification.Uncertain;
    }

    private bool Valid(uint format)
    {
        return format is >= 0xC000 and <= ushort.MaxValue && format != _preference;
    }

    private PasteNotification SendEffect(ushort format, byte effect, Func<bool> cancelled)
    {
        IntPtr descriptor = WindowsFileDropMedium.AllocateFormat(format);
        try
        {
            return SendBorrowed(descriptor, effect, cancelled);
        }
        finally
        {
            Marshal.FreeHGlobal(descriptor);
        }
    }

    private PasteNotification SendBorrowed(IntPtr descriptor, byte effect, Func<bool> cancelled)
    {
        IntPtr medium = Marshal.AllocHGlobal(3 * IntPtr.Size);
        try
        {
            WindowsFileDropMedium.Clear(medium);
            if (_medium.Write(medium, [effect, 0, 0, 0]) != 0)
            {
                return PasteNotification.Refused;
            }
            try
            {
                if (cancelled())
                {
                    return PasteNotification.Refused;
                }
                // FALSE keeps ownership here regardless of the HRESULT. Never retry an attempted call.
                return _data.SetData(descriptor, medium, 0) == 0 ? PasteNotification.Delivered : PasteNotification.Uncertain;
            }
            catch (COMException)
            {
                return PasteNotification.Uncertain;
            }
            finally
            {
                WindowsFileDropMedium.ReleaseStgMedium(medium);
            }
        }
        finally
        {
            Marshal.FreeHGlobal(medium);
        }
    }
}
