using System;
using Microsoft.UI.Xaml.Controls;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.App.Views;

// A fixed dock owns one receipt. A following dock has no fixed target.
internal sealed class PanePreviewBinding
{
    internal PanePreviewBinding(ContentControl dock, RowDefinition row, PanePreviewReceipt? receipt, Action<PaneSide?> focus)
    {
        Dock = dock;
        Row = row;
        Receipt = receipt;
        Focus = focus;
    }

    internal ContentControl Dock { get; }
    internal RowDefinition Row { get; }
    internal PanePreviewReceipt? Receipt { get; }
    internal Action<PaneSide?> Focus { get; }
}
