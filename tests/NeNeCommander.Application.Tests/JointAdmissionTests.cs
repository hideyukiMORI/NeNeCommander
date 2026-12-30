using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Tests;

/// <summary>Search and file clipboard commands require exclusive use of the active pane.</summary>
[TestClass]
[TestCategory("Adversarial")]
[TestProperty("ThreatId", "ADV-014")]
public sealed class JointAdmissionTests
{
    /// <summary>A pending clipboard action blocks search and preview until the operation ends.</summary>
    [TestMethod]
    [DataRow("publish")]
    [DataRow("cut")]
    [DataRow("paste")]
    public async Task ClipboardFirstRefusesNewSelectionAndPreviewAsync(string action)
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        ScriptedPasteOffer port = new();
        CommanderSession session = context.Session;
        PaneSnapshot pane = session.Current.Panes.Left;
        if (action == "cut")
        {
            PaneState state = CommanderContextTestContext.StateOf(pane);
            context.Panes.Port.EnqueueInspection(FileCutTestContext.Inspect(state.VisibleEntries[0].Path));
        }
        Task work = action == "paste"
            ? session.Clipboard.PasteFilesAsync(pane, port, new RecordingCommanderObserver(), CancellationToken.None)
            : session.Clipboard.PublishFilesAsync(pane, port, action == "cut" ? OperationKind.Move : OperationKind.Copy, CancellationToken.None);
        try
        {
            Assert.AreSame(OperationActivity.ClipboardPending, context.Panes.Panes.Current.Operation);
            _ = Assert.IsInstanceOfType<SelectionClosed>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
            Assert.IsNull(context.Session.Selection.CapturePanePreview());
            _ = await context.HandleAsync(UserIntent.Escape);
            if (action != "paste")
            {
                Assert.IsTrue(port.PublicationToken.IsCancellationRequested);
            }
        }
        finally
        {
            port.CompletePublication(FileClipboardPublication.Refused);
            port.Supply(FilePasteRequest.InvalidOffer);
            port.Release();
            await work;
        }
        Assert.IsTrue(context.Panes.Panes.Current.CanInteractWithPanes);
        _ = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
    }

    /// <summary>The picker keeps file clipboard actions out until it finishes cancellation.</summary>
    [TestMethod]
    [DataRow("open")]
    [DataRow("pending")]
    [DataRow("draining")]
    public async Task SelectionFirstRefusesClipboardAsync(string phase)
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        CommanderSession session = context.Session;
        CommanderSelectionCommands selection = session.Selection;
        PaneSnapshot pane = session.Current.Panes.Left;
        Assert.IsTrue(session.Clipboard.CanUseFileClipboard(pane));
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(selection.PublishSelection(open, open.Query, open.Source.Candidates, SelectionResultStatus.Complete));
        if (phase == "pending")
        {
            _ = Assert.IsInstanceOfType<PendingSelectionAction>(selection.BeginSelection(open, results, results.Candidates[0]));
        }
        if (phase == "draining")
        {
            selection.CancelSelection(open);
            _ = Assert.IsInstanceOfType<SelectionCancelling>(session.Current.Scopes.Selection);
        }
        SelectionState owned = session.Current.Scopes.Selection;
        await AssertDeniedAsync(context, pane);
        Assert.AreSame(owned, session.Current.Scopes.Selection);
        if (owned is SelectionCancelling cancelling)
        {
            selection.CompleteSelectionCancellation(cancelling);
            Assert.IsTrue(session.Clipboard.CanUseFileClipboard(pane));
        }
    }

    private static async Task AssertDeniedAsync(CommanderContextTestContext context, PaneSnapshot expected)
    {
        CommanderSession session = context.Session;
        Assert.IsFalse(session.Clipboard.CanUseFileClipboard(expected));
        ScriptedPasteOffer port = RefusingPort();
        foreach (OperationKind kind in new[] { OperationKind.Copy, OperationKind.Move })
        {
            Assert.AreSame(FileClipboardPublication.Refused,
                await session.Clipboard.PublishFilesAsync(expected, port, kind, CancellationToken.None));
        }
        _ = await session.Clipboard.PasteFilesAsync(expected, port, new RecordingCommanderObserver(), CancellationToken.None);
        Assert.AreEqual(0, port.Publications + port.Acquisitions);
        Assert.IsEmpty(context.Panes.Port.Calls);
    }

    private static ScriptedPasteOffer RefusingPort()
    {
        ScriptedPasteOffer port = new();
        port.CompletePublication(FileClipboardPublication.Refused);
        port.Supply(FilePasteRequest.InvalidOffer);
        port.Release();
        return port;
    }
}
