using System;
using NeNeCommander.Application.Settings;

namespace NeNeCommander.Application.Input;

/// <summary>Submits an explicit edit of the complete bindings in the settings editor.</summary>
public sealed record ShortcutSelection : UserIntent
{
    /// <summary>Creates an explicit save of a validated catalog.</summary>
    public ShortcutSelection(ShortcutCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        Catalog = catalog;
    }

    /// <summary>Gets the complete replacement.</summary>
    public ShortcutCatalog Catalog { get; }

    private protected override void RestrictDerivation()
    {
    }
}
