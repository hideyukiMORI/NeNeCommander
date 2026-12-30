using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;

namespace NeNeCommander.Application.Tests;

/// <summary>Checks capture of visible sources with no clipboard or file effects.</summary>
[TestClass]
public sealed class FileClipboardOfferTests
{
    /// <summary>Cut keeps the exact selected paths even after selection and side change.</summary>
    [TestMethod]
    public async Task CaptureWhenSelectionExistsFreezesSelectedItemsWithoutFocusedExtra()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        DirectoryListing left = DualPaneSessionTestContext.Listing(@"C:\left",
            ("a", DirectoryEntryKind.File), ("b", DirectoryEntryKind.File), ("c", DirectoryEntryKind.File));
        await context.ListBothAsync(left, DualPaneSessionTestContext.Listing(@"C:\right"));
        await ApplyAsync(context, UserIntent.ToggleSelection);
        await ApplyAsync(context, UserIntent.MoveNext);
        await ApplyAsync(context, UserIntent.ToggleSelection);
        await ApplyAsync(context, UserIntent.MoveNext);
        DualPaneSnapshot before = context.Panes.Current;
        Assert.AreSame(left.Entries[2].Path, DualPaneSessionTestContext.Focus(before.Left));

        FileClipboardOffer offer = Assert.IsInstanceOfType<FileClipboardOffer>(FileClipboardOffer.Capture(before, OperationKind.Move));
        await ApplyAsync(context, UserIntent.SelectAll);
        await ApplyAsync(context, UserIntent.ActivateOtherPane);

        Assert.AreSame(PaneSide.Left, offer.Side);
        Assert.AreSame(OperationKind.Move, offer.Preference);
        Assert.HasCount(2, offer.Sources);
        Assert.AreSame(left.Entries[0].Path, offer.Sources[0]);
        Assert.AreSame(left.Entries[1].Path, offer.Sources[1]);
        Assert.IsEmpty(context.Port.Calls);
    }

    /// <summary>Copy uses the active focus when no items are selected.</summary>
    [TestMethod]
    public async Task CaptureWhenRightPaneHasFocusUsesOnlyItsItem()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        DirectoryListing right = DualPaneSessionTestContext.Listing(@"D:\right", ("folder", DirectoryEntryKind.Directory));
        await context.ListBothAsync(DualPaneSessionTestContext.Listing(@"C:\left"), right);
        Assert.IsNull(FileClipboardOffer.Capture(context.Panes.Current, OperationKind.Copy));
        await ApplyAsync(context, UserIntent.ActivateOtherPane);

        FileClipboardOffer offer = Assert.IsInstanceOfType<FileClipboardOffer>(FileClipboardOffer.Capture(context.Panes.Current, OperationKind.Copy));

        Assert.AreSame(PaneSide.Right, offer.Side);
        Assert.AreSame(OperationKind.Copy, offer.Preference);
        Assert.HasCount(1, offer.Sources);
        Assert.AreSame(right.Entries[0].Path, offer.Sources[0]);
        Assert.IsEmpty(context.Port.Calls);
    }

    /// <summary>An empty or busy session cannot publish a stale selection.</summary>
    [TestMethod]
    public async Task CaptureWhenAnotherOperationOwnsInputOrKindIsInvalidDeclines()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        Assert.IsNull(FileClipboardOffer.Capture(context.Panes.Current, OperationKind.Move));
        await context.ListBothAsync(DualPaneSessionTestContext.Listing(@"C:\left", ("a", DirectoryEntryKind.File)),
            DualPaneSessionTestContext.Listing(@"C:\right"));
        Assert.IsNull(FileClipboardOffer.Capture(context.Panes.Current, OperationKind.Delete));
        await ApplyAsync(context, UserIntent.CreateDirectory);

        Assert.IsNull(FileClipboardOffer.Capture(context.Panes.Current, OperationKind.Move));
        Assert.IsEmpty(context.Port.Calls);
    }

    /// <summary>Never shrink an oversized selection to a prefix or focus fallback.</summary>
    [TestMethod]
    [DataRow(4096)]
    [DataRow(4097)]
    public async Task CaptureWhenSelectionReachesLimitPreservesAllOrNone(int count)
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        DirectoryListing left = DualPaneSessionTestContext.Listing(@"C:\left",
            [.. Enumerable.Range(0, count).Select(index => (index.ToString(CultureInfo.InvariantCulture), DirectoryEntryKind.File))]);
        await context.ListBothAsync(left, DualPaneSessionTestContext.Listing(@"C:\right"));
        await ApplyAsync(context, UserIntent.SelectAll);

        FileClipboardOffer? offer = FileClipboardOffer.Capture(context.Panes.Current, OperationKind.Copy);

        if (count == FilePasteRequest.MaximumItems)
        {
            Assert.IsNotNull(offer);
            Assert.HasCount(count, offer.Sources);
        }
        else
        {
            Assert.IsNull(offer);
        }
        Assert.IsEmpty(context.Port.Calls);
    }

    /// <summary>Missing inputs are composition errors even when no folder is listed.</summary>
    [TestMethod]
    public void CaptureWhenRequiredInputsAreAbsentRejectsBeforeLookingForItems()
    {
        using DualPaneSessionTestContext context = DualPaneSessionTestContext.Create();
        Assert.AreEqual("snapshot", NullGuardAssertions.AssertInternalMethodNullGuard(
            typeof(FileClipboardOffer), nameof(FileClipboardOffer.Capture), null, [null, OperationKind.Copy]).ParamName);
        Assert.AreEqual("preference", NullGuardAssertions.AssertInternalMethodNullGuard(
            typeof(FileClipboardOffer), nameof(FileClipboardOffer.Capture), null, [context.Panes.Current, null]).ParamName);
    }

    private static async Task ApplyAsync(DualPaneSessionTestContext context, UserIntent intent)
    {
        _ = await context.Panes.HandleAsync(intent, RecordingDualPaneObserver.Create(), CancellationToken.None);
    }
}
