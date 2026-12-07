using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves required selection arguments are rejected before authority or scope changes.</summary>
[TestClass]
public sealed class SelectionBoundaryContractTests
{
    /// <summary>Required source, query, candidates and status never use null as an implicit state.</summary>
    [TestMethod]
    public async Task PublishSelectionWhenRequiredArgumentIsAbsentPreservesCurrentStateAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResults result = Assert.IsInstanceOfType<SelectionResults>(context.Session.Selection.PublishSelection(open, open.Query, open.Source.Candidates, SelectionResultStatus.Complete));
        IReadOnlyList<Action> calls = [
            () => context.Session.Selection.OpenSelection(null!),
            () => context.Session.Selection.ChangeSelectionQuery(null!, "query"),
            () => context.Session.Selection.ChangeSelectionQuery(open, null!),
            () => context.Session.Selection.PublishSelection(null!, open.Query, [], SelectionResultStatus.Complete),
            () => context.Session.Selection.PublishSelection(open, null!, [], SelectionResultStatus.Complete),
            () => context.Session.Selection.PublishSelection(open, open.Query, null!, SelectionResultStatus.Complete),
            () => context.Session.Selection.PublishSelection(open, open.Query, [], null!)];

        foreach (Action call in calls)
        {
            _ = Assert.ThrowsExactly<ArgumentNullException>(call);
        }

        Assert.AreSame(open, context.Session.Current.Scopes.Selection);
        Assert.AreSame(result, context.Session.Selection.CurrentSelectionResults);
    }

    /// <summary>Read-only admission and preview predicates reject missing authority instead of granting or hiding it.</summary>
    [TestMethod]
    public async Task CanBeginSelectionWhenAuthorityIsAbsentPreservesCurrentStateAsync()
    {
        using CommanderContextTestContext context = CommanderContextTestContext.Create();
        await context.ListBothAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResults result = Assert.IsInstanceOfType<SelectionResults>(context.Session.Selection.PublishSelection(open, open.Query, open.Source.Candidates, SelectionResultStatus.Complete));
        SelectionCandidate candidate = result.Candidates[0];
        IReadOnlyList<Action> calls = [
            () => context.Session.Selection.CanBeginSelection(null!, result, candidate),
            () => context.Session.Selection.CanBeginSelection(open, null!, candidate),
            () => context.Session.Selection.CanBeginSelection(open, result, null!),
            () => context.Session.Selection.CanPreviewSelection(null!, result, candidate),
            () => context.Session.Selection.CanPreviewSelection(open, null!, candidate),
            () => context.Session.Selection.CanPreviewSelection(open, result, null!),
            () => context.Session.Selection.CanPreviewPane(null!),
            () => context.Session.Selection.CancelSelection(null!),
            () => context.Session.Selection.CompleteSelectionCancellation(null!)];

        foreach (Action call in calls)
        {
            _ = Assert.ThrowsExactly<ArgumentNullException>(call);
        }

        Assert.AreSame(open, context.Session.Current.Scopes.Selection);
        Assert.AreSame(result, context.Session.Selection.CurrentSelectionResults);
    }

    /// <summary>Cancellation and Stop each retire a fresh pending action before the real launcher can receive it.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-014")]
    public async Task CompleteSelectionAsyncWhenCancellationOrStopWinsNeverDispatchesAsync()
    {
        await AssertRetiredActionAsync(static (session, pending) => session.Selection.CancelSelection(pending));
        await AssertRetiredActionAsync(static (session, _) => session.Selection.StopSelection());
    }

    private static async Task AssertRetiredActionAsync(Action<CommanderSession, PendingSelectionAction> retire)
    {
        ScriptedDirectoryReadPort left = ScriptedDirectoryReadPort.Create();
        ScriptedDirectoryReadPort right = ScriptedDirectoryReadPort.Create();
        left.Enqueue(DirectoryReadOutcome.Succeeded(CommanderContextTestContext.Listing("C:\\left"), null));
        right.Enqueue(DirectoryReadOutcome.Succeeded(CommanderContextTestContext.Listing("C:\\right"), null));
        using FileOperationGateway gateway = CommanderSessionTestValues.CreateGateway();
        ScriptedFileLauncher launcher = new();
        CommanderSession session = new CommanderSessionTestComposition(left, right, gateway,
            new ScriptedSettingsStore(SettingsReadOutcome.Absent())).CreateSession(launcher);
        _ = await session.NavigateAsync(PaneSide.Left, CommanderSessionTestValues.ParsePath("C:\\left"), CancellationToken.None);
        _ = await session.NavigateAsync(PaneSide.Right, CommanderSessionTestValues.ParsePath("C:\\right"), CancellationToken.None);
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(session.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResults result = Assert.IsInstanceOfType<SelectionResults>(session.Selection.PublishSelection(open, open.Query, open.Source.Candidates, SelectionResultStatus.Complete));
        PendingSelectionAction pending = Assert.IsInstanceOfType<PendingSelectionAction>(session.Selection.BeginSelection(open, result, result.Candidates[0]));

        retire(session, pending);
        _ = await session.CompleteSelectionAsync(pending, new RecordingCommanderObserver(), CancellationToken.None);

        Assert.IsEmpty(launcher.Targets);
        Assert.HasCount(1, left.Requests);
        Assert.HasCount(1, right.Requests);
        Assert.IsTrue(session.Current.Scopes.Selection is SelectionClosed or SelectionStopped);
    }
}
