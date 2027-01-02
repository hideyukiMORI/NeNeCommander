using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Presentation.WinUI.Selection;

// Requests qualify observations only. The Application owner makes every admission decision.
internal abstract class SelectionPreviewRequest
{
    private protected SelectionPreviewRequest()
    {
    }

    internal abstract FileSystemPath Location { get; }
    internal virtual ContentPreviewReadRequest CreateRead(ContentPreviewPolicy policy)
    {
        return ContentPreviewReadRequest.Create(Location, policy);
    }

    internal abstract bool IsCurrent(CommanderSelectionCommands commands);
}
