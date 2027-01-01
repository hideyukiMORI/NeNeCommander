using System;

namespace NeNeCommander.Application.Settings;

/// <summary>A single Ctrl+Alt combination outside Commander's built-in bindings.</summary>
public sealed record AppShortcut
{
    private AppShortcut(char key)
    {
        Key = key;
    }

    /// <summary>Gets the ASCII base key, also its Windows virtual-key value.</summary>
    public char Key { get; }

    /// <summary>Gets the canonical chord shown in the editor.</summary>
    public string Label => "Ctrl+Alt+" + Key;

    /// <summary>Accepts only one unambiguous digit or letter, with the fixed modifiers.</summary>
    public static AppShortcut? Parse(string? text)
    {
        return text is { Length: 10 } && text.StartsWith("Ctrl+Alt+", StringComparison.OrdinalIgnoreCase) &&
            char.IsAsciiLetterOrDigit(text[9]) ? new AppShortcut(char.ToUpperInvariant(text[9])) : null;
    }
}
