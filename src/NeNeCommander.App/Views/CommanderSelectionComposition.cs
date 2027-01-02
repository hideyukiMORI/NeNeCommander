using System;
using Microsoft.UI.Xaml.Controls;
using NeNeCommander.App.Preview;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Lifecycle;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.App.Views;

// App alone composes the existing work owner, selection host and render cycle.
// The detached Image is a neutral candidate surface, not an approved visual layout.
internal sealed class CommanderSelectionComposition
{
    internal CommanderSelectionComposition(CommanderWindowDependencies dependencies, Func<bool> stopped, Action<CommanderSnapshot> paint)
    {
        CommanderWindowServices services = dependencies.Services;
        Pane = new AsyncWorkOwner(dependencies.DefectObserver);
        Rendering = new CommanderRenderCycle(() => services.Session.Current, stopped, Reconcile, paint);
        Host = new CommanderSelectionHost(services.Session, Pane,
            new SelectionWorkContent(services.ContentPreview, PreviewBitmapRenderer.Create(Image), services.ContentPreviewPolicy),
            new SelectionHostRendering(Rendering.RenderAsync, Rendering.Render, dependencies.DefectObserver));
    }

    internal AsyncWorkOwner Pane { get; }
    internal CommanderSelectionHost Host { get; }
    internal CommanderRenderCycle Rendering { get; }
    internal Image Image { get; } = new();

    private void Reconcile()
    {
        Host.Reconcile();
        Host.RefreshFollowingPreview();
    }
}
