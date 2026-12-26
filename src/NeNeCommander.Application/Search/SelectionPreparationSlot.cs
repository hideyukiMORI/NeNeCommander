using System;
using System.Threading;

namespace NeNeCommander.Application.Search;

internal sealed class SelectionPreparationSlot
{
    private readonly Lock _sync = new();
    private SelectionPreparationTicket? _ticket;
    private SelectionPreparedSource? _current;
    internal SelectionPreparationTicket Begin(SelectionRankingSource source, SelectionWorkPolicy policy)
    {
        lock (_sync)
        {
            if (_ticket is not null && ReferenceEquals(_ticket.Source, source) && _ticket.Policy.RetainsSourceLimits(policy))
            {
                return _ticket;
            }

            _current = null;
            _ticket = new SelectionPreparationTicket(source, policy);
            return _ticket;
        }
    }

    internal SelectionPreparedSource? Read(SelectionPreparationTicket ticket)
    {
        lock (_sync)
        {
            return ReferenceEquals(_ticket, ticket) ? _current : null;
        }
    }

    internal void Retain(SelectionPreparationTicket ticket, SelectionPreparedSource? prepared)
    {
        lock (_sync)
        {
            if (prepared is null || !ReferenceEquals(_ticket, ticket))
            {
                return;
            }

            if (!prepared.Matches(ticket.Source, ticket.Policy))
            {
                throw new InvalidOperationException("Foreign source preparation.");
            }

            if (_current is not null && !ReferenceEquals(_current, prepared))
            {
                throw new InvalidOperationException("Preparation replaced within one source.");
            }

            _current = prepared;
        }
    }

    internal void Retire()
    {
        lock (_sync)
        {
            _ticket = null;
            _current = null;
        }
    }
}
