using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Exercise the ordinary policy on a private transport. No global clipboard or filesystem calls.</summary>
[TestClass]
[TestCategory("Adversarial")]
[TestProperty("ThreatId", "ADV-005")]
public sealed class WindowsLocalCutTests
{
    private static FileSystemPath Item => WindowsLocalOperationTestContext.ParsePath(@"C:\item.txt");
    private static FileSystemPath Target => WindowsLocalOperationTestContext.ParsePath(@"D:\target");

    /// <summary>Only the first lease can carry the private paths and origin. Hold admission through its release.</summary>
    [TestMethod]
    public async Task AcquireAsyncWhenMarkerStillOwnedReturnsOriginalSelectionOnceAsync()
    {
        FileSystemPath item = Item;
        FileSystemPath target = Target;
        FileSystemPath[] selection = [item, WindowsLocalOperationTestContext.ParsePath(@"C:\二.txt")];
        TestClipboardSource source = new() { IsIsolatedMoveTrial = false, DuringRegistration = () => Array.Clear(selection) };
        await using WindowsFileClipboardPort port = new(source);
        FileCutOrigin origin = FileCutOrigin.Create();
        Assert.AreSame(FileClipboardPublication.Published, await port.PublishAsync(selection, OperationKind.Move, CancellationToken.None, origin));
        await using IFilePasteOffer offer = await port.AcquireAsync(target, CancellationToken.None);
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(offer.Creation);
        MoveRequest move = Assert.IsInstanceOfType<MoveRequest>(accepted.Request);
        Assert.AreSame(origin, offer.CutOrigin);
        Assert.AreSame(target, move.Destination);
        Assert.HasCount(2, move.Sources);
        Assert.AreSame(item, move.Sources[0]);
        Assert.AreEqual(@"C:\二.txt", move.Sources[1].CanonicalText);
        Assert.AreSame(PasteNotification.Refused, await offer.NotifyAsync(CancellationToken.None));
        await using IFilePasteOffer busy = await port.AcquireAsync(Target, CancellationToken.None);
        Assert.AreSame(FilePasteRequest.InvalidOffer, busy.Creation);
        Assert.AreEqual(0, source.Calls);
        Assert.AreSame(source.Published, source.Checked);
        await offer.DisposeAsync();
        await AssertRefusedAsync(port);
        Assert.AreEqual(1, source.Calls);
    }

    /// <summary>A different owner or an unstable or unavailable sequence cannot authorize movement.</summary>
    [TestMethod]
    [DataRow("owner")]
    [DataRow("uncertain")]
    [DataRow("lost")]
    [DataRow("new")]
    [DataRow("during")]
    [DataRow("cancel")]
    public async Task AcquireAsyncWhenOwnershipChangesRetiresTheCutAsync(string change)
    {
        uint sequence = 1;
        using CancellationTokenSource cancel = new();
        TestClipboardSource source = new() { IsIsolatedMoveTrial = false, Sequence = () => sequence };
        await using WindowsFileClipboardPort port = new(source);
        await PublishAsync(port);
        source.OwnerStatus = change switch { "owner" => 1, "uncertain" => -1, _ => 0 };
        sequence = change switch { "lost" => 0U, "new" => 2U, _ => 1U };
        source.DuringCheck = () =>
        {
            if (change == "during")
            {
                sequence++;
            }
            if (change == "cancel")
            {
                cancel.Cancel();
            }
        };
        await using IFilePasteOffer refused = await port.AcquireAsync(Target, cancel.Token);
        FileOperationRequestRejected expected = change switch
        {
            "owner" => FilePasteRequest.ExternalMoveUnsupported,
            "cancel" => FilePasteRequest.InvalidOffer,
            _ => FilePasteRequest.CutNotRetained,
        };
        Assert.AreSame(expected, refused.Creation);
        Assert.AreSame(PasteNotification.Refused, await refused.NotifyAsync(CancellationToken.None));
        Assert.IsNull(refused.CutOrigin);
        Assert.AreEqual(change == "owner" ? 1 : 0, source.Calls);
        source.DuringCheck = null;
        source.OwnerStatus = 0;
        sequence = 1;
        await AssertRefusedAsync(port);
        Assert.AreEqual(change == "owner" ? 2 : 1, source.Calls);
    }

    /// <summary>Prefer the replacement Copy after loss of marker ownership, with no residual Cut authority.</summary>
    [TestMethod]
    public async Task AcquireAsyncWhenExplorerCopyReplacesMarkerReadsNewCopyAsync()
    {
        TestClipboardSource source = new() { IsIsolatedMoveTrial = false, Data = new OwnedFileDropOffer { Effect = 5 } };
        await using WindowsFileClipboardPort port = new(source);
        await PublishAsync(port);
        source.OwnerStatus = 1;
        await using IFilePasteOffer offer = await port.AcquireAsync(Target, CancellationToken.None);
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(offer.Creation);
        CopyRequest copy = Assert.IsInstanceOfType<CopyRequest>(accepted.Request);
        Assert.AreEqual(source.Data.ItemPath, copy.Sources[0].CanonicalText);
        Assert.IsNull(offer.CutOrigin);
        Assert.AreEqual(1, source.Calls);
    }

