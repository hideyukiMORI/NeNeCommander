namespace NeNeCommander.Application.Settings;

/// <summary>Independent per-application preferences for activation and placement.</summary>
public sealed record LaunchOptions
{
    /// <summary>Gets whether an existing instance should be reused when available.</summary>
    public bool Reuse { get; init; } = true;

    /// <summary>Gets whether a newly launched window receives the saved rectangle.</summary>
    public bool PlaceNew { get; init; }

    /// <summary>Gets whether to reposition an existing window on reactivation.</summary>
    public bool PlaceExisting { get; init; }
}
