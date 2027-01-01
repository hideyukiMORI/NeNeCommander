using System;
using System.Collections.Generic;
using System.Linq;

namespace NeNeCommander.Application.Settings;

/// <summary>One validated set of global and local keyboard registrations.</summary>
public sealed class ShortcutCatalog
{
    private ShortcutCatalog(AppShortcut? toggle, IReadOnlyList<RegisteredApp> apps)
    {
        Toggle = toggle;
        Apps = apps;
    }

    /// <summary>Gets the disabled default for existing settings.</summary>
    public static ShortcutCatalog Empty { get; } = new(null, []);

    /// <summary>Gets the optional global toggle.</summary>
    public AppShortcut? Toggle { get; }

    /// <summary>Gets all Commander-local mappings.</summary>
    public IReadOnlyList<RegisteredApp> Apps { get; }

    /// <summary>Admits the complete catalog or rejects every binding.</summary>
    public static ShortcutCatalog? Create(string? toggle, IReadOnlyList<RegisteredApp> apps)
    {
        ArgumentNullException.ThrowIfNull(apps);
        AppShortcut? hotkey = AppShortcut.Parse(toggle);
        if ((toggle is not null && hotkey is null) || apps.Count > 36)
        {
            return null;
        }
        HashSet<AppShortcut> keys = [];
        HashSet<string> paths = new(StringComparer.OrdinalIgnoreCase);
        RegisteredApp[] snapshot = [.. apps];
        return snapshot.Any(app => app is null || app.Shortcut == hotkey ||
            !keys.Add(app.Shortcut) || !paths.Add(app.Path.CanonicalText))
                ? null : hotkey is null && snapshot.Length == 0 ? Empty : new ShortcutCatalog(hotkey, Array.AsReadOnly(snapshot));
    }
}
