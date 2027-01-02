using System;
using System.Runtime.InteropServices;
using NeNeCommander.Application.Settings;
using NeNeCommander.Application.Windowing;
using static NeNeCommander.Infrastructure.Windows.Launching.ApplicationWindows;

namespace NeNeCommander.Infrastructure.Windows.Launching;

// Snapshot the monitor again for every apply. Stored values are never HWNDs or screen pixels.
internal sealed class RegisteredDisplay
{
    private readonly int[] _info;
    private readonly string _name;
    private readonly double _scale;

    private delegate int Visit(nint monitor, nint context, nint rectangle, nint state);

    private RegisteredDisplay(int[] info, uint dpi)
    {
        _info = info;
        _scale = dpi / 96.0;
        ReadOnlySpan<int> name = info.AsSpan(10, 16);
        _name = MemoryMarshal.Cast<int, char>(name).ToString().TrimEnd('\0');
    }

    private static RegisteredDisplay? Read(nint monitor)
    {
        // MONITORINFOEXW: size, two rectangles, flags and a 32-character device name.
        int[] info = new int[26];
        info[0] = info.Length * sizeof(int);
        return monitor != 0 && GetMonitorInfo(monitor, info) != 0 &&
            GetDpiForMonitor(monitor, 0, out uint dpi, out _) == 0 && dpi is >= 48 and <= 960
                ? new RegisteredDisplay(info, dpi) : null;
    }

    internal static string ActivationNotice(nint commander, nint target)
    {
        nint source = MonitorFromWindow(commander, 0);
        nint destination = MonitorFromWindow(target, 0);
        return source != destination && Read(source) is RegisteredDisplay from && Read(destination) is RegisteredDisplay to
            ? Direction(to.Center(1) - from.Center(1), to.Center(2) - from.Center(2))
            : "AppActivated";
    }

    // Twice the center coordinate avoids rounding on odd-sized or negative virtual screens.
    private long Center(int axis)
    {
        return (long)_info[axis] + _info[axis + 2];
    }

    internal static string Direction(long x, long y)
    {
        return (x, y) switch
        {
            (0, 0) => "AppActivated",
            _ when Math.Abs(x) >= Math.Abs(y) => x > 0 ? "AppActivatedRight" : "AppActivatedLeft",
            _ => y > 0 ? "AppActivatedBelow" : "AppActivatedAbove",
        };
    }

    internal static AppPlacement? Capture(nint window)
    {
        // WINDOWPLACEMENT: length, flags, show state, two points and normal bounds.
        int[] placement = new int[11];
        placement[0] = placement.Length * sizeof(int);
        RegisteredDisplay? display = Read(MonitorFromWindow(window, 0));
        return display is not null && GetWindowPlacement(window, placement) != 0
            ? display.Relative(placement.AsSpan(7, 4)) : null;
    }

    private AppPlacement? Relative(ReadOnlySpan<int> rectangle)
    {
        int x = ToDips((long)rectangle[0] - _info[1]);
        int y = ToDips((long)rectangle[1] - _info[2]);
        int width = ToDips((long)rectangle[2] - rectangle[0]);
        int height = ToDips((long)rectangle[3] - rectangle[1]);
        return width > 0 && height > 0 ? AppPlacement.Create(_name, WindowBounds.Create(x, y, width, height)) : null;
    }

    private int ToDips(long pixels)
    {
        return pixels is >= 0 and <= 655350 ? (int)Math.Round(pixels / _scale) : -1;
    }

    internal static WindowBounds? Resolve(AppPlacement placement)
    {
        RegisteredDisplay? match = null;
        Visit visitor = (monitor, _, _, _) =>
        {
            RegisteredDisplay? display = Read(monitor);
            if (display is not null && string.Equals(placement.Monitor, display._name, StringComparison.OrdinalIgnoreCase))
            {
                match = display;
            }
            return 1;
        };
        int available = EnumDisplayMonitors(0, 0, Marshal.GetFunctionPointerForDelegate(visitor), 0);
        GC.KeepAlive(visitor);
        return available == 0 ? null : match?.Pixels(placement.Bounds);
    }

    private WindowBounds? Pixels(WindowBounds dips)
    {
        long left = _info[5] + (long)Math.Round(dips.Left * _scale);
        long top = _info[6] + (long)Math.Round(dips.Top * _scale);
        int width = (int)Math.Round(dips.Width * _scale);
        int height = (int)Math.Round(dips.Height * _scale);
        return width > 0 && height > 0 && left + width <= _info[7] && top + height <= _info[8]
            ? WindowBounds.Create((int)left, (int)top, width, height) : null;
    }
}