    /// <summary>The two ends of the registered range are valid in either assignment.</summary>
    [TestMethod]
    [DataRow(0xC000, 0xFFFF)]
    [DataRow(0xFFFF, 0xC000)]
    public async Task PublishAsyncWhenFormatsAreDistinctAtBoundsAcceptsMarkerAsync(int marker, int preference)
    {
        TestClipboardSource source = new() { IsIsolatedMoveTrial = false, Marker = (uint)marker, Preference = (uint)preference };
        await using WindowsFileClipboardPort port = new(source);
        await PublishAsync(port);
        Assert.AreEqual(1, source.Publications);
    }

    /// <summary>Unusable identifiers never create a public transfer format.</summary>
    [TestMethod]
    [DataRow(0, 0xC123)]
    [DataRow(15, 0xC123)]
    [DataRow(0xC123, 0xC123)]
    [DataRow(0x10000, 0xC123)]
    [DataRow(0xC456, 0)]
    [DataRow(0xC456, 0x10000)]
    public async Task PublishAsyncWhenMarkerRegistrationFailsRefusesAsync(int marker, int preference)
    {
        TestClipboardSource source = new() { IsIsolatedMoveTrial = false, Marker = (uint)marker, Preference = (uint)preference };
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Refused,
            await port.PublishAsync([Item], OperationKind.Move, CancellationToken.None, FileCutOrigin.Create()));
        Assert.AreEqual(0, source.Publications);
    }

    /// <summary>A new publication retires the earlier private batch even when validation refuses the new one.</summary>
    [TestMethod]
    public async Task PublishAsyncWhenSecondCutIsDuplicateRetiresEarlierBatchAsync()
    {
        TestClipboardSource source = new() { IsIsolatedMoveTrial = false };
        await using WindowsFileClipboardPort port = new(source);
        await PublishAsync(port);
        Assert.AreSame(FileClipboardPublication.Refused,
            await port.PublishAsync([Item, Item], OperationKind.Move, CancellationToken.None, FileCutOrigin.Create()));
        Assert.AreEqual(1, source.Publications);
        await AssertRefusedAsync(port);
    }

    /// <summary>Cancellation during either registration or submission must not leave a usable Cut.</summary>
    [TestMethod]
    [DataRow("preference")]
    [DataRow("marker")]
    [DataRow("publish")]
    [DataRow("uncertain")]
    public async Task PublishAsyncWhenCancelledOrUncertainCannotAcquireMoveAsync(string phase)
    {
        using CancellationTokenSource cancel = new();
        TestClipboardSource source = new()
        {
            IsIsolatedMoveTrial = false,
            DuringRegistration = phase == "preference" ? cancel.Cancel : null,
            DuringMarker = phase == "marker" ? cancel.Cancel : null,
            DuringPublication = phase == "publish" ? _ => cancel.Cancel() : null,
            PublicationStatus = phase == "uncertain" ? -1 : 0
        };
        await using WindowsFileClipboardPort port = new(source);
        FileClipboardPublication result = await port.PublishAsync([Item], OperationKind.Move, cancel.Token, FileCutOrigin.Create());
        FileClipboardPublication expected = phase switch
        {
            "publish" => FileClipboardPublication.Published,
            "uncertain" => FileClipboardPublication.Uncertain,
            _ => FileClipboardPublication.Refused,
        };
        Assert.AreSame(expected, result);
        Assert.AreEqual(phase == "preference" ? 0 : 1, source.Registrations);
        Assert.AreEqual(phase is "publish" or "uncertain" ? 1 : 0, source.Publications);
        await AssertRefusedAsync(port);
        Assert.AreEqual(1, source.Calls);
    }

    private static async Task PublishAsync(WindowsFileClipboardPort port)
    {
        Assert.AreSame(FileClipboardPublication.Published,
            await port.PublishAsync([Item], OperationKind.Move, CancellationToken.None, FileCutOrigin.Create()));
    }

    private static async Task AssertRefusedAsync(WindowsFileClipboardPort port)
    {
        await using IFilePasteOffer offer = await port.AcquireAsync(Target, CancellationToken.None);
        // The test transport offers an ordinary external Move once the private batch is gone.
        Assert.AreSame(FilePasteRequest.ExternalMoveUnsupported, offer.Creation);
        Assert.IsNull(offer.CutOrigin);
    }
}
