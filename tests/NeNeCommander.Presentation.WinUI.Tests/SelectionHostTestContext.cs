using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Presentation.WinUI.Lifecycle;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

internal sealed class SelectionHostTestContext : IDisposable, ICommanderProgressObserver
{
    private readonly FileOperationGateway _gateway;
    private readonly ScriptedDirectoryReadPort _right = ScriptedDirectoryReadPort.Create();

    private SelectionHostTestContext(IDescendantSearchPort? descendants)
    {
        _gateway = new FileOperationGateway(QueuedFileOperationPort.Create());
        VisiblePageCapacity capacity = Assert.IsInstanceOfType<VisiblePageCapacityAccepted>(VisiblePageCapacity.Create(4)).Capacity;
        PaneSessionConfiguration configuration = PaneSessionConfiguration.Create(capacity,
            DirectoryListing.EntryBoundaryLimit, HiddenItemVisibility.Hidden, PaneSortOrder.Default);
        DualPaneSession panes = new(new PaneSession(LeftReads, Launcher, configuration),
            new PaneSession(_right, Launcher, configuration), _gateway);
        SettingsSession settings = new(new CompletedSettingsStore(), SettingsReadOutcome.Absent(), static _ => { });
        TransientScopeOwners scopes = new(new PaneScopeOwners(new AddressEditorSession(),
            new LocationsSession(new PendingDriveCatalog(), new PendingWslDistributionCatalog()), new PaneFilterSession()),
            descendants is null ? new SelectionSession() : new SelectionSession(descendants), new WindowAdjustmentSession(), new KeyboardHelpSession());
        Commander = new CommanderSession(panes, settings, scopes, new CommanderBookmarkCommands(panes, settings));
        Pane = new AsyncWorkOwner(Defects.Add);
        Host = Dispatcher.Invoke(() => new CommanderSelectionHost(Commander, Pane,
            new SelectionWorkContent(Port, Renderer, Policy),
            new SelectionHostRendering(PublishAsync, () => Invalidate(), Defects.Add)));
    }

    internal CommanderSession Commander { get; }
    internal CommanderSelectionHost Host { get; }
    internal AsyncWorkOwner Pane { get; }
    internal SelectionTestDispatcher Dispatcher { get; } = new();
    internal ScriptedSelectionPreviewPort Port { get; } = new();
    internal SelectionTestImageRenderer Renderer { get; } = new();
    internal SelectionRecordingLauncher Launcher { get; } = new();
    internal List<Exception> Defects { get; } = [];
    internal Func<Task> Publish { get; set; } = static () => Task.CompletedTask;
    internal Action Invalidate { get; set; } = static () => { };
    internal int Publications { get; private set; }
    internal int Finalizations { get; private set; }
    internal ContentPreviewPolicy Policy { get; } = CreatePolicy();

    internal static async Task<SelectionHostTestContext> CreateAsync(IDescendantSearchPort? descendants = null)
    {
        SelectionHostTestContext context = new(descendants);
        DirectoryListing left = Listing(@"C:\selection-left", ["alpha.txt", "beta.txt"]);
        DirectoryListing right = Listing(@"C:\selection-right", ["other.txt"]);
        context.LeftReads.Enqueue(DirectoryReadOutcome.Succeeded(left, null));
        context._right.Enqueue(DirectoryReadOutcome.Succeeded(right, null));
        _ = await context.Commander.NavigateAsync(PaneSide.Left, left.Location, CancellationToken.None);
        _ = await context.Commander.NavigateAsync(PaneSide.Right, right.Location, CancellationToken.None);
        return context;
    }

    internal ScriptedDirectoryReadPort LeftReads { get; } = ScriptedDirectoryReadPort.Create();

    internal void EnqueueReveal(string parent, string[] names)
    {
        LeftReads.Enqueue(DirectoryReadOutcome.Succeeded(Listing(parent, names), null));
    }

    internal SelectionPickerOpen Open()
    {
        return Assert.IsInstanceOfType<SelectionPickerOpen>(Dispatcher.Invoke(() =>
            Host.Open(SelectionSourceKind.VisibleItems, static _ => static candidate =>
                Assert.IsInstanceOfType<PaneSelectionCandidate>(candidate).Entry.Name)));
    }

    internal bool Forward(UserIntent intent)
    {
        return Host.Ordinary(intent, token => Commander.HandleAsync(intent, this, token));
    }

    internal bool Escape()
    {
        return Host.Escape(token => Commander.HandleAsync(UserIntent.Escape, this, token));
    }

    internal Task<WorkDrainState> Stop()
    {
        return Dispatcher.Invoke(() => Host.StopAsync(() =>
        {
            Finalizations++;
            return Task.CompletedTask;
        }));
    }

    internal ContentPreviewReadOutcome ImageOutcome(ContentPreviewReadRequest request, out PreviewImageLease pixels)
    {
        PreviewImageExtent extent = Assert.IsInstanceOfType<PreviewImageExtentAccepted>(PreviewImageExtent.Create(Policy.Image, 1, 1)).Extent;
        pixels = PreviewImageLease.Create(extent, [10, 20, 30, 255]);
        ContentPreviewObservation observation = Assert.IsInstanceOfType<ContentPreviewObservationAccepted>(
            ContentPreviewObservation.Create(request, 70, 70, ContentPreviewReadEnd.Eof)).Observation;
        return ContentPreviewReadOutcome.Observed(observation, ContentPreviewContent.Image(pixels));
    }

    private Task PublishAsync()
    {
        Publications++;
        return Publish();
    }

    private static ContentPreviewPolicy CreatePolicy()
    {
        TextPreviewLimits text = Assert.IsInstanceOfType<TextPreviewLimitsAccepted>(TextPreviewLimits.Create(128, 16)).Limits;
        ImagePreviewLimits image = Assert.IsInstanceOfType<ImagePreviewLimitsAccepted>(ImagePreviewLimits.Create(16, 256, 16)).Limits;
        return Assert.IsInstanceOfType<ContentPreviewPolicyAccepted>(ContentPreviewPolicy.Create(1024, text, image)).Policy;
    }

    internal static DirectoryListing Listing(string location, string[] names)
    {
        FileSystemPath path = DualPaneTestContext.ParsePath(location);
        DirectoryEntry[] entries = new DirectoryEntry[names.Length];
        for (int index = 0; index < names.Length; index++)
        {
            entries[index] = DirectoryEntry.Create(DualPaneTestContext.ParsePath(location + @"\" + names[index]),
                names[index], DirectoryEntryKind.File, EntryMetadata.Unmeasured(EntryVisibility.Normal));
        }
        return Assert.IsInstanceOfType<DirectoryListingAccepted>(DirectoryListing.Create(
            path, entries, DirectoryListingCompleteness.Complete, 0)).Listing;
    }

    public void OperationProgressed(DualPaneSnapshot snapshot)
    {
    }

    public void SettingsProgressed(SettingsSnapshot snapshot)
    {
    }

    public void Dispose()
    {
        _gateway.Dispose();
    }

    private sealed class CompletedSettingsStore : ISettingsStore
    {
        public Task<SettingsReadOutcome> ReadAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(SettingsReadOutcome.Absent());
        }

        public Task<SettingsWriteOutcome> WriteAsync(UserSettings settings, CancellationToken cancellationToken)
        {
            return Task.FromResult(SettingsWriteOutcome.Succeeded());
        }
    }
}
