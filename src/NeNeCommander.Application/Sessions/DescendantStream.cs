using System;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using NeNeCommander.Application.Search;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Sessions;

// Raw names are never dropped. Only a newer cumulative ranking can replace an unread one.
internal sealed class DescendantStream
{
    private readonly Channel<DescendantWindow> _updates = Channel.CreateBounded<DescendantWindow>(
        new BoundedChannelOptions(1) { SingleReader = true, SingleWriter = true, FullMode = BoundedChannelFullMode.DropOldest });
    private readonly SelectionSession _session;
    private readonly SelectionSource _source;
    private readonly WindowsLocalPath _root;
    private readonly DescendantRanking _ranking;
    private DescendantWindow? _sent;

    internal DescendantStream(SelectionSession session, SelectionSource source, WindowsLocalPath root)
    {
        _session = session;
        _source = source;
        _root = root;
        _ranking = new DescendantRanking(root);
    }

    internal DescendantWindow? Final { get; private set; }
    internal bool NeedsReplay => Final is not null && (_ranking.NeedsReplay || !ReferenceEquals(Final.Open, Current));

    private SelectionPickerOpen? Current => _session.Current is SelectionPickerOpen open &&
        ReferenceEquals(open.Source, _source) ? open : null;

    internal async Task<DescendantListing> ReadAsync(IDescendantSearchPort port, HiddenItemVisibility visibility,
        Func<DescendantWindow, Task> update, CancellationToken token)
    {
        using CancellationTokenSource stop = CancellationTokenSource.CreateLinkedTokenSource(token);
        Task<DescendantListing> read = ProduceAsync(port, visibility, stop.Token);
        try
        {
            while (await _updates.Reader.WaitToReadAsync(CancellationToken.None))
            {
                if (_updates.Reader.TryRead(out DescendantWindow? window) &&
                    !token.IsCancellationRequested && ReferenceEquals(window.Open, Current))
                {
                    await update(window);
                }
            }
        }
        catch
        {
            await stop.CancelAsync();
            await ((Task)read).ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext | ConfigureAwaitOptions.SuppressThrowing);
            throw;
        }
        return await read;
    }

    private async Task<DescendantListing> ProduceAsync(IDescendantSearchPort port, HiddenItemVisibility visibility,
        CancellationToken token)
    {
        try
        {
            DescendantListing tail = await DescendantReadCompletion.AwaitAsync(port.CaptureAsync(
                _root, visibility, batch => Emit(batch, token), token)).ConfigureAwait(false);
            if (!_ranking.HasBatches || Current is not SelectionPickerOpen open)
            {
                return tail;
            }
            await Task.CompletedTask.ConfigureAwait(ConfigureAwaitOptions.ForceYielding);
            Final = _ranking.Append(open, tail, token);
            return Final.Rows;
        }
        finally
        {
            _ = _updates.Writer.TryComplete();
        }
    }

    private void Emit(DescendantListing batch, CancellationToken token)
    {
        if (Current is SelectionPickerOpen open && !token.IsCancellationRequested)
        {
            DescendantWindow next = _ranking.Append(open, batch, token);
            if (_sent is null || !next.SameRows(_sent))
            {
                _sent = next;
                _ = _updates.Writer.TryWrite(next);
            }
        }
    }
}
