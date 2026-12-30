namespace NeNeCommander.Application.Search;

internal sealed class SelectionPreparationTicket
{
    internal SelectionPreparationTicket(SelectionRankingSource source, SelectionWorkPolicy policy)
    {
        Source = source;
        Policy = policy;
    }

    internal SelectionRankingSource Source { get; }
    internal SelectionWorkPolicy Policy { get; }
}
