using NeNeCommander.Application.Preview;

namespace NeNeCommander.Presentation.WinUI.Selection;

internal sealed class SelectionWorkContent
{
    internal SelectionWorkContent(IContentPreviewPort port, IPreviewImageRenderer renderer, ContentPreviewPolicy policy)
    {
        Port = port;
        Renderer = renderer;
        Policy = policy;
    }

    internal IContentPreviewPort Port { get; }
    internal IPreviewImageRenderer Renderer { get; }
    internal ContentPreviewPolicy Policy { get; }
}
