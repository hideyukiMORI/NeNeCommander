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

/// <summary>One real OLE apartment with private, controlled registration and no global clipboard access.</summary>
[TestClass]
public sealed class WindowsClipboardPublicationTests
{
    /// <summary>The STA renders the admitted batch even when the caller changes its source array during registration.</summary>
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    public async Task PublishAsyncWhenSelectionChangesRetainsTheOriginalAndUsesThePasteApartmentAsync(int effect)
    {
        OperationKind preference = effect == 1 ? OperationKind.Copy : OperationKind.Move;
        FileSystemPath[] items = [Parse(@"C:\一"), Parse(@"C:\二")];
        FileOperationRequestCreation? read = null;
        TestClipboardSource source = new()
        {
            DuringRegistration = () => Array.Clear(items),
            DuringPublication = data =>
            {
                WindowsFileDropReader reader = new(new WindowsFileDropMedium());
                read = reader.Read(data, OwnedFileDropOffer.Preference, Parse(@"D:\target"), CancellationToken.None);
            }
        };
        await using WindowsFileClipboardPort port = new(source);
        FileClipboardPublication result = await port.PublishAsync(items, preference, CancellationToken.None);
        Assert.AreSame(FileClipboardPublication.Published, result);
        Assert.AreSame(source.Published, source.Checked);
        Assert.AreEqual(1, source.Publications);
        Assert.AreEqual(1, source.Checks);
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(read);
        Assert.AreEqual(effect == 1 ? typeof(CopyRequest) : typeof(MoveRequest), accepted.Request.GetType());
        Assert.HasCount(2, accepted.Request.Sources);
        Assert.AreEqual(@"C:\一", accepted.Request.Sources[0].CanonicalText);
        Assert.AreEqual(@"C:\二", accepted.Request.Sources[1].CanonicalText);

        await using IFilePasteOffer held = await port.AcquireAsync(Parse(@"D:\target"), CancellationToken.None);
        Assert.AreSame(source.Apartment, source.PublicationApartment);
        Assert.AreSame(source.Apartment, source.CheckApartment);
        Assert.AreSame(FileClipboardPublication.Refused, await PublishAsync(port));
        Assert.AreEqual(1, source.Publications);
    }

    /// <summary>A successful write followed by an unstable positive answer cannot confirm a publication.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [DataRow(0, 9)]
    [DataRow(9, 0)]
    [DataRow(9, 10)]
    [DataRow(9, 9)]
    public async Task PublishAsyncWhenOwnerReportsSuccessRequiresStableSamplesAsync(int before, int after)
    {
        int samples = 0;
        uint sequence = 0;
        Thread? apartment = null;
        TestClipboardSource source = new()
        {
            DuringPublication = _ => sequence = (uint)before,
            DuringCheck = () => sequence = (uint)after,
            Sequence = () =>
            {
                samples++;
                apartment ??= Thread.CurrentThread;
                Assert.AreSame(apartment, Thread.CurrentThread);
                return sequence;
            },
        };
        await using WindowsFileClipboardPort port = new(source);

        FileClipboardPublication result = await PublishAsync(port);

        Assert.AreSame(before != 0 && before == after ? FileClipboardPublication.Published : FileClipboardPublication.Uncertain, result);
        Assert.AreSame(source.PublicationApartment, apartment);
        Assert.AreEqual(before == 0 ? 1 : 2, samples);
        Assert.AreEqual(before == 0 ? 0 : 1, source.Checks);
        Assert.AreEqual(1, source.Publications);
    }

    /// <summary>Failure at either post-write sample leaves no confirmed object to check at exit.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [DataRow(1)]
    [DataRow(2)]
    public async Task PublishAsyncWhenSampleFailsAfterWriteNeverRetriesAsync(int failure)
    {
        int samples = 0;
        TestClipboardSource source = new()
        {
            Sequence = () =>
            {
                if (++samples == failure)
                {
                    FailCom();
                }
                return 7;
            },
        };
        await using WindowsFileClipboardPort port = new(source);

        Assert.AreSame(FileClipboardPublication.Uncertain, await PublishAsync(port));
        await port.DisposeAsync();

        Assert.AreSame(FileClipboardPublication.Uncertain, port.ExitPublication);
        Assert.AreEqual(failure, samples);
        Assert.AreEqual(failure - 1, source.Checks);
        Assert.AreEqual(1, source.Publications);
    }

