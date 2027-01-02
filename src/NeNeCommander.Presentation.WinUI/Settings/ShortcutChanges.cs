using System;
using System.Collections.Generic;
using System.Linq;
using NeNeCommander.Application.Settings;

namespace NeNeCommander.Presentation.WinUI.Settings;

/// <summary>Prepares one explicit change against the last successfully saved snapshot.</summary>
internal sealed class ShortcutChanges
{
    private readonly ShortcutCatalog _current;

    internal ShortcutChanges(ShortcutCatalog current)
    {
        _current = current;
    }

    internal int Find(string path)
    {
        for (int index = 0; index < _current.Apps.Count; index++)
        {
            if (string.Equals(_current.Apps[index].Path.CanonicalText, path, StringComparison.OrdinalIgnoreCase))
            {
                return index;
            }
        }
        return -1;
    }

    internal bool Conflicts(AppShortcut key, int? editing)
    {
        return (editing.HasValue && key == _current.Toggle) ||
            _current.Apps.Where((_, index) => index != editing).Any(entry => entry.Shortcut == key);
    }

    internal ShortcutCatalog? Toggle(string text)
    {
        return ShortcutCatalog.Create(text.Length == 0 ? null : text, _current.Apps);
    }

    internal ShortcutCatalog? Apply(int index, RegisteredApp entry)
    {
        List<RegisteredApp> apps = [.. _current.Apps];
        if (index < 0)
        {
            apps.Add(entry);
        }
        else
        {
            apps[index] = entry;
        }
        return ShortcutCatalog.Create(_current.Toggle?.Label, apps);
    }

    internal ShortcutCatalog? Remove(int index)
    {
        List<RegisteredApp> apps = [.. _current.Apps];
        apps.RemoveAt(index);
        return ShortcutCatalog.Create(_current.Toggle?.Label, apps);
    }

    internal string Suggest(string name)
    {
        foreach (char letter in name[..^4] + "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789")
        {
            AppShortcut? key = AppShortcut.Parse("Ctrl+Alt+" + letter);
            if (key is not null && !Conflicts(key, -1))
            {
                return key.Label;
            }
        }
        return string.Empty;
    }
}
