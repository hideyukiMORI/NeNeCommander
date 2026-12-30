using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Normal shutdown observes only a confirmed publication. All offers and status changes are private.</summary>
[TestClass]
public sealed class WindowsClipboardCloseTests
{
    /// <summary>No submitted object means no native ownership inquiry.</summary>
    [TestMethod]
    public async Task DisposeAsyncWhenNothingSubmittedSkipsOwnershipCheckAsync()
    {
        int samples = 0;
        TestClipboardSource source = new() { Sequence = () => (uint)++samples };
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Refused, await PublishAsync(port, OperationKind.Delete));
        await port.DisposeAsync();
        Assert.AreSame(FileClipboardPublication.Refused, port.ExitPublication);
        Assert.AreEqual(0, source.Checks);
        Assert.AreEqual(0, source.Publications);
        Assert.AreEqual(0, samples);
    }

    /// <summary>Only the newest confirmed identity survives. A later refusal never reached OLE.</summary>
    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(OwnedFileDropOffer.Busy)]
    [DataRow(2)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task DisposeAsyncWhenOwnershipChangesObservesOnlyLastSubmittedOfferAsync(int status)
    {
        int samples = 0;
        TestClipboardSource source = new()
        {
            Sequence = () =>
            {
                samples++;
                return 17;
            },
        };
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, OperationKind.Copy));
        INativeWindowsFileOffer? original = source.Published;
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, OperationKind.Move));
        INativeWindowsFileOffer? last = source.Published;
        Assert.AreNotSame(original, last);
        Assert.AreSame(FileClipboardPublication.Refused, await PublishAsync(port, OperationKind.Delete));
        Assert.AreEqual(4, samples);
        samples = 0;
        source.OwnerStatus = status;
        await port.DisposeAsync();
        FileClipboardPublication expected = status switch
        {
            0 => FileClipboardPublication.Published,
            1 => FileClipboardPublication.Replaced,
            _ => FileClipboardPublication.Uncertain,
        };
        Assert.AreSame(expected, port.ExitPublication);
        Assert.AreEqual(status == 0 ? 2 : 1, samples);
        Assert.AreSame(last, source.Checked);
        Assert.AreSame(source.PublicationApartment, source.CheckApartment);
        Assert.AreEqual(3, source.Checks);
        Assert.AreEqual(2, source.Publications);
        Assert.AreEqual(0, source.Calls);
    }

    /// <summary>A later attempt with uncertain delivery or known replacement must retire the old identity.</summary>
    [TestMethod]
    [DataRow(OwnedFileDropOffer.Busy, 0)]
    [DataRow(0, OwnedFileDropOffer.Busy)]
    [DataRow(0, 1)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task DisposeAsyncWhenSubmissionLosesConfirmationNeverFallsBackAsync(int write, int check)
    {
        TestClipboardSource source = new();
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, OperationKind.Move));
        source.PublicationStatus = write;
        source.OwnerStatus = check;
        FileClipboardPublication expected = check == 1 ? FileClipboardPublication.Replaced : FileClipboardPublication.Uncertain;
        Assert.AreSame(expected, await PublishAsync(port, OperationKind.Copy));
        source.OwnerStatus = 0;
        await port.DisposeAsync();
        Assert.AreSame(expected, port.ExitPublication);
        Assert.AreEqual(write == 0 ? 2 : 1, source.Checks);
        Assert.AreEqual(2, source.Publications);
    }

    /// <summary>Even a positive owner answer is inconclusive if the sampled clipboard changes during that call.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [DataRow(19, 24)]
    [DataRow(19, 0)]
    [DataRow(0, 0)]
    [DataRow(19, 19)]
    public async Task DisposeAsyncWhenOwnerReturnsSuccessRequiresStableNonzeroSamplesAsync(int before, int after)
    {
        uint sequence = 19;
        int samples = 0;
        Thread? apartment = null;
        TestClipboardSource source = new()
        {
            Sequence = () =>
            {
                samples++;
                apartment ??= Thread.CurrentThread;
                Assert.AreSame(apartment, Thread.CurrentThread);
                return sequence;
            },
        };
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, OperationKind.Copy));
        Assert.AreEqual(2, samples);
        samples = 0;
        sequence = (uint)before;
        source.DuringCheck = () => sequence = (uint)after;

        await port.DisposeAsync();

        Assert.AreSame(before != 0 && before == after ? FileClipboardPublication.Published : FileClipboardPublication.Uncertain,
            port.ExitPublication);
        Assert.AreSame(source.PublicationApartment, apartment);
        Assert.AreEqual(before == 0 ? 1 : 2, samples);
        Assert.AreEqual(before == 0 ? 1 : 2, source.Checks);
        Assert.AreEqual(1, source.Publications);
        Assert.AreEqual(0, source.Calls);
    }

    /// <summary>Neither sequence failure can authorize a retry, write or later ownership claim.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [DataRow(1)]
    [DataRow(2)]
    public async Task DisposeAsyncWhenSequenceFailsKeepsUncertainObservationAsync(int failingSample)
    {
        int samples = 0;
        bool closing = false;
        TestClipboardSource source = new()
        {
            Sequence = () =>
            {
                if (closing && ++samples == failingSample)
                {
                    Marshal.ThrowExceptionForHR(OwnedFileDropOffer.Busy);
                }
                return 19;
            },
        };
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, OperationKind.Copy));

        closing = true;
        await port.DisposeAsync();
        await port.DisposeAsync();

        Assert.AreSame(FileClipboardPublication.Uncertain, port.ExitPublication);
        Assert.AreEqual(failingSample, samples);
        Assert.AreEqual(failingSample, source.Checks);
        Assert.AreEqual(1, source.Publications);
        Assert.AreEqual(0, source.Calls);
    }

    /// <summary>Never retry a failed final observation or turn it into a successful close observation.</summary>
    [TestMethod]
    public async Task DisposeAsyncWhenFinalCheckThrowsComReturnsUncertainAsync()
    {
        TestClipboardSource source = new();
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, OperationKind.Copy));
        source.DuringCheck = static () => Marshal.ThrowExceptionForHR(OwnedFileDropOffer.Busy);
        await port.DisposeAsync();
        Assert.AreSame(FileClipboardPublication.Uncertain, port.ExitPublication);
        Assert.AreEqual(2, source.Checks);
        Assert.AreEqual(1, source.Publications);
    }

    /// <summary>The exact paste wrapper drains before a single final check. No gate spans a blocked call.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task DisposeAsyncWhenPasteIsHeldDrainsBeforeObservingAndWaitsForCheckAsync()
    {
        TestClipboardSource source = new();
        int baseline = TestClipboardSource.ReferenceCount(source.Data);
        TaskCompletionSource entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using ManualResetEvent resume = new(false);
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, OperationKind.Move));
        await using IFilePasteOffer offer = await port.AcquireAsync(Parse(@"D:\target"), CancellationToken.None);
        _ = Assert.IsInstanceOfType<FileOperationRequestAccepted>(offer.Creation);
        source.DuringCheck = () =>
        {
            Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(source.Data));
            entered.SetResult();
            Assert.IsTrue(resume.WaitOne(TimeSpan.FromSeconds(15)));
        };
        Task first = port.DisposeAsync().AsTask();
        Assert.AreEqual(1, source.Checks);
        await offer.DisposeAsync();
        try
        {
            await entered.Task.WaitAsync(TimeSpan.FromSeconds(15));
            Task second = port.DisposeAsync().AsTask();
            Assert.IsFalse(first.IsCompleted);
            Assert.IsFalse(second.IsCompleted);
            Assert.AreSame(FileClipboardPublication.Uncertain, port.ExitPublication);
            Assert.AreSame(FileClipboardPublication.Refused, await PublishAsync(port, OperationKind.Copy));
            source.OwnerStatus = 1;
            _ = resume.Set();
            await Task.WhenAll(first, second);
        }
        finally
        {
            _ = resume.Set();
        }
        Assert.AreSame(FileClipboardPublication.Replaced, port.ExitPublication);
        Assert.AreEqual(2, source.Checks);
        Assert.AreEqual(1, source.Publications);
    }

    /// <summary>Close must wait for the terminal format read and both COM wrappers before observing a replacement.</summary>
    [TestMethod]
    [DataRow(OwnedFileDropOffer.Busy)]
    [DataRow(1)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task DisposeAsyncWhenEnumerationEndsLateDrainsBeforeCheckingOwnerAsync(int endStatus)
    {
        TaskCompletionSource entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using ManualResetEvent resume = new(false);
        OwnedFileDropOffer data = HoldTerminalRead(endStatus, entered, resume);
        int baseline = TestClipboardSource.ReferenceCount(data);
        TestClipboardSource source = new() { Data = data, IsIsolatedMoveTrial = false };
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, OperationKind.Copy));
        source.DuringCheck = () => Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(data));
        source.OwnerStatus = 1;
        Task<IFilePasteOffer> pending = port.AcquireAsync(Parse(@"D:\target"), CancellationToken.None);
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(15));
        Task close = port.DisposeAsync().AsTask();
        try
        {
            Assert.IsFalse(close.IsCompleted);
            Assert.IsFalse(pending.IsCompleted);
            Assert.AreEqual(1, source.Checks);
            Assert.IsGreaterThan(baseline, TestClipboardSource.ReferenceCount(data));
            Assert.AreSame(FileClipboardPublication.Refused, await PublishAsync(port, OperationKind.Copy));
        }
        finally
        {
            _ = resume.Set();
        }
        await using IFilePasteOffer result = await pending.WaitAsync(TimeSpan.FromSeconds(15));
        await close.WaitAsync(TimeSpan.FromSeconds(15));
        Assert.AreSame(endStatus == OwnedFileDropOffer.Busy ? FilePasteRequest.ClipboardOpenFailed : FilePasteRequest.InvalidOffer,
            result.Creation);
        Assert.AreSame(PasteNotification.Refused, await result.NotifyAsync(CancellationToken.None));
        Assert.AreSame(FileClipboardPublication.Replaced, port.ExitPublication);
        Assert.AreEqual(1, source.Calls);
        Assert.AreEqual(1, source.Publications);
        Assert.AreEqual(2, source.Checks);
        Assert.AreEqual(2, data.Steps);
        Assert.AreEqual(0, data.PreferenceReads);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(data));
    }

    private static OwnedFileDropOffer HoldTerminalRead(int endStatus, TaskCompletionSource entered, ManualResetEvent resume)
    {
        int calls = 0;
        return new OwnedFileDropOffer()
        {
            QueryStatus = OwnedFileDropOffer.Unavailable,
            Formats = [15],
            EndStatus = endStatus,
            AfterNext = () =>
            {
                if (++calls == 2)
                {
                    entered.SetResult();
                    Assert.IsTrue(resume.WaitOne(TimeSpan.FromSeconds(15)));
                }
            },
        };
    }

    private static Task<FileClipboardPublication> PublishAsync(WindowsFileClipboardPort port, OperationKind kind)
    {
        return port.PublishAsync([Parse(@"C:\one")], kind, CancellationToken.None);
    }

    private static FileSystemPath Parse(string path)
    {
        return Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path;
    }
}
