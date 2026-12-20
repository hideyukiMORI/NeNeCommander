using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Real COM callbacks to a private receiver. No system format registration, clipboard access or file operations.</summary>
[TestClass]
public sealed class WindowsPasteAdvisoryTests
{
    private const int Performed = 0xC200;
    private const int Succeeded = 0xC201;

    /// <summary>Only the original object sees the advisory, once, on the acquisition apartment.</summary>
    [TestMethod]
    [DataRow(1)]
    [DataRow(2)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task NotifyAsyncWhenReplacedUsesOriginalIdentityAndExactOrderAsync(int effect)
    {
        Receiver sink = new();
        IsolatedSource source = new(sink, effect);
        OwnedFileDropOffer original = source.Inner.Data;
        int baseline = TestClipboardSource.ReferenceCount(original);
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer held = await AcquireAsync(port);
        source.Inner.Data = new OwnedFileDropOffer();
        Task<PasteNotification>? duplicate = null;
        sink.During = () => duplicate = held.NotifyAsync(CancellationToken.None);
        Assert.AreSame(PasteNotification.Delivered, await held.NotifyAsync(CancellationToken.None));
        Assert.IsNotNull(duplicate);
        Assert.AreSame(PasteNotification.Refused, await duplicate);
        Assert.AreSame(PasteNotification.Refused, await held.NotifyAsync(CancellationToken.None));
        Assert.AreSame(source.Inner.Apartment, sink.Apartment);
        Assert.AreEqual(1, source.Inner.Calls);
        Assert.AreEqual(0, source.Inner.Data.FileReads);
        Assert.AreEqual(1, original.FileReads);
        Assert.AreEqual(1, original.PreferenceReads);
        Assert.HasCount(effect, sink.Formats);
        Assert.AreEqual(Performed, sink.Formats[0]);
        Assert.AreEqual(effect == 1 ? 1 : 0, sink.Values[0]);
        if (effect == 2)
        {
            Assert.AreEqual(Succeeded, sink.Formats[1]);
            Assert.AreEqual(2, sink.Values[1]);
        }
        await held.DisposeAsync();
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(original));
    }

