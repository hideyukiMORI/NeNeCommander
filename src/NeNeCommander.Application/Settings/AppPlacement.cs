using System;
using NeNeCommander.Application.Windowing;

namespace NeNeCommander.Application.Settings;

/// <summary>Work-area-relative DIPs on a named display.</summary>
public sealed record AppPlacement
{
    private AppPlacement(string monitor, WindowBounds bounds)
    {
        Monitor = monitor;
        Bounds = bounds;
    }

    /// <summary>Gets the display device name.</summary>
    public string Monitor { get; }

    /// <summary>Gets the restored bounds in DIPs.</summary>
    public WindowBounds Bounds { get; }

    /// <summary>Accepts bounded offsets and dimensions with an explicit display name.</summary>
    public static AppPlacement? Create(string? monitor, WindowBounds bounds)
    {
        ArgumentNullException.ThrowIfNull(bounds);
        return monitor is { Length: > 0 and <= 32 } && !string.IsNullOrWhiteSpace(monitor) &&
            !System.Linq.Enumerable.Any(monitor, char.IsControl) &&
            bounds is { Left: >= 0 and <= 65535, Top: >= 0 and <= 65535, Width: <= 65535, Height: <= 65535 }
                ? new AppPlacement(monitor, bounds) : null;
    }
}
