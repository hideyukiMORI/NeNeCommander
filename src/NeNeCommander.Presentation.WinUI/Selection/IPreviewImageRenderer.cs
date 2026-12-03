using System.Threading.Tasks;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Presentation.WinUI.Selection;

// The App adapter owns partial native resources on failure and returns one prepared owner on success.
// It borrows pixels only through completion. Preparation never attaches the image to the view.
internal interface IPreviewImageRenderer
{
    public Task<IPreviewImagePresentation> PrepareAsync(PreviewImageLease pixels);
}
