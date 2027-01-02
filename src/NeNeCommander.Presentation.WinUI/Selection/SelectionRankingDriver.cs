using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Search;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class SelectionRankingDriver
{
    private SelectionPickerOpen? _capturing;
    private SelectionRankingSource? _descendants;

    internal bool UpdateCapture(SelectionPickerOpen open)
    {
        if (!ReferenceEquals(_capturing?.Source, open.Source))
        {
            return false;
        }
        _capturing = open;
        return true;
    }

    private readonly SelectionRankingSession _ranking = new();
    private readonly CommanderSelectionCommands _commands;
    private readonly Func<Task> _notify;

    internal SelectionRankingDriver(CommanderSelectionCommands commands, Func<Task> notify)
    {
        _commands = commands;
        _notify = notify;
    }

    internal void RetireSource()
    {
        _capturing = null;
        _descendants = null;
        _ranking.RetireSource();
    }

    internal async Task<SelectionWorkCompletion<SelectionQueryWork, SelectionRankingPublication>> RunAsync(
        SelectionQueryWork request, CancellationToken cancellationToken)
    {
        SelectionPickerOpen open = request.Open;
        SelectionRankingSource source = request.Source;
        if (open.Source.Kind == SelectionSourceKind.Descendants)
        {
            while (_descendants is null || (_descendants.WindowQuery is not null && !ReferenceEquals(_descendants.WindowQuery, open.Query)))
            {
                _capturing = open;
                SelectionRankingSource? captured = await _commands.CaptureDescendantsAsync(open.Source, cancellationToken, _notify);
                if (captured is null || _capturing is null || cancellationToken.IsCancellationRequested)
                {
                    _capturing = null;
                    return SelectionWorkCancelled<SelectionQueryWork, SelectionRankingPublication>.Instance;
                }
                open = _capturing;
                _capturing = null;
                _descendants = captured;
            }
            source = _descendants;
        }
        SelectionRankingOutcome outcome = await _ranking.RankAsync(source, open, cancellationToken);
        return outcome switch
        {
            SelectionRankingCancelled => SelectionWorkCancelled<SelectionQueryWork, SelectionRankingPublication>.Instance,
            SelectionRankingCompleted completed => SelectionWorkCompleted<SelectionQueryWork, SelectionRankingPublication>.Create(
                request, new SelectionRankingPublication(_commands, open, completed.Results, _notify)),
            _ => throw new InvalidOperationException("Unknown selection ranking completion."),
        };
    }
}