    /// <summary>Neither an unsuccessful write nor an uncertain ownership check authorizes retry.</summary>
    [TestMethod]
    [DataRow(OwnedFileDropOffer.Busy, 0)]
    [DataRow(1, 0)]
    [DataRow(0, OwnedFileDropOffer.Busy)]
    [DataRow(0, 2)]
    public async Task PublishAsyncWhenNativeOutcomeIsAmbiguousNeverRetriesAsync(int write, int check)
    {
        TestClipboardSource source = new() { PublicationStatus = write, OwnerStatus = check };
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Uncertain, await PublishAsync(port));
        Assert.AreEqual(1, source.Publications);
        Assert.AreEqual(write == 0 ? 1 : 0, source.Checks);
        Assert.AreEqual(0, source.Calls);
    }

    /// <summary>Failures before submission differ from exceptions during or after it.</summary>
    [TestMethod]
    public async Task PublishAsyncWhenComThrowsDistinguishesAttemptedDeliveryAsync()
    {
        TestClipboardSource registration = new() { DuringRegistration = FailCom };
        await using WindowsFileClipboardPort before = new(registration);
        Assert.AreSame(FileClipboardPublication.Refused, await PublishAsync(before));
        Assert.AreEqual(0, registration.Publications);

        TestClipboardSource publication = new() { DuringPublication = static _ => FailCom() };
        await using WindowsFileClipboardPort during = new(publication);
        Assert.AreSame(FileClipboardPublication.Uncertain, await PublishAsync(during));
        Assert.AreEqual(1, publication.Publications);
        Assert.AreEqual(0, publication.Checks);

        TestClipboardSource check = new() { DuringCheck = FailCom };
        await using WindowsFileClipboardPort after = new(check);
        Assert.AreSame(FileClipboardPublication.Uncertain, await PublishAsync(after));
        Assert.AreEqual(1, check.Publications);
        Assert.AreEqual(1, check.Checks);
    }

    /// <summary>Copy and Cut cannot publish an invalid batch, even a valid prefix.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-016")]
    public async Task PublishAsyncWhenBatchIsInvalidNeverWritesAsync()
    {
        TestClipboardSource source = new();
        await using WindowsFileClipboardPort port = new(source);
        FileSystemPath item = Parse(@"C:\one");
        Assert.AreSame(FileClipboardPublication.Refused, await port.PublishAsync([], OperationKind.Copy, CancellationToken.None));
        Assert.AreSame(FileClipboardPublication.Refused, await port.PublishAsync(
            new FileSystemPath[FilePasteRequest.MaximumItems + 1], OperationKind.Move, CancellationToken.None));
        Assert.AreSame(FileClipboardPublication.Refused,
            await port.PublishAsync([item, Parse(@"C:\ONE")], OperationKind.Move, CancellationToken.None));
        Assert.AreSame(FileClipboardPublication.Refused, await port.PublishAsync([item], OperationKind.Delete, CancellationToken.None));
        Assert.AreEqual(0, source.Publications);
        TestClipboardSource missing = new() { Preference = 0 };
        await using WindowsFileClipboardPort unregistered = new(missing);
        Assert.AreSame(FileClipboardPublication.Refused, await PublishAsync(unregistered));
        Assert.AreEqual(0, missing.Publications);
    }

    /// <summary>Both pre-cancellation and cancellation inside format registration precede the commit point.</summary>
    [TestMethod]
    public async Task PublishAsyncWhenCancelledBeforeSubmissionNeverWritesAsync()
    {
        using CancellationTokenSource stop = new();
        TestClipboardSource source = new() { DuringRegistration = stop.Cancel };
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Refused, await PublishAsync(port, stop.Token));
        Assert.AreSame(FileClipboardPublication.Refused, await PublishAsync(port, stop.Token));
        Assert.AreEqual(0, source.Publications);
        Assert.AreEqual(0, source.Checks);
    }

    /// <summary>Close after admission drains the call. The observed replacement must never be overwritten.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task DisposeAsyncWhenReplacedDuringPublicationDrainsWithoutRestoringAsync()
    {
        TaskCompletionSource entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using ManualResetEvent resume = new(false);
        TestClipboardSource source = new()
        {
            OwnerStatus = 1,
            DuringPublication = _ =>
            {
                entered.SetResult();
                Assert.IsTrue(resume.WaitOne(TimeSpan.FromSeconds(15)));
            }
        };
        await using WindowsFileClipboardPort port = new(source);
        Task<FileClipboardPublication> pending = PublishAsync(port);
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(15));
        Task close;
        try
        {
            await using IFilePasteOffer paste = await port.AcquireAsync(Parse(@"D:\target"), CancellationToken.None);
            Assert.AreSame(FilePasteRequest.InvalidOffer, paste.Creation);
            Assert.AreSame(FileClipboardPublication.Refused, await PublishAsync(port));
            close = port.DisposeAsync().AsTask();
            Assert.IsFalse(close.IsCompleted);
            Assert.IsFalse(pending.IsCompleted);
        }
        finally
        {
            _ = resume.Set();
        }
        Assert.AreSame(FileClipboardPublication.Replaced, await pending);
        await close;
        Assert.AreSame(FileClipboardPublication.Refused, await PublishAsync(port));
        Assert.AreEqual(1, source.Publications);
        Assert.AreEqual(1, source.Checks);
        Assert.AreSame(source.Published, source.Checked);
        Assert.AreEqual(0, source.Calls);
    }

    /// <summary>Cancellation after submission cannot erase an observed successful write.</summary>
    [TestMethod]
    public async Task PublishAsyncWhenCancellationArrivesDuringWritePreservesResultAsync()
    {
        using CancellationTokenSource stop = new();
        TestClipboardSource source = new() { DuringPublication = _ => stop.Cancel() };
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, stop.Token));
        Assert.IsTrue(stop.IsCancellationRequested);
        Assert.AreEqual(1, source.Publications);
        Assert.AreEqual(1, source.Checks);
    }

    /// <summary>A worker failure cannot strand publication or shutdown waiters.</summary>
    [TestMethod]
    public async Task PublishAsyncWhenWorkerFaultsPropagatesToBothWaitersAsync()
    {
        InvalidOperationException fault = new("Controlled failure");
        TestClipboardSource source = new() { DuringPublication = _ => throw fault };
        InvalidOperationException? publication = null;
        InvalidOperationException shutdown = await Assert.ThrowsExactlyAsync<InvalidOperationException>(async () =>
        {
            await using WindowsFileClipboardPort port = new(source);
            publication = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => PublishAsync(port));
        });
        Assert.AreSame(fault, publication);
        Assert.AreSame(fault, shutdown);
        Assert.AreEqual(1, source.Publications);
    }

    /// <summary>Stop or Escape after admission can retire a queued wake before the first provider call.</summary>
    [TestMethod]
    [DataRow("Stop")]
    [DataRow("Escape")]
    public async Task PublishAsyncWhenCancelledBeforeWorkerRunsSkipsRegistrationAsync(string action)
    {
        TaskCompletionSource idle = new(TaskCreationOptions.RunContinuationsAsynchronously);
        using ManualResetEvent resume = new(false);
        using CancellationTokenSource token = new();
        int registrations = 0;
        TestClipboardSource source = new() { DuringRegistration = () => registrations++ };
        await using WindowsFileClipboardPort port = new(source, wake =>
        {
            _ = idle.TrySetResult();
            Assert.IsTrue(resume.WaitOne(TimeSpan.FromSeconds(15)));
            WindowsClipboardApartment.PumpOnce(wake);
        });
        await idle.Task.WaitAsync(TimeSpan.FromSeconds(15));
        Task<FileClipboardPublication> pending = PublishAsync(port, token.Token);
        Task close = Task.CompletedTask;
        try
        {
            Assert.IsFalse(pending.IsCompleted);
            if (action == "Stop")
            {
                close = port.DisposeAsync().AsTask();
            }
            else
            {
                token.Cancel();
            }
        }
        finally
        {
            _ = resume.Set();
        }
        Assert.AreSame(FileClipboardPublication.Refused, await pending);
        await close;
        Assert.AreEqual(0, registrations);
        Assert.AreEqual(0, source.Publications);
    }

    private static void FailCom()
    {
        Marshal.ThrowExceptionForHR(OwnedFileDropOffer.Busy);
    }

    private static Task<FileClipboardPublication> PublishAsync(WindowsFileClipboardPort port, CancellationToken cancellationToken = default)
    {
        return port.PublishAsync([Parse(@"C:\one")], OperationKind.Move, cancellationToken);
    }

    private static FileSystemPath Parse(string path)
    {
        return Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path;
    }
}
