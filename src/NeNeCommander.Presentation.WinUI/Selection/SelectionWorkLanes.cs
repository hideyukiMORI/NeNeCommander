using System;
using System.Threading.Tasks;
using NeNeCommander.Presentation.WinUI.Lifecycle;
using NeNeCommander.Application.Search;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Presentation.WinUI.Selection;

// Owns workers and exact projection references, never the Application selection state.
internal sealed class SelectionWorkLanes
{
    private readonly SelectionRankingDriver _ranking;
    private readonly SelectionPreviewDriver _content;
    private readonly SelectionHostRendering _rendering;
    private SelectionWorkLane<SelectionQueryWork, SelectionRankingPublication>? _rank;
    private SelectionWorkLane<SelectionPreviewRequest, SelectionPreviewPublication>? _preview;

    internal SelectionWorkLanes(CommanderSelectionCommands commands, SelectionWorkContent content,
        SelectionHostRendering rendering, Func<SelectionPreviewRequest, bool> isCurrent)
    {
        _rendering = rendering;
        _ranking = new SelectionRankingDriver(commands, rendering.Publish);
        _content = new SelectionPreviewDriver(content.Port, content.Renderer, content.Policy,
            new SelectionPreviewCallbacks(isCurrent, rendering.Publish, rendering.Invalidate));
    }

    internal Exception? RankingFailure => _rank?.Failure;
    internal Exception? PreviewFailure => _preview?.Failure;
    internal SelectionRankingSource? Source { get; private set; }
    internal SelectionPreviewPublication? Preview => _preview?.Published;
    internal SelectionPreviewRequest? PreviewRequest => _preview?.Current;
    internal bool Available => !(_rank is { Stopped: true } && _rank.Owner.HasOwnedWork) &&
        !(_preview is { Stopped: true } && _preview.Owner.HasOwnedWork) &&
        _rank?.Failure is null && _preview?.Failure is null;
    internal bool QueryAvailable => _rank is { Stopped: false } && _preview is { Stopped: false };

    internal void Start(SelectionPickerOpen open, SelectionRankingSource source)
    {
        Source = source;
        _rank = new SelectionWorkLane<SelectionQueryWork, SelectionRankingPublication>(
            _ranking.RunAsync, _ranking.RetireSource, _rendering.Publish, _rendering.Defect);
        EnsurePreview();
        _ = OfferQuery(open);
    }

    internal void InvalidateSource()
    {
        Source = null;
        _rank?.Invalidate();
        InvalidatePreview();
    }

    internal bool ReplaceSource(SelectionPickerOpen open, SelectionRankingSource source)
    {
        if (!QueryAvailable || Source is not null)
        {
            return false;
        }
        Source = source;
        return OfferQuery(open);
    }

    internal bool OfferQuery(SelectionPickerOpen open)
    {
        if (Source is not SelectionRankingSource source || !ReferenceEquals(source.Source, open.Source) || _rank is null)
        {
            return false;
        }
        if (open.AwaitingRootQuery)
        {
            _rank.Invalidate();
            return true;
        }
        if (_ranking.UpdateCapture(open))
        {
            return true;
        }
        SelectionQueryWork request = new(source, open);
        return _rank.Offer(request) && ReferenceEquals(_rank.Current, request);
    }

    internal bool OfferPreview(SelectionPreviewRequest request)
    {
        EnsurePreview();
        SelectionWorkLane<SelectionPreviewRequest, SelectionPreviewPublication> preview =
            _preview ?? throw new InvalidOperationException("The content lane must exist before offer.");
        return preview.Offer(request) && ReferenceEquals(preview.Current, request);
    }

    private void EnsurePreview()
    {
        if (_preview is null || _preview.Stopped)
        {
            _preview = new SelectionWorkLane<SelectionPreviewRequest, SelectionPreviewPublication>(
                _content.RunAsync, static () => { }, _rendering.Publish, _rendering.Defect);
        }
    }

    internal void InvalidatePreview()
    {
        _preview?.Invalidate();
    }

    internal void RetireProjection()
    {
        Source = null;
        _ranking.RetireSource();
    }

    internal void RequestRankStop()
    {
        _rank?.RequestStop();
    }

    internal void RequestStop()
    {
        RetireProjection();
        _rank?.RequestStop();
        _preview?.RequestStop();
    }

    internal async Task<WorkDrainState> DrainAsync()
    {
        RetireProjection();
        SelectionWorkFaults faults = new();
        WorkDrainState state = await faults.DrainAsync(
            () => _rank?.StopAsync() ?? Task.FromResult(WorkDrainState.NoObservedTaskDefect),
            () => _preview?.StopAsync() ?? Task.FromResult(WorkDrainState.NoObservedTaskDefect));
        faults.ThrowIfAny();
        return state;
    }
}
