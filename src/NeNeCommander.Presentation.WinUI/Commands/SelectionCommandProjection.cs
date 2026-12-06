using System;
using System.Collections.Generic;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Input;

namespace NeNeCommander.Presentation.WinUI.Commands;

// Captures localized captions once; only the exact Application candidate retains action authority.
internal sealed class SelectionCommandProjection
{
    private readonly CommandPaletteRow[] _rows;
    private readonly SelectionSource _source;

    private SelectionCommandProjection(SelectionSource source, CommandPaletteRow[] rows)
    {
        _source = source;
        _rows = rows;
    }

    internal int Count => _rows.Length;

    internal CommandPaletteRow? Resolve(SelectionCandidate candidate)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        int index = candidate.Ordinal;
        return index >= 0 && index < _rows.Length && ReferenceEquals(_source.Candidates[index], candidate)
            ? _rows[index] : null;
    }

    internal string SearchText(SelectionCandidate candidate)
    {
        CommandPaletteRow row = Resolve(candidate) ?? throw new ArgumentException("Exact source candidate required.", nameof(candidate));
        return row.Shortcut.Length == 0 ? row.Title : row.Title + "\t" + row.Shortcut;
    }

    internal static SelectionCommandProjection Create(SelectionSource source, Func<string, string> localize)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(localize);
        if (source.Kind != SelectionSourceKind.Commands)
        {
            throw new ArgumentException("Command source required.", nameof(source));
        }
        CommandPaletteContext context = CommandPaletteContext.Create(source.Side, localize);
        IReadOnlyList<KeyBinding> bindings = KeyboardIntentMapper.BindingsFor(KeyboardContext.FileList);
        CommandPaletteRow[] rows = new CommandPaletteRow[source.Candidates.Count];
        for (int index = 0; index < rows.Length; index++)
        {
            CommandSelectionCandidate selected = (CommandSelectionCandidate)source.Candidates[index];
            CommandPaletteCaption caption = CommandPaletteCaption.Create(selected.Command.Intent, bindings, localize);
            CommandPaletteFeedback feedback = CommandPaletteFeedback.Create(selected.Command, caption, context, localize);
            rows[index] = new CommandPaletteRow(selected.Command, caption, feedback);
        }
        return new SelectionCommandProjection(source, rows);
    }
}