    /// <summary>Failures and noncanonical success codes at either stage cannot trigger retry or a later stage.</summary>
    [TestMethod]
    [DataRow(1, 1, 1)]
    [DataRow(2, 1, OwnedFileDropOffer.Unavailable)]
    [DataRow(2, 1, 1)]
    [DataRow(2, 2, OwnedFileDropOffer.Busy)]
    [DataRow(2, 2, 1)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task NotifyAsyncWhenCallIsAmbiguousStopsAtThatCallAsync(int effect, int index, int status)
    {
        Receiver sink = new() { FailAt = index, Status = status };
        await using WindowsFileClipboardPort port = new(new IsolatedSource(sink, effect));
        await using IFilePasteOffer held = await AcquireAsync(port);
        Assert.AreSame(PasteNotification.Uncertain, await held.NotifyAsync(CancellationToken.None));
        Assert.AreSame(PasteNotification.Refused, await held.NotifyAsync(CancellationToken.None));
        Assert.HasCount(index, sink.Formats);
    }

    /// <summary>Validate both required identifiers before any Move call.</summary>
    [TestMethod]
    [DataRow(15, Succeeded)]
    [DataRow(0x10000, Succeeded)]
    [DataRow((int)OwnedFileDropOffer.Preference, Succeeded)]
    [DataRow(Performed, 0)]
    [DataRow(Performed, Performed)]
    [DataRow(Performed, (int)OwnedFileDropOffer.Preference)]
    public async Task NotifyAsyncWhenFormatsAreInvalidRefusesBeforeCallingAsync(int first, int second)
    {
        Receiver sink = new();
        IsolatedSource source = new(sink, 2) { PerformedFormat = (uint)first, SucceededFormat = (uint)second };
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer held = await AcquireAsync(port);
        Assert.AreSame(PasteNotification.Refused, await held.NotifyAsync(CancellationToken.None));
        Assert.IsEmpty(sink.Formats);
    }

    /// <summary>A cancelled, stale or released lease has no second chance against a new acquisition.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task NotifyAsyncWhenCancelledOrReleasedNeverEntersReceiverAsync()
    {
        Receiver sink = new();
        await using WindowsFileClipboardPort port = new(new IsolatedSource(sink, 2));
        await using IFilePasteOffer held = await AcquireAsync(port);
        Assert.AreSame(PasteNotification.Refused, await held.NotifyAsync(new CancellationToken(true)));
        Assert.AreSame(PasteNotification.Refused, await held.NotifyAsync(CancellationToken.None));
        await held.DisposeAsync();
        await using IFilePasteOffer next = await AcquireAsync(port);
        Assert.AreSame(PasteNotification.Refused, await held.NotifyAsync(CancellationToken.None));
        Task close = port.DisposeAsync().AsTask();
        Assert.AreSame(PasteNotification.Refused, await next.NotifyAsync(CancellationToken.None));
        await next.DisposeAsync();
        await close;
        Assert.IsEmpty(sink.Formats);
    }

    /// <summary>Interruption after the first call preserves its uncertainty and suppresses PasteSucceeded.</summary>
    [TestMethod]
    [DataRow("Close")]
    [DataRow("Escape")]
    [DataRow("Release")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task NotifyAsyncWhenInterruptedDrainsBorrowedMediumBeforeReleaseAsync(string reason)
    {
        using CancellationTokenSource cancel = new();
        using ManualResetEvent resume = new(false);
        TaskCompletionSource entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Receiver sink = new()
        {
            During = () =>
            {
                entered.SetResult();
                Assert.IsTrue(resume.WaitOne(TimeSpan.FromSeconds(15)));
            }
        };
        IsolatedSource source = new(sink, 2);
        int baseline = TestClipboardSource.ReferenceCount(source.Inner.Data);
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer held = await AcquireAsync(port);
        Task<PasteNotification> pending = held.NotifyAsync(cancel.Token);
        Task drain = Task.CompletedTask;
        try
        {
            await entered.Task.WaitAsync(TimeSpan.FromSeconds(15));
            if (reason == "Escape")
            {
                cancel.Cancel();
            }
            else
            {
                drain = reason == "Close" ? port.DisposeAsync().AsTask() : held.DisposeAsync().AsTask();
                Assert.IsFalse(drain.IsCompleted);
            }
            Assert.IsFalse(pending.IsCompleted);
            Assert.IsGreaterThan(baseline, TestClipboardSource.ReferenceCount(source.Inner.Data));
        }
        finally
        {
            _ = resume.Set();
        }
        Assert.AreSame(PasteNotification.Uncertain, await pending);
        await held.DisposeAsync();
        await drain;
        Assert.HasCount(1, sink.Values);
        Assert.AreEqual(0, sink.Values[0]);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(source.Inner.Data));
    }

    /// <summary>Allocation failure before SetData and unsupported requests are known refusals.</summary>
    [TestMethod]
    public void SendWhenAllocationFailsOrRequestIsUnsupportedNeverAttemptsDelivery()
    {
        IsolatedSource source = new(new Receiver(), 1);
        FileSystemPath item = Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"C:\one")).Path;
        FileSystemPath target = Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"D:\target")).Path;
        FileOperationRequest copy = Assert.IsInstanceOfType<FileOperationRequestAccepted>(CopyRequest.Create([item], target)).Request;
        FileOperationRequest delete = Assert.IsInstanceOfType<FileOperationRequestAccepted>(DeleteRequest.Create([item], null)).Request;
        Assert.IsNull(WindowsClipboardData.Create([item], OperationKind.Copy, OwnedFileDropOffer.Preference, out WindowsClipboardData? data));
        Assert.IsNotNull(data);
        int allocations = 0;
        WindowsFileDropMedium medium = new(static _ => throw new AssertFailedException(), (_, _) =>
        {
            allocations++;
            return IntPtr.Zero;
        });
        WindowsPasteAdvisory advisory = new(data, OwnedFileDropOffer.Preference, medium);
        Assert.AreSame(PasteNotification.Refused, advisory.Send(source, delete, static () => false));
        Assert.AreEqual(0, allocations);
        Assert.AreSame(PasteNotification.Refused, advisory.Send(source, copy, static () => false));
        Assert.AreEqual(1, allocations);
    }

    /// <summary>A fault after claiming the notification must settle the notification, lease and lifetime.</summary>
    [TestMethod]
    public async Task NotifyAsyncWhenPumpFailsSettlesAllWaitersAsync()
    {
        Receiver sink = new();
        IsolatedSource source = new(sink, 2);
        int baseline = TestClipboardSource.ReferenceCount(source.Inner.Data);
        using ManualResetEvent resume = new(false);
        InvalidOperationException fault = new("Controlled notification pump failure");
        InvalidOperationException? notification = null;
        InvalidOperationException? release = null;
        InvalidOperationException shutdown = await Assert.ThrowsExactlyAsync<InvalidOperationException>(async () =>
        {
            await using WindowsFileClipboardPort port = new(source, wake =>
            {
                if (source.Inner.Calls == 0)
                {
                    WindowsClipboardApartment.PumpOnce(wake);
                    return;
                }
                Assert.IsTrue(resume.WaitOne(TimeSpan.FromSeconds(15)));
                throw fault;
            });
            release = await Assert.ThrowsExactlyAsync<InvalidOperationException>(async () =>
            {
                await using IFilePasteOffer held = await AcquireAsync(port);
                Task<PasteNotification> pending = held.NotifyAsync(CancellationToken.None);
                _ = resume.Set();
                notification = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => pending);
            });
        });
        Assert.AreSame(fault, notification);
        Assert.AreSame(fault, release);
        Assert.AreSame(fault, shutdown);
        Assert.IsEmpty(sink.Formats);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(source.Inner.Data));
    }

    private static async Task<IFilePasteOffer> AcquireAsync(WindowsFileClipboardPort port)
    {
        FileSystemPath destination = Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"D:\target")).Path;
        IFilePasteOffer offer = await port.AcquireAsync(destination, CancellationToken.None);
        _ = Assert.IsInstanceOfType<FileOperationRequestAccepted>(offer.Creation);
        return offer;
    }

    private sealed class IsolatedSource : IIsolatedPasteSource
    {
        internal IsolatedSource(Receiver receiver, int effect)
        {
            Inner.Data = new OwnedFileDropOffer { Effect = effect, Receive = receiver.Receive };
        }

        internal TestClipboardSource Inner { get; } = new();
        public uint PerformedFormat { get; init; } = Performed;
        public uint SucceededFormat { get; init; } = Succeeded;

        public uint RegisterPreference()
        {
            return Inner.RegisterPreference();
        }

        public int Acquire(out INativeWindowsFileOffer? data)
        {
            return Inner.Acquire(out data);
        }

        public int Publish(INativeWindowsFileOffer data)
        {
            throw new AssertFailedException();
        }

        public int IsCurrent(INativeWindowsFileOffer data)
        {
            throw new AssertFailedException();
        }
    }

    private sealed class Receiver
    {
        internal List<int> Formats { get; } = [];
        internal List<int> Values { get; } = [];
        internal Action? During { get; set; }
        internal Thread? Apartment { get; private set; }
        internal int FailAt { get; init; }
        internal int Status { get; init; }

        internal int Receive(IntPtr format, IntPtr medium, int release)
        {
            Apartment = Thread.CurrentThread;
            ushort id = unchecked((ushort)Marshal.ReadInt16(format));
            Assert.AreEqual(IntPtr.Zero, Marshal.ReadIntPtr(format, IntPtr.Size));
            Assert.AreEqual(1, Marshal.ReadInt32(format, 2 * IntPtr.Size));
            Assert.AreEqual(-1, Marshal.ReadInt32(format, (2 * IntPtr.Size) + 4));
            Assert.AreEqual(1, Marshal.ReadInt32(format, (2 * IntPtr.Size) + 8));
            Assert.AreEqual(0, release);
            Assert.AreEqual(IntPtr.Zero, Marshal.ReadIntPtr(medium, 2 * IntPtr.Size));
            Formats.Add(id);
            During?.Invoke();
            WindowsFileDropMedium reader = new();
            Assert.IsNull(reader.CopyBytes(medium, id, out ReadOnlyMemory<byte> bytes));
            Values.Add(BitConverter.ToInt32(bytes.Span));
            return Formats.Count == FailAt ? Status : 0;
        }
    }
}
