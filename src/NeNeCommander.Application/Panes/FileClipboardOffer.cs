using System;
using System.Collections.Generic;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Panes;

/// <summary>Captures one immutable file-list selection. A Move preference alone grants no deletion authority.</summary>
internal sealed class FileClipboardOffer
{
    private FileClipboardOffer(PaneSide side, OperationKind preference, IReadOnlyList<FileSystemPath> sources)
    {
        Side = side;
        Preference = preference;
        Sources = sources;
    }

    internal PaneSide Side { get; }
    internal OperationKind Preference { get; }
    internal IReadOnlyList<FileSystemPath> Sources { get; }

    internal static FileClipboardOffer? Capture(DualPaneSnapshot snapshot, OperationKind preference)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(preference);
        if ((preference != OperationKind.Copy && preference != OperationKind.Move) ||
            !snapshot.CanInteractWithPanes || snapshot.Of(snapshot.ActiveSide).Content is not PaneContentListed active)
        {
            return null;
        }
        IReadOnlyList<FileSystemPath> sources = DualPaneSession.SelectSources(active.State);
        return sources.Count is > 0 and <= FilePasteRequest.MaximumItems
            ? new FileClipboardOffer(snapshot.ActiveSide, preference, sources)
            : null;
    }
}
