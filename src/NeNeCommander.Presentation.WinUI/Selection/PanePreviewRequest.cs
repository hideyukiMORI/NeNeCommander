using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class PanePreviewRequest : SelectionPreviewRequest
{
    internal PanePreviewRequest(PanePreviewReceipt receipt)
    {
        Receipt = receipt;
    }

    internal PanePreviewReceipt Receipt { get; }
    internal override FileSystemPath Location => Receipt.Entry.Path;

    internal override bool IsCurrent(CommanderSelectionCommands commands)
    {
        return commands.CanPreviewPane(Receipt);
    }
}
