using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Supplies stable provider evidence independently of clipboard paths.</summary>
internal static class FileCutTestContext
{
    internal static FileInspectionSucceeded Inspect(FileSystemPath path)
    {
        FileIdentity identity = TransferConflictTestContext.Inspection(path).Snapshot.Identity;
        return Assert.IsInstanceOfType<FileInspectionSucceeded>(FileInspectionOutcome.Succeeded(
            FileEntrySnapshot.Create(path, identity, DeletionCapability.NotRequested, FileObjectIdentity.Create(identity.Value))));
    }

    internal static async Task PublishAsync(DualPaneSessionTestContext fixture, ScriptedPasteOffer port)
    {
        DirectoryListing source = DualPaneSessionTestContext.Listing(@"C:\", ("item", DirectoryEntryKind.File));
        fixture.Left.Enqueue(DirectoryReadOutcome.Succeeded(source, null));
        _ = await fixture.Panes.NavigateAsync(PaneSide.Left, source.Location, CancellationToken.None);
        fixture.Port.EnqueueInspection(Inspect(source.Entries[0].Path));
        port.CompletePublication(FileClipboardPublication.Published);
        FileClipboardPublication result = await fixture.Panes.PublishAsync(port, OperationKind.Move, CancellationToken.None);
        Assert.AreSame(FileClipboardPublication.Published, result);
    }
}
