using System;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Exercises OLE apartment lifetime with controlled, process-local offers only.</summary>
[TestClass]
public sealed class WindowsFileClipboardPortTests
{
    /// <summary>An invalid collaborator prevents apartment startup.</summary>
    [TestMethod]
    public void ConstructorWhenCollaboratorIsMissingRejectsBeforeStartup()
    {
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => new WindowsFileClipboardPort(null!));
        _ = Assert.ThrowsExactly<ArgumentNullException>(() => new WindowsFileClipboardPort(new TestClipboardSource(), null!));
        _ = Assert.ThrowsExactly<ArgumentNullException>(
            () => new WindowsFileClipboardPort(new TestClipboardSource(), WindowsClipboardApartment.PumpOnce, null!));
    }

    /// <summary>A synchronous failure leaves no port to dispose. Both signals must close before the exception escapes.</summary>
    [TestMethod]
    public void ConstructorWhenApartmentCannotStartReleasesSignalsAndPreservesFault()
    {
        InvalidOperationException fault = new("Controlled start failure");
        AutoResetEvent? wake = null;
        CancellationTokenSource? stop = null;
        TestClipboardSource source = new();
        Task FailBeforeStart(Action loop)
        {
            // Observe the unpublished owner without exposing either signal to the production starter.
            const BindingFlags Flags = BindingFlags.NonPublic | BindingFlags.Instance;
            WindowsFileClipboardPort owner = Assert.IsInstanceOfType<WindowsFileClipboardPort>(loop.Target);
            wake = Assert.IsInstanceOfType<AutoResetEvent>(typeof(WindowsFileClipboardPort).GetField("_wake", Flags)?.GetValue(owner));
            stop = Assert.IsInstanceOfType<CancellationTokenSource>(typeof(WindowsFileClipboardPort).GetField("_stop", Flags)?.GetValue(owner));
            Assert.IsFalse(wake.WaitOne(0));
            Assert.IsFalse(stop.Token.IsCancellationRequested);
            throw fault;
        }

        InvalidOperationException observed = Assert.ThrowsExactly<InvalidOperationException>(
            () => new WindowsFileClipboardPort(source, WindowsClipboardApartment.PumpOnce, FailBeforeStart));
        Assert.AreSame(fault, observed);
        Assert.IsNotNull(wake);
        Assert.IsTrue(wake.SafeWaitHandle.IsClosed);
        Assert.IsNotNull(stop);
        _ = Assert.ThrowsExactly<ObjectDisposedException>(() => _ = stop.Token);
        Assert.AreEqual(0, source.Calls);
    }

    /// <summary>The wake handle belongs to the running apartment until its last pumping wait has returned.</summary>
    [TestMethod]
    public async Task DisposeAsyncWhenPumpingKeepsWakeOpenUntilDrainAsync()
    {
        TaskCompletionSource<AutoResetEvent> entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using ManualResetEvent resume = new(false);
        await using WindowsFileClipboardPort port = new(new TestClipboardSource(), wake =>
        {
            _ = entered.TrySetResult(wake);
            Assert.IsTrue(resume.WaitOne(TimeSpan.FromSeconds(15)));
            Assert.IsFalse(wake.SafeWaitHandle.IsClosed);
        });
        AutoResetEvent pending = await entered.Task.WaitAsync(TimeSpan.FromSeconds(15));
        Task close = port.DisposeAsync().AsTask();
        try
        {
            Assert.IsFalse(close.IsCompleted);
            Assert.IsFalse(pending.SafeWaitHandle.IsClosed);
        }
        finally
        {
            _ = resume.Set();
        }
        await close;
        Assert.IsTrue(pending.SafeWaitHandle.IsClosed);
    }

    /// <summary>Conflicts may hold the original while the current clipboard changes. Nothing is written back.</summary>
    [TestMethod]
    public async Task AcquireAsyncWhenHeldRetainsOnlyOriginalUntilReleaseAsync()
    {
        TestClipboardSource source = new();
        OwnedFileDropOffer original = source.Data;
        int baseline = TestClipboardSource.ReferenceCount(original);
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer offer = await port.AcquireAsync(Destination(), CancellationToken.None);
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(offer.Creation);
        _ = Assert.IsInstanceOfType<MoveRequest>(accepted.Request);
        Assert.IsGreaterThan(baseline, TestClipboardSource.ReferenceCount(original));
        Thread? apartment = source.Apartment;
        Assert.IsNotNull(apartment);
        Assert.AreEqual(ApartmentState.STA, apartment.GetApartmentState());
        Assert.AreNotSame(Thread.CurrentThread, apartment);

        source.Data = new OwnedFileDropOffer { Effect = 1 };
        await using IFilePasteOffer competing = await port.AcquireAsync(Destination(), CancellationToken.None);
        Assert.AreSame(FilePasteRequest.InvalidOffer, competing.Creation);
        Assert.AreSame(PasteNotification.Refused, await offer.NotifyAsync(CancellationToken.None));
        Assert.AreEqual(1, source.Calls);
        Assert.AreEqual(0, source.Data.FileReads);
        await offer.DisposeAsync();
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(original));

        await using IFilePasteOffer next = await port.AcquireAsync(Destination(), CancellationToken.None);
        _ = Assert.IsInstanceOfType<CopyRequest>(Assert.IsInstanceOfType<FileOperationRequestAccepted>(next.Creation).Request);
        Assert.AreSame(apartment, source.Apartment);
        await offer.DisposeAsync();
        Assert.IsGreaterThan(0, TestClipboardSource.ReferenceCount(source.Data));
        Assert.AreEqual(2, source.Calls);
    }

    /// <summary>Stopping refuses new work but cannot abandon a delivered offer. Duplicate releases share the drain.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task DisposeAsyncWhenDeliveredWaitsForReleaseAsync()
    {
        TestClipboardSource source = new();
        int baseline = TestClipboardSource.ReferenceCount(source.Data);
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer offer = await port.AcquireAsync(Destination(), CancellationToken.None);
        Task first = port.DisposeAsync().AsTask();
        Task second = port.DisposeAsync().AsTask();
        Assert.IsFalse(first.IsCompleted);
        Assert.IsFalse(second.IsCompleted);
        await using IFilePasteOffer refused = await port.AcquireAsync(Destination(), CancellationToken.None);
        Assert.AreSame(FilePasteRequest.InvalidOffer, refused.Creation);
        Assert.IsGreaterThan(baseline, TestClipboardSource.ReferenceCount(source.Data));
        await Task.WhenAll(offer.DisposeAsync().AsTask(), offer.DisposeAsync().AsTask());
        await Task.WhenAll(first, second);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(source.Data));
        await using IFilePasteOffer stopped = await port.AcquireAsync(Destination(), CancellationToken.None);
        Assert.AreSame(FilePasteRequest.InvalidOffer, stopped.Creation);
        Assert.AreEqual(1, source.Calls);
    }

    /// <summary>Close during foreign GetData drains the call and releases its media without starting another read.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task DisposeAsyncWhenGetDataIsBlockedDrainsBeforeReturningAsync()
    {
        TaskCompletionSource entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using ManualResetEvent resume = new(false);
        OwnedFileDropOffer data = new()
        {
            AfterFiles = () =>
            {
                entered.SetResult();
                Assert.IsTrue(resume.WaitOne(TimeSpan.FromSeconds(15)));
            }
        };
        TestClipboardSource source = new() { Data = data };
        int baseline = TestClipboardSource.ReferenceCount(data);
        await using WindowsFileClipboardPort port = new(source);
        Task<IFilePasteOffer> acquisition = port.AcquireAsync(Destination(), CancellationToken.None);
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(15));
        Task close = port.DisposeAsync().AsTask();
        try
        {
            Assert.IsFalse(close.IsCompleted);
            Assert.IsFalse(acquisition.IsCompleted);
            Assert.IsGreaterThan(baseline, TestClipboardSource.ReferenceCount(data));
        }
        finally
        {
            _ = resume.Set();
        }
        await using IFilePasteOffer offer = await acquisition;
        Assert.AreSame(FilePasteRequest.InvalidOffer, offer.Creation);
        await close;
        Assert.AreEqual(0, data.Queries);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(data));
    }

    /// <summary>Cancelled acquisition does not touch the source. Late cancellation discards the returned wrapper.</summary>
    [TestMethod]
    public async Task AcquireAsyncWhenCancelledRejectsWithoutReadingAsync()
    {
        using CancellationTokenSource stop = new();
        TestClipboardSource source = new() { DuringAcquire = stop.Cancel };
        int baseline = TestClipboardSource.ReferenceCount(source.Data);
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer late = await port.AcquireAsync(Destination(), stop.Token);
        Assert.AreSame(FilePasteRequest.InvalidOffer, late.Creation);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(source.Data));
        await using IFilePasteOffer early = await port.AcquireAsync(Destination(), stop.Token);
        Assert.AreSame(FilePasteRequest.InvalidOffer, early.Creation);
        Assert.AreEqual(1, source.Calls);
        Assert.AreEqual(0, source.Data.FileReads);
    }

    /// <summary>Registration and acquisition failures are refusals, never implicit Copy or retries.</summary>
    [TestMethod]
    [DataRow(0, 0)]
    [DataRow(65536, 0)]
    [DataRow((int)OwnedFileDropOffer.Preference, OwnedFileDropOffer.Busy)]
    public async Task AcquireAsyncWhenNativeStepFailsRefusesWithoutRetryAsync(int format, int status)
    {
        TestClipboardSource source = new() { Preference = (uint)format, Status = status };
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer offer = await port.AcquireAsync(Destination(), CancellationToken.None);
        Assert.AreSame(status == OwnedFileDropOffer.Busy ? FilePasteRequest.ClipboardOpenFailed : FilePasteRequest.InvalidOffer,
            offer.Creation);
        Assert.AreEqual(status == 0 ? 0 : 1, source.Calls);
        Assert.AreEqual(0, source.Data.FileReads);
    }

    /// <summary>Failed foreign acquisition is translated to a typed refusal and releases the admission slot.</summary>
    [TestMethod]
    public async Task AcquireAsyncWhenProviderThrowsRefusesAndReopensAsync()
    {
        TestClipboardSource source = new() { DuringAcquire = static () => Marshal.ThrowExceptionForHR(OwnedFileDropOffer.Busy) };
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer first = await port.AcquireAsync(Destination(), CancellationToken.None);
        await using IFilePasteOffer next = await port.AcquireAsync(Destination(), CancellationToken.None);
        Assert.AreSame(FilePasteRequest.ClipboardOpenFailed, first.Creation);
        Assert.AreSame(FilePasteRequest.ClipboardOpenFailed, next.Creation);
        Assert.AreEqual(2, source.Calls);
    }

    /// <summary>Release the wrapper before returning a refusal if the Surface contention recurs.</summary>
    [TestMethod]
    public async Task AcquireAsyncWhenSecondReadFailsReleasesBeforeRefusalAsync()
    {
        TestClipboardSource source = new() { Data = new OwnedFileDropOffer { PreferenceStatus = OwnedFileDropOffer.Busy } };
        int baseline = TestClipboardSource.ReferenceCount(source.Data);
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer offer = await port.AcquireAsync(Destination(), CancellationToken.None);
        Assert.AreSame(FilePasteRequest.ClipboardOpenFailed, offer.Creation);
        Assert.AreEqual(1, source.Data.PreferenceReads);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(source.Data));
    }

    /// <summary>A later explicit acquisition reads only the replacement after an interrupted preference read.</summary>
    [TestMethod]
    public async Task AcquireAsyncWhenOpenFailsDoesNotRetryOrReusePreviousFilesAsync()
    {
        OwnedFileDropOffer first = new() { PreferenceStatus = OwnedFileDropOffer.Busy };
        TestClipboardSource source = new() { Data = first };
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer refused = await port.AcquireAsync(Destination(), CancellationToken.None);
        Assert.AreSame(FilePasteRequest.ClipboardOpenFailed, refused.Creation);
        source.Data = new OwnedFileDropOffer { Effect = 1, ItemPath = @"C:\fresh.txt" };
        Assert.AreEqual(1, source.Calls);
        Assert.AreEqual(0, source.Data.FileReads);

        await using IFilePasteOffer next = await port.AcquireAsync(Destination(), CancellationToken.None);
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(next.Creation);
        CopyRequest copy = Assert.IsInstanceOfType<CopyRequest>(accepted.Request);
        Assert.HasCount(1, copy.Sources);
        Assert.AreEqual(@"C:\fresh.txt", copy.Sources[0].CanonicalText);
        Assert.AreEqual(2, source.Calls);
        Assert.AreEqual(1, first.PreferenceReads);
        Assert.AreEqual(1, source.Data.FileReads);
    }

    /// <summary>Only a complete new enumeration can establish the absent-preference Copy default.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    [DataRow(OwnedFileDropOffer.Busy, 0)]
    [DataRow(0, 0)]
    [DataRow(0, 1)]
    [DataRow(0, 256)]
    public async Task AcquireAsyncWhenEnumerationIsInterruptedReleasesBeforeFreshPasteAsync(int enumerationStatus, int count)
    {
        OwnedFileDropOffer interrupted = new()
        {
            QueryStatus = OwnedFileDropOffer.Unavailable,
            EnumerationStatus = enumerationStatus,
            Formats = [.. Enumerable.Range(15, count).Select(value => (ushort)value)],
            EndStatus = OwnedFileDropOffer.Busy,
        };
        int baseline = TestClipboardSource.ReferenceCount(interrupted);
        TestClipboardSource source = new() { Data = interrupted };
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer refused = await port.AcquireAsync(Destination(), CancellationToken.None);
        Assert.AreSame(FilePasteRequest.ClipboardOpenFailed, refused.Creation);
        Assert.AreEqual(1, source.Calls);
        Assert.AreEqual(1, interrupted.FileReads);
        Assert.AreEqual(1, interrupted.Queries);
        Assert.AreEqual(1, interrupted.Enumerations);
        Assert.AreEqual(enumerationStatus == 0 ? count + 1 : 0, interrupted.Steps);
        Assert.AreEqual(0, interrupted.PreferenceReads);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(interrupted));

        source.Data = new OwnedFileDropOffer { ItemPath = @"C:\fresh.txt", QueryStatus = OwnedFileDropOffer.Unavailable };
        await using IFilePasteOffer next = await port.AcquireAsync(Destination(), CancellationToken.None);
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(next.Creation);
        CopyRequest copy = Assert.IsInstanceOfType<CopyRequest>(accepted.Request);
        Assert.HasCount(1, copy.Sources);
        Assert.AreEqual(@"C:\fresh.txt", copy.Sources[0].CanonicalText);
        Assert.AreEqual(2, source.Calls);
        Assert.AreEqual(1, source.Data.Enumerations);
        Assert.AreEqual(2, source.Data.Steps);
        Assert.AreEqual(0, source.Data.PreferenceReads);
    }

    /// <summary>A nominally successful call without a data object is still a refusal.</summary>
    [TestMethod]
    public async Task AcquireAsyncWhenSourceReturnsNoWrapperRejectsOfferAsync()
    {
        TestClipboardSource source = new() { Supply = static _ => null };
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer offer = await port.AcquireAsync(Destination(), CancellationToken.None);
        Assert.AreSame(FilePasteRequest.InvalidOffer, offer.Creation);
        Assert.AreEqual(1, source.Calls);
    }

    /// <summary>Unexpected worker failure terminates the admitted request and is observable at shutdown.</summary>
    [TestMethod]
    public async Task AcquireAsyncWhenApartmentFaultsCompletesBothWaitersAsync()
    {
        InvalidOperationException fault = new("Controlled failure");
        TestClipboardSource source = new() { DuringAcquire = () => throw fault };
        InvalidOperationException? acquisition = null;
        FileOperationRequestCreation? refused = null;
        InvalidOperationException shutdown = await Assert.ThrowsExactlyAsync<InvalidOperationException>(async () =>
        {
            await using WindowsFileClipboardPort port = new(source);
            acquisition = await Assert.ThrowsExactlyAsync<InvalidOperationException>(
                () => port.AcquireAsync(Destination(), CancellationToken.None));
            await using IFilePasteOffer closed = await port.AcquireAsync(Destination(), CancellationToken.None);
            refused = closed.Creation;
        });
        Assert.AreSame(fault, acquisition);
        Assert.AreSame(FilePasteRequest.InvalidOffer, refused);
        Assert.AreSame(fault, shutdown);
    }

    /// <summary>Failure inside the pumping wait releases the exact wrapper and faults the existing lease.</summary>
    [TestMethod]
    public async Task DisposeAsyncWhenPumpFailsAfterDeliveryReleasesAndReportsFailureAsync()
    {
        TestClipboardSource source = new();
        int baseline = TestClipboardSource.ReferenceCount(source.Data);
        InvalidOperationException fault = new("Controlled pump failure");
        TaskCompletionSource failed = new(TaskCreationOptions.RunContinuationsAsynchronously);
        InvalidOperationException? release = null;
        InvalidOperationException shutdown = await Assert.ThrowsExactlyAsync<InvalidOperationException>(async () =>
        {
            await using WindowsFileClipboardPort port = new(source, wake =>
            {
                if (source.Calls == 0)
                {
                    WindowsClipboardApartment.PumpOnce(wake);
                    return;
                }
                failed.SetResult();
                throw fault;
            });
            release = await Assert.ThrowsExactlyAsync<InvalidOperationException>(async () =>
            {
                await using IFilePasteOffer offer = await port.AcquireAsync(Destination(), CancellationToken.None);
                _ = Assert.IsInstanceOfType<FileOperationRequestAccepted>(offer.Creation);
                await failed.Task.WaitAsync(TimeSpan.FromSeconds(15));
            });
        });
        Assert.AreSame(fault, release);
        Assert.AreSame(fault, shutdown);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(source.Data));
    }

    private static FileSystemPath Destination()
    {
        return Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"D:\target")).Path;
    }
}
