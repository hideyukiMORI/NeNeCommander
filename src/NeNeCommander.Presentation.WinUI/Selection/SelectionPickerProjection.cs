using System;
using System.Globalization;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Commands;

namespace NeNeCommander.Presentation.WinUI.Selection;

// Localized source captions never replace the exact candidate used for admission.
internal sealed class SelectionPickerProjection
{
    private readonly Func<string, string> _localize;
    private readonly SelectionCommandProjection? _commands;

    internal SelectionPickerProjection(SelectionSource source, Func<string, string> localize)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(localize);
        Source = source;
        _localize = localize;
        _commands = source.Kind == SelectionSourceKind.Commands ? SelectionCommandProjection.Create(source, localize) : null;
    }

    internal SelectionSource Source { get; }

    internal string Scope => _localize(Source.Kind == SelectionSourceKind.Descendants
        ? Source.IsWsl ? "SelectionPickerWslScope" : "SelectionPickerDescendantScope" : "SelectionPickerScope");

    internal string SearchText(SelectionCandidate candidate)
    {
        return _commands is not null ? _commands.SearchText(candidate) : Name(candidate);
    }

    internal string Name(SelectionCandidate candidate)
    {
        return candidate switch
        {
            DescendantSelectionCandidate descendant => descendant.Entry.Name,
            PaneSelectionCandidate item => item.Entry.Name,
            BookmarkSelectionCandidate bookmark => string.Format(CultureInfo.InvariantCulture,
                _localize("SelectionBookmarkNameFormat"), bookmark.Entry.Name.Value,
                bookmark.Entry.Category?.Value ?? _localize("BookmarkUncategorized")),
            HistorySelectionCandidate history => history.Path.CanonicalText,
            CommandSelectionCandidate => Command(candidate).AutomationName,
            _ => throw new ArgumentException("Unknown selection candidate.", nameof(candidate)),
        };
    }

    internal string Detail(SelectionCandidate candidate)
    {
        return candidate switch
        {
            DescendantSelectionCandidate descendant => descendant.Entry.RelativePath,
            PaneSelectionCandidate item => item.Entry.Path.CanonicalText,
            BookmarkSelectionCandidate bookmark => bookmark.Entry.Path.Value.CanonicalText,
            HistorySelectionCandidate history => history.Path.CanonicalText,
            CommandSelectionCandidate => Command(candidate).Detail,
            _ => throw new ArgumentException("Unknown selection candidate.", nameof(candidate)),
        };
    }

    private CommandPaletteRow Command(SelectionCandidate candidate)
    {
        return _commands?.Resolve(candidate) ?? throw new ArgumentException("Exact captured command required.", nameof(candidate));
    }
}
