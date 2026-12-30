using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Commands;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Commands;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves localized command search retains the canonical captions, availability and exact candidate authority.</summary>
[TestClass]
public sealed class SelectionCommandProjectionTests
{
    /// <summary>Actual ranking finds the original command by its shipped title and shortcut without recapturing labels.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public async Task CreateWhenQueriesChangeRetainsLocalizedCatalogAndOneCaptureAsync(string locale)
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        PresentationResourceCatalog catalog = new(locale);
        SelectionCommandProjection? captured = null;
        int captures = 0;
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() =>
            context.Host.Open(SelectionSourceKind.Commands, source =>
            {
                captures++;
                captured = SelectionCommandProjection.Create(source, catalog.Get);
                return captured.SearchText;
            })));
        SelectionCommandProjection projection = Assert.IsInstanceOfType<SelectionCommandProjection>(captured);
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        VerifyRows(open.Source, projection, catalog);
        CommandSelectionCandidate candidate = open.Source.Candidates.OfType<CommandSelectionCandidate>()
            .Single(row => row.Command.Intent == UserIntent.Refresh);
        CommandPaletteRow displayed = Assert.IsInstanceOfType<CommandPaletteRow>(projection.Resolve(candidate));
        foreach (string query in new[] { displayed.Title, displayed.Shortcut })
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(query));
            open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() => context.Host.Query(open, query)));
            await context.Dispatcher.UntilAsync(() => ReferenceEquals(context.Host.Results?.Query, open.Query));
            SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
            Assert.IsTrue(results.Candidates.Any(row => ReferenceEquals(row, candidate)));
        }
        Assert.AreEqual(1, captures);
        Assert.HasCount(0, context.Port.Requests);
        Assert.HasCount(0, context.Launcher.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>A copied or foreign candidate cannot inherit authority from an equal ordinal or localized caption.</summary>
    [TestMethod]
    public async Task ResolveWhenCandidateComesFromCopyOrAnotherSourceRejectsItAsync()
    {
        using SelectionHostTestContext first = await SelectionHostTestContext.CreateAsync();
        using SelectionHostTestContext second = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(
            first.Commander.Selection.OpenSelection(SelectionSourceKind.Commands));
        SelectionPickerOpen other = Assert.IsInstanceOfType<SelectionPickerOpen>(
            second.Commander.Selection.OpenSelection(SelectionSourceKind.Commands));
        SelectionCommandProjection projection = SelectionCommandProjection.Create(open.Source, PresentationResourceCatalog.English.Get);
        CommandSelectionCandidate original = Assert.IsInstanceOfType<CommandSelectionCandidate>(open.Source.Candidates[0]);
        CommandSelectionCandidate copy = original with { };

        Assert.IsNotNull(projection.Resolve(original));
        Assert.IsNull(projection.Resolve(copy));
        Assert.IsNull(projection.Resolve(other.Source.Candidates[0]));
        _ = Assert.ThrowsExactly<ArgumentException>(() => projection.SearchText(copy));
        _ = Assert.ThrowsExactly<ArgumentException>(() => projection.SearchText(other.Source.Candidates[0]));
        await first.Dispatcher.CompleteAsync(first.Stop());
        await second.Dispatcher.CompleteAsync(second.Stop());
    }

    /// <summary>A new locale produces new descriptive rows while the old immutable caption and exact command remain intact.</summary>
    [TestMethod]
    public async Task CreateWhenLocaleChangesPreservesPriorProjectionAndRejectsNonCommandSourceAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        using SelectionHostTestContext visibleContext = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(
            context.Commander.Selection.OpenSelection(SelectionSourceKind.Commands));
        SelectionCommandProjection english = SelectionCommandProjection.Create(open.Source, PresentationResourceCatalog.English.Get);
        PresentationResourceCatalog japanese = new("ja-JP");
        SelectionCommandProjection translated = SelectionCommandProjection.Create(open.Source, japanese.Get);
        CommandSelectionCandidate candidate = open.Source.Candidates.OfType<CommandSelectionCandidate>()
            .Single(row => row.Command.Intent == UserIntent.Refresh);
        CommandPaletteRow before = Assert.IsInstanceOfType<CommandPaletteRow>(english.Resolve(candidate));
        CommandPaletteRow after = Assert.IsInstanceOfType<CommandPaletteRow>(translated.Resolve(candidate));
        SelectionPickerOpen visible = visibleContext.Open();

        Assert.AreNotEqual(before.Title, after.Title);
        Assert.AreSame(before, english.Resolve(candidate));
        Assert.AreSame(candidate.Command, before.Candidate);
        Assert.AreSame(candidate.Command, after.Candidate);
        Assert.AreEqual(before.AutomationId, after.AutomationId);
        _ = Assert.ThrowsExactly<ArgumentException>(() =>
            SelectionCommandProjection.Create(visible.Source, japanese.Get));
        await context.Dispatcher.CompleteAsync(context.Stop());
        await visibleContext.Dispatcher.CompleteAsync(visibleContext.Stop());
    }

    /// <summary>Localized unavailable commands remain refused; an available original command executes once through the real host.</summary>
    [TestMethod]
    public async Task SubmitWhenLocalizedCommandSelectedRetainsAvailabilityAndCanonicalDispatchAsync()
    {
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        PresentationResourceCatalog catalog = new("ja-JP");
        SelectionCommandProjection? captured = null;
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() =>
            context.Host.Open(SelectionSourceKind.Commands, source =>
            {
                captured = SelectionCommandProjection.Create(source, catalog.Get);
                return captured.SearchText;
            })));
        SelectionCommandProjection projection = Assert.IsInstanceOfType<SelectionCommandProjection>(captured);
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Host.Results);
        CommandSelectionCandidate unavailable = open.Source.Candidates.OfType<CommandSelectionCandidate>()
            .First(row => row.Command.Availability != CommandAvailability.Available);
        Assert.IsFalse(Assert.IsInstanceOfType<CommandPaletteRow>(projection.Resolve(unavailable)).IsAvailable);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, unavailable, context)));
        Assert.AreSame(open, context.Host.State);
        Assert.IsFalse(context.Pane.HasOwnedWork);
        CommandSelectionCandidate selected = open.Source.Candidates.OfType<CommandSelectionCandidate>()
            .Single(row => row.Command.Intent == UserIntent.SelectAll);

        Assert.IsTrue(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, selected, context)));
        await context.Dispatcher.UntilAsync(() => !context.Pane.HasOwnedWork);
        PaneState pane = Assert.IsInstanceOfType<PaneContentListed>(context.Commander.Current.Panes.Left.Content).State;
        Assert.AreEqual(2, pane.Selection.Count);
        Assert.IsFalse(context.Dispatcher.Invoke(() => context.Host.Submit(open, results, selected, context)));
        Assert.HasCount(0, context.Port.Requests);
        Assert.HasCount(0, context.Launcher.Requests);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(0, context.Defects);
    }

    private static void VerifyRows(SelectionSource source, SelectionCommandProjection projection, PresentationResourceCatalog catalog)
    {
        Assert.AreEqual(CommandCatalog.Commands.Count, projection.Count);
        for (int index = 0; index < source.Candidates.Count; index++)
        {
            CommandSelectionCandidate candidate = Assert.IsInstanceOfType<CommandSelectionCandidate>(source.Candidates[index]);
            CommandPaletteRow row = Assert.IsInstanceOfType<CommandPaletteRow>(projection.Resolve(candidate));
            Assert.AreSame(candidate.Command, row.Candidate);
            Assert.AreSame(CommandCatalog.Commands[index], row.Intent);
            Assert.AreEqual(catalog.Get(CommandLabelCatalog.LabelFor(row.Intent).ResourceKey), row.Title);
            Assert.AreEqual(candidate.Command.Availability == CommandAvailability.Available, row.IsAvailable);
            Assert.Contains(row.Title, row.AutomationName);
            if (!row.IsAvailable)
            {
                Assert.IsFalse(string.IsNullOrWhiteSpace(row.Reason));
            }
        }
    }
}
