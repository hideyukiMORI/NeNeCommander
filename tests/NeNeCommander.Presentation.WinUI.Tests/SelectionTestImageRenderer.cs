using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NeNeCommander.Application.Preview;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

internal sealed class SelectionTestImageRenderer : IPreviewImageRenderer
{
    internal List<PreviewImageLease> Inputs { get; } = [];
    internal Func<PreviewImageLease, Task<IPreviewImagePresentation>> Prepare { get; set; } =
        static _ => Task.FromResult<IPreviewImagePresentation>(new SelectionTestImagePresentation());

    public Task<IPreviewImagePresentation> PrepareAsync(PreviewImageLease pixels)
    {
        Inputs.Add(pixels);
        return Prepare(pixels);
    }
}
