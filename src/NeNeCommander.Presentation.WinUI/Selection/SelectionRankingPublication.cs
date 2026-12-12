using System;
using System.Threading.Tasks;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class SelectionRankingPublication : ISelectionPublication
{
    private readonly CommanderSelectionCommands _commands;
    private readonly SelectionPickerOpen _open;
    private readonly Func<Task> _notify;
    private SelectionResults? _results;

    internal SelectionRankingPublication(CommanderSelectionCommands commands, SelectionPickerOpen open,
        SelectionResults results, Func<Task> notify)
    {
        _commands = commands;
        _open = open;
        _results = results;
        _notify = notify;
    }

    public async Task<bool> PublishAsync()
    {
        if (_results is not SelectionResults results ||
            _commands.PublishSelection(_open, results.Query, results.Candidates, results.Status) is null)
        {
            return false;
        }
        await SelectionWorkFaults.AwaitCallbackAsync(_notify);
        return _results is not null;
    }

    public void Dispose()
    {
        _results = null;
    }
}
