using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;

namespace NeNeCommander.Application.Tests;

/// <summary>A clipboard action must still belong to the displayed active list before consulting its transport.</summary>
[TestClass]
[TestCategory("Adversarial")]
[TestProperty("ThreatId", "ADV-014")]
public sealed class CommanderClipboardTests
{
    /// <summary>A competing input owner blocks file clipboard actions and navigation before any port call.</summary>
    [TestMethod]
    [DataRow("address")]
    [DataRow("filter")]
    [DataRow("settings")]
    [DataRow("colors")]
    [DataRow("bookmarks")]
    [DataRow("help")]
    [DataRow("locations")]
    [DataRow("window")]
    [DataRow("palette")]
    [DataRow("context")]
    public async Task NavigateAsyncWhenAnotherScopeOwnsInputDeniesNavigationAndFileClipboardActionsAsync(string phase)
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        UserIntent intent = phase switch
        {
            "address" => UserIntent.FocusAddress,
            "filter" => UserIntent.OpenPaneFilter,
            "settings" => UserIntent.OpenSettings,
            "colors" => UserIntent.OpenColorSchemes,
            "bookmarks" => UserIntent.OpenBookmarks,
            "help" => UserIntent.OpenHelp,
            "locations" => UserIntent.OpenLocations,
            "window" => UserIntent.OpenWindowAdjustment,
            "context" => UserIntent.OpenContextMenu,
            _ => UserIntent.OpenCommandPalette,
        };
        _ = await context.HandleAsync(intent);
        PaneSnapshot expected = context.Session.Current.Panes.Left;
        await AssertDeniedAsync(context, expected);

        CommanderSnapshot after = await context.Session.NavigateAsync(PaneSide.Left,
            CommanderContextTestContext.StateOf(context.Session.Current.Panes.Right).Location, CancellationToken.None);
        Assert.AreSame(expected, after.Panes.Left);
        Assert.HasCount(1, context.Panes.Left.Requests);
    }

    /// <summary>Changing the active pane or replacing the listing at the same path invalidates the displayed owner.</summary>
    [TestMethod]
    public async Task CanUseFileClipboardWhenOwnerChangesRequiresTheExactActiveListAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await AssertDeniedAsync(context, context.Session.Current.Panes.Left);
        await context.ListBothAsync();
        PaneSnapshot expected = context.Session.Current.Panes.Left;
        Assert.IsTrue(context.Session.Clipboard.CanUseFileClipboard(expected));
        _ = await context.HandleAsync(UserIntent.ActivateOtherPane);
        await AssertDeniedAsync(context, expected);
        Assert.IsTrue(context.Session.Clipboard.CanUseFileClipboard(context.Session.Current.Panes.Right));
        _ = await context.HandleAsync(UserIntent.ActivateOtherPane);
        await context.ListBothAsync();
        Assert.AreNotSame(expected, context.Session.Current.Panes.Left);
        await AssertDeniedAsync(context, expected);
        Assert.IsTrue(context.Session.Clipboard.CanUseFileClipboard(context.Session.Current.Panes.Left));
    }

    /// <summary>The active listing can still publish a bound Cut through the ordinary pane operation.</summary>
    [TestMethod]
    public async Task PublishFilesAsyncWhenTheActiveListOwnsInputPreservesCutOriginAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        PaneSnapshot expected = context.Session.Current.Panes.Left;
        PaneState state = CommanderContextTestContext.StateOf(expected);
        context.Panes.Port.EnqueueInspection(FileCutTestContext.Inspect(state.VisibleEntries[0].Path));
        ScriptedPasteOffer writer = new();
        writer.CompletePublication(FileClipboardPublication.Published);
        Assert.AreSame(FileClipboardPublication.Published,
            await context.Session.Clipboard.PublishFilesAsync(expected, writer, OperationKind.Move, CancellationToken.None));
        Assert.AreEqual(1, writer.Publications);
        Assert.AreSame(OperationKind.Move, writer.Preference);
        Assert.IsNotNull(writer.Origin);
        Assert.HasCount(1, writer.Sources);
        Assert.AreEqual(state.VisibleEntries[0].Path, writer.Sources[0]);
    }

    /// <summary>Only an admitted publication blocks the next attempt. Release returns input to the active list.</summary>
    [TestMethod]
    public async Task PasteFilesAsyncWhenPublicationIsPendingWaitsForReleaseAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        PaneSnapshot expected = context.Session.Current.Panes.Left;
        ScriptedPasteOffer writer = new();
        Task<FileClipboardPublication> pending = context.Session.Clipboard.PublishFilesAsync(expected, writer, OperationKind.Copy, CancellationToken.None);
        try
        {
            Assert.AreEqual(1, writer.Publications);
            await AssertDeniedAsync(context, expected);
        }
        finally
        {
            writer.CompletePublication(FileClipboardPublication.Published);
        }
        Assert.AreSame(FileClipboardPublication.Published, await pending);
        ScriptedPasteOffer reader = RefusingPort();
        _ = await context.Session.Clipboard.PasteFilesAsync(context.Session.Current.Panes.Left, reader, new RecordingCommanderObserver(), CancellationToken.None);
        Assert.AreEqual(1, reader.Acquisitions);
        Assert.AreEqual(1, reader.Disposals);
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
