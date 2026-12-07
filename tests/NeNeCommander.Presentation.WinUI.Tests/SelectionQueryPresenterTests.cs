using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Selection;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves current query captions distinguish completion, waiting, failure and whole-query limits.</summary>
[TestClass]
public sealed class SelectionQueryPresenterTests
{
    /// <summary>Actual ranking replaces old counts with waiting and separates zero matches from a refused query.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public async Task PresentWhenQueryChangesUsesOnlyCurrentCompletionAsync(string locale)
    {
        PresentationResourceCatalog catalog = new(locale);
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen open = context.Open();
        Assert.AreEqual(catalog.Get("SelectionQueryWaiting"), Caption(context, catalog));
        await context.Dispatcher.UntilAsync(() => context.Host.Results is not null);
        string initial = Caption(context, catalog);
        Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, catalog.Get("SelectionQueryMatchesFormat"), 2), initial);
        SelectionPickerOpen one = await ChangeAsync(context, open, "alpha");
        Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, catalog.Get("SelectionQueryMatchesFormat"), 1), Caption(context, catalog));
        SelectionPickerOpen empty = await ChangeAsync(context, one, "no-such-match");
        Assert.AreEqual(catalog.Get("SelectionQueryEmpty"), Caption(context, catalog));
        _ = await ChangeAsync(context, empty, new string('x', 129));
        SelectionQueryReady limited = Assert.IsInstanceOfType<SelectionQueryReady>(context.Dispatcher.Invoke(context.Host.Observe).Query);
        Assert.AreEqual(SelectionResultStatus.QueryLengthLimit, limited.Results.Status);
        Assert.AreEqual(0, limited.Results.Candidates.Count);
        Assert.AreEqual(catalog.Get("SelectionQueryLengthLimit"), Caption(context, catalog));
        Assert.AreNotEqual(catalog.Get("SelectionQueryEmpty"), Caption(context, catalog));
        Assert.AreEqual(string.Format(CultureInfo.InvariantCulture, catalog.Get("SelectionQueryMatchesFormat"), 2), initial);
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.AreEqual(string.Empty, Caption(context, catalog));
        Assert.HasCount(0, context.Port.Requests);
        Assert.HasCount(0, context.Launcher.Requests);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>Every canonical published refusal retains its reason despite exposing the same empty candidate collection.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public async Task PresentWhenWholeQueryRefusedPreservesAllReasonsAsync(string locale)
    {
        PresentationResourceCatalog catalog = new(locale);
        using SelectionHostTestContext context = await SelectionHostTestContext.CreateAsync();
        SelectionPickerOpen open = Assert.IsInstanceOfType<SelectionPickerOpen>(
            context.Commander.Selection.OpenSelection(SelectionSourceKind.VisibleItems));
        SelectionResultStatus[] limits = [SelectionResultStatus.WorkLimitReached, SelectionResultStatus.SourceCountLimit,
            SelectionResultStatus.LabelLengthLimit, SelectionResultStatus.TotalTextLimit, SelectionResultStatus.QueryLengthLimit];
        string[] keys = ["SelectionQueryWorkLimit", "SelectionQuerySourceCountLimit", "SelectionQueryLabelLengthLimit",
            "SelectionQueryTotalTextLimit", "SelectionQueryLengthLimit"];
        HashSet<string> captions = new(StringComparer.Ordinal);
        for (int index = 0; index < limits.Length; index++)
        {
            open = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Commander.Selection.ChangeSelectionQuery(open,
                index.ToString(CultureInfo.InvariantCulture)));
            SelectionResults results = Assert.IsInstanceOfType<SelectionResults>(context.Commander.Selection.PublishSelection(open, open.Query, [], limits[index]));
            SelectionQueryReady observation = Assert.IsInstanceOfType<SelectionQueryReady>(context.Dispatcher.Invoke(context.Host.Observe).Query);
            Assert.AreSame(results, observation.Results);
            Assert.AreEqual(0, results.Candidates.Count);
            string caption = SelectionQueryPresenter.Present(observation, catalog.Get);
            Assert.AreEqual(catalog.Get(keys[index]), caption);
            Assert.AreNotEqual(catalog.Get("SelectionQueryEmpty"), caption);
            Assert.AreNotEqual(catalog.Get("SelectionQueryWorkerFailed"), caption);
            Assert.IsTrue(captions.Add(caption));
            Assert.IsFalse(string.IsNullOrWhiteSpace(caption));
            Assert.DoesNotContain(limits[index].GetType().Name, caption);
        }
        await context.Dispatcher.CompleteAsync(context.Stop());
        Assert.HasCount(5, captions);
        Assert.HasCount(0, context.Defects);
    }

    /// <summary>Pending work and a terminal worker defect never claim a completed empty result.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public void PresentWhenWorkPendingOrFailedHasDistinctLocalizedNotice(string locale)
    {
        PresentationResourceCatalog catalog = new(locale);
        string waiting = SelectionQueryPresenter.Present(new SelectionQueryWaiting(), catalog.Get);
        string failure = SelectionQueryPresenter.Present(new SelectionQueryWorkerFailed(), catalog.Get);
        Assert.AreEqual(catalog.Get("SelectionQueryWaiting"), waiting);
        Assert.AreEqual(catalog.Get("SelectionQueryWorkerFailed"), failure);
        Assert.AreNotEqual(waiting, failure);
        Assert.AreNotEqual(catalog.Get("SelectionQueryEmpty"), waiting);
        Assert.AreNotEqual(catalog.Get("SelectionQueryEmpty"), failure);
        Assert.DoesNotContain(nameof(SelectionQueryWorkerFailed), failure);
    }

    /// <summary>An inactive scope cannot leave a notice behind or resolve a resource.</summary>
    [TestMethod]
    public void PresentWhenInactiveDoesNotResolveResources()
    {
        string caption = SelectionQueryPresenter.Present(new SelectionQueryInactive(),
            _ => throw new InvalidOperationException("Inactive queries must not resolve resources."));
        Assert.AreEqual(string.Empty, caption);
    }

    /// <summary>Changing the catalog affects the next presentation without mutating retained text.</summary>
    [TestMethod]
    public void PresentWhenLanguageChangesKeepsPreviouslyRenderedText()
    {
        SelectionQueryWaiting observation = new();
        string english = SelectionQueryPresenter.Present(observation, PresentationResourceCatalog.English.Get);
        PresentationResourceCatalog japanese = new("ja-JP");
        string translated = SelectionQueryPresenter.Present(observation, japanese.Get);
        Assert.AreEqual("Searching…", english);
        Assert.AreEqual("検索中…", translated);
        Assert.AreNotEqual(english, translated);
    }

    private static string Caption(SelectionHostTestContext context, PresentationResourceCatalog catalog)
    {
        return SelectionQueryPresenter.Present(context.Dispatcher.Invoke(context.Host.Observe).Query, catalog.Get);
    }

    private static async Task<SelectionPickerOpen> ChangeAsync(SelectionHostTestContext context, SelectionPickerOpen open, string text)
    {
        SelectionPickerOpen next = Assert.IsInstanceOfType<SelectionPickerOpen>(context.Dispatcher.Invoke(() => context.Host.Query(open, text)));
        _ = Assert.IsInstanceOfType<SelectionQueryWaiting>(context.Dispatcher.Invoke(context.Host.Observe).Query);
        await context.Dispatcher.UntilAsync(() => ReferenceEquals(context.Host.Results?.Query, next.Query));
        return next;
    }
}
