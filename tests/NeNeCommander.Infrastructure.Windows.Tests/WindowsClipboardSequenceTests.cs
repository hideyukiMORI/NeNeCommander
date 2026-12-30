using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Script changes to one private transport. Never inspect the system clipboard.</summary>
[TestClass]
public sealed class WindowsClipboardSequenceTests
{
    /// <summary>Reject changes even when all bytes and the retained wrapper are otherwise valid.</summary>
    [TestMethod]
    [DataRow("acquire")]
    [DataRow("files")]
    [DataRow("query")]
    [DataRow("effect")]
    [DataRow("absence")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task AcquireAsyncWhenSequenceChangesDiscardsBothFormatsAndReleasesAsync(string phase)
    {
        uint sequence = uint.MaxValue;
        int samples = 0;
        OwnedFileDropOffer data = new()
        {
            Effect = 1,
            QueryStatus = phase == "absence" ? OwnedFileDropOffer.Unavailable : 0,
            AfterFiles = ChangeAt("files"),
            AfterQuery = ChangeAt("query"),
            AfterPreference = ChangeAt("effect"),
            AfterNext = ChangeAt("absence"),
        };
        int baseline = TestClipboardSource.ReferenceCount(data);
        TestClipboardSource source = new()
        {
            Data = data,
            Sequence = () =>
            {
                samples++;
                return sequence;
            },
            DuringAcquire = ChangeAt("acquire"),
        };
        FileSystemPath target = WindowsLocalOperationTestContext.ParsePath(@"D:\target");
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer rejected = await port.AcquireAsync(target, CancellationToken.None);
        await AssertDiscardedAsync(rejected, source, baseline);
        Assert.AreEqual(phase == "acquire" ? 0 : 1, data.FileReads);
        Assert.AreEqual(1u, sequence);
        Assert.AreEqual(phase == "acquire" ? 2 : 3, samples);
        await AssertFreshCopyAsync(source, port, target);

        Action? ChangeAt(string point)
        {
            return phase == point ? () => sequence = 1 : null;
        }
    }

    private static async Task AssertDiscardedAsync(IFilePasteOffer rejected, TestClipboardSource source, int baseline)
    {
        Assert.AreSame(FilePasteRequest.ClipboardChanged, rejected.Creation);
        Assert.AreSame(PasteNotification.Refused, await rejected.NotifyAsync(CancellationToken.None));
        Assert.AreEqual(1, source.Calls);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(source.Data));
    }

    private static async Task AssertFreshCopyAsync(TestClipboardSource source, WindowsFileClipboardPort port, FileSystemPath target)
    {
        source.Data = new OwnedFileDropOffer { Effect = 1, ItemPath = @"C:\fresh.txt" };
        await using IFilePasteOffer fresh = await port.AcquireAsync(target, CancellationToken.None);
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(fresh.Creation);
        CopyRequest copy = Assert.IsInstanceOfType<CopyRequest>(accepted.Request);
        Assert.HasCount(1, copy.Sources);
        Assert.AreEqual(source.Data.ItemPath, copy.Sources[0].CanonicalText);
        Assert.AreEqual(1, source.Data.FileReads);
        Assert.AreEqual(2, source.Calls);
    }

    /// <summary>Missing sequence information at each sample is a veto even if every other sample matches.</summary>
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task AcquireAsyncWhenSequenceUnavailableStopsAtThatSampleAsync(int missing)
    {
        int samples = 0;
        OwnedFileDropOffer data = new() { Effect = 5 };
        int baseline = TestClipboardSource.ReferenceCount(data);
        TestClipboardSource source = new() { Data = data, Sequence = () => ++samples == missing ? 0u : 19u };
        await using WindowsFileClipboardPort port = new(source);
        FileSystemPath target = WindowsLocalOperationTestContext.ParsePath(@"D:\target");
        await using IFilePasteOffer rejected = await port.AcquireAsync(target, CancellationToken.None);
        Assert.AreSame(FilePasteRequest.InvalidOffer, rejected.Creation);
        Assert.AreEqual(missing, samples);
        Assert.AreEqual(missing == 1 ? 0 : 1, source.Calls);
        Assert.AreEqual(missing == 3 ? 1 : 0, data.FileReads);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(data));
    }

    /// <summary>No fresh query at conflict completion or release. Ownership stays with the acquired object.</summary>
    [TestMethod]
    public async Task AcquireAsyncWhenStableRetainsOneDecodedOfferAfterReplacementAsync()
    {
        uint sequence = 17;
        int samples = 0;
        Thread? apartment = null;
        TestClipboardSource source = new()
        {
            Data = new OwnedFileDropOffer { Effect = 1 },
            Sequence = () =>
            {
                samples++;
                apartment ??= Thread.CurrentThread;
                Assert.AreSame(apartment, Thread.CurrentThread);
                return sequence;
            },
        };
        await using WindowsFileClipboardPort port = new(source);
        FileSystemPath target = WindowsLocalOperationTestContext.ParsePath(@"D:\target");
        await using (IFilePasteOffer offer = await port.AcquireAsync(target, CancellationToken.None))
        {
            sequence++;
            FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(offer.Creation);
            _ = Assert.IsInstanceOfType<CopyRequest>(accepted.Request);
            Assert.AreSame(source.Apartment, apartment);
        }
        await port.DisposeAsync();
        Assert.AreEqual(1, source.Calls);
        Assert.AreEqual(3, samples);
    }

    /// <summary>A cancellation during the initial sample cannot start a foreign acquisition.</summary>
    [TestMethod]
    public async Task AcquireAsyncWhenCancelledDuringSequenceReadNeverAcquiresAsync()
    {
        using CancellationTokenSource stop = new();
        TestClipboardSource source = new()
        {
            Sequence = () =>
            {
                stop.Cancel();
                return 3;
            },
        };
        await using WindowsFileClipboardPort port = new(source);
        FileSystemPath target = WindowsLocalOperationTestContext.ParsePath(@"D:\target");
        await using IFilePasteOffer refused = await port.AcquireAsync(target, stop.Token);
        Assert.AreSame(FilePasteRequest.InvalidOffer, refused.Creation);
        Assert.AreEqual(0, source.Calls);
    }
}
