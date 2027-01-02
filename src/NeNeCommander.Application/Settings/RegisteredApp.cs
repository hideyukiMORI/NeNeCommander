using System;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Settings;

/// <summary>A validated local executable and its explicit window activation policy.</summary>
public sealed record RegisteredApp
{
    private RegisteredApp(WindowsLocalPath path, AppShortcut shortcut, LaunchOptions options, AppPlacement? placement)
    {
        Path = path;
        Shortcut = shortcut;
        Options = options;
        Placement = placement;
    }

    /// <summary>Gets the absolute executable path without arguments.</summary>
    public WindowsLocalPath Path { get; }

    /// <summary>Gets the Commander-local binding.</summary>
    public AppShortcut Shortcut { get; }

    /// <summary>Gets the launch and placement switches.</summary>
    public LaunchOptions Options { get; }

    /// <summary>Gets the optional display-relative rectangle.</summary>
    public AppPlacement? Placement { get; }

    /// <summary>Gets the placement chosen specifically for a new process.</summary>
    public AppPlacement? LaunchPlacement => Options.PlaceNew ? Placement : null;

    /// <summary>Gets the placement chosen specifically for a reused process.</summary>
    public AppPlacement? ReusePlacement => Options.PlaceExisting ? Placement : null;

    /// <summary>Validates the path, shortcut and any required placement.</summary>
    public static RegisteredApp? Create(string? path, string? chord, LaunchOptions options, AppPlacement? placement)
    {
        ArgumentNullException.ThrowIfNull(options);
        return path is { Length: > 4 and < 260 } && path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) &&
            FileSystemPath.Parse(path) is PathParseSuccess { Path: WindowsLocalPath { Parent: not null } local } &&
            string.Equals(path, local.CanonicalText, StringComparison.OrdinalIgnoreCase) &&
            AppShortcut.Parse(chord) is AppShortcut shortcut &&
            (placement is not null || (!options.PlaceNew && !options.PlaceExisting))
                ? new RegisteredApp(local, shortcut, options, placement) : null;
    }
}
