using System;
using System.Globalization;

namespace NeNeCommander.Application.Settings;

/// <summary>A normalized shortcut shared by settings, local input and foreground registration.</summary>
public sealed record AppShortcut
{
    private AppShortcut(string modifiers, int key, string name)
    {
        Modifiers = modifiers;
        Key = key;
        Label = modifiers + "+" + name;
    }

    /// <summary>Gets the Windows virtual-key value for the base key.</summary>
    public int Key { get; }

    /// <summary>Gets the canonical modifier names in display order.</summary>
    public string Modifiers { get; }

    /// <summary>Gets the canonical chord shown in the editor and stored in settings.</summary>
    public string Label { get; }

    /// <summary>Admits only protected combinations outside the built-in single-modifier bindings.</summary>
    public static AppShortcut? FromKey(string? modifiers, int key)
    {
        return modifiers is not ("Ctrl+Alt" or "Ctrl+Shift" or "Ctrl+Alt+Shift")
            ? null : key switch
            {
                (>= '0' and <= '9') or (>= 'A' and <= 'Z') => new AppShortcut(modifiers, key, ((char)key).ToString()),
                >= 112 and <= 122 => new AppShortcut(modifiers, key, "F" + (key - 111).ToString(CultureInfo.InvariantCulture)),
                _ => null,
            };
    }

    /// <summary>Reads canonical shortcuts and earlier Ctrl+Alt registrations case-insensitively.</summary>
    public static AppShortcut? Parse(string? text)
    {
        if (text is null || text.Length is < 10 or > 18)
        {
            return null;
        }
        int split = text.LastIndexOf('+');
        if (split < 0)
        {
            return null;
        }
        string? modifiers = text[..split].ToUpperInvariant() switch
        {
            "CTRL+ALT" => "Ctrl+Alt",
            "CTRL+SHIFT" => "Ctrl+Shift",
            "CTRL+ALT+SHIFT" => "Ctrl+Alt+Shift",
            _ => null,
        };
        string name = text[(split + 1)..];
        return name.Length == 1 && char.IsAsciiLetterOrDigit(name[0])
            ? FromKey(modifiers, char.ToUpperInvariant(name[0])) : ParseFunctionKey(modifiers, name);
    }

    private static AppShortcut? ParseFunctionKey(string? modifiers, string name)
    {
        return name.Length is 2 or 3 && name[0] is 'f' or 'F' && name[1] != '0' &&
            int.TryParse(name.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out int number)
                ? FromKey(modifiers, 111 + number) : null;
    }
}
