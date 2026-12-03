using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Search;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class SelectionRankingDriver
{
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
        _ranking.RetireSource();
    }

    internal async Task<SelectionWorkCompletion<SelectionQueryWork, SelectionRankingPublication>> RunAsync(
        SelectionQueryWork request, CancellationToken cancellationToken)
    {
        SelectionRankingOutcome outcome = await _ranking.RankAsync(request.Source, request.Open, cancellationToken);
        return outcome switch
        {
            SelectionRankingCancelled => SelectionWorkCancelled<SelectionQueryWork, SelectionRankingPublication>.Instance,
            SelectionRankingCompleted completed => SelectionWorkCompleted<SelectionQueryWork, SelectionRankingPublication>.Create(
                request, new SelectionRankingPublication(_commands, request.Open, completed.Results, _notify)),
            _ => throw new InvalidOperationException("Unknown selection ranking completion."),
        };
    }
}
