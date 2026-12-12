using System;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Input;

/// <summary>Requests one explicit picker source; the existing host still qualifies current input ownership.</summary>
public sealed record SelectionPickerOpening : UserIntent
{
    internal SelectionPickerOpening(SelectionSourceKind source)
    {
        ArgumentNullException.ThrowIfNull(source);
        Source = source;
    }

    /// <summary>Gets the closed candidate-source choice without granting selection or action authority.</summary>
    public SelectionSourceKind Source { get; }

    private protected override void RestrictDerivation()
    {
    }
}
