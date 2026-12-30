using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Panes;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Only the private publisher may request its delayed formats. No OS clipboard access.</summary>
[TestClass]
public sealed class WindowsClipboardCopyRenderingTests
{
    /// <summary>The native source exposes guarded requests but never admits Move.</summary>
    [TestMethod]
    public void WindowsClipboardSourceSupportsGuardedCopyOnly()
    {
        IWindowsClipboardSource source = new WindowsClipboardSource();
        _ = Assert.IsInstanceOfType<IWindowsClipboardRenderSource>(source);
        Assert.IsFalse(source.IsIsolatedMoveTrial);
    }

    /// <summary>One request per format on the publishing STA, even when disposal repeats.</summary>
    [TestMethod]
    public async Task DisposeAsyncWhenCopyStillOwnedRequestsBothFormatsOnceAsync()
    {
        RenderSource source = new();
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, OperationKind.Copy));
        Assert.AreEqual(0, source.Opens);
        await port.DisposeAsync();
        await port.DisposeAsync();

        Assert.AreSame(FileClipboardPublication.Published, port.ExitPublication);
        CollectionAssert.AreEqual(new uint[] { 15, 0xC211 }, source.Formats);
        Assert.AreEqual(1, source.Opens);
        Assert.AreEqual(1, source.Closes);
        Assert.AreEqual(4, source.OwnerReads);
        Assert.AreEqual(1, source.Publications);
        Assert.AreEqual(2, source.Checks);
    }

    /// <summary>Lose the owner window at capture or before, between or after the handle requests.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [DataRow(1, 0, 0)]
    [DataRow(2, 1, 0)]
    [DataRow(3, 1, 1)]
    [DataRow(4, 1, 2)]
    public async Task DisposeAsyncWhenOwnerChangesStopsAtFirstMismatchAsync(int change, int opens, int requests)
    {
        RenderSource source = new() { OwnerChange = change };
        await AssertUncertainAsync(source, opens, opens, requests);
        Assert.AreEqual(change, source.OwnerReads);
    }

    /// <summary>Even stable samples at close cannot revive a republished offer. Check again after opening.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [DataRow(3, 0)]
    [DataRow(4, 0)]
    [DataRow(5, 1)]
    public async Task DisposeAsyncWhenSequenceMovesNeverRequestsFormatsAsync(int change, int opens)
    {
        RenderSource source = new() { SequenceChange = change };
        await AssertUncertainAsync(source, opens, opens, 0);
    }

    /// <summary>Opening, either request and closing can fail. Never retry or close an unopened clipboard.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [DataRow(1, 0, 0)]
    [DataRow(2, 1, 1)]
    [DataRow(3, 1, 2)]
    [DataRow(4, 1, 2)]
    public async Task DisposeAsyncWhenNativeStepFailsReportsUncertaintyAsync(int step, int closes, int requests)
    {
        RenderSource source = new() { Failure = step };
        await AssertUncertainAsync(source, 1, closes, requests);
    }

    /// <summary>A COM failure during owner capture or a request cannot leave a positive result or leak the lock.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [DataRow(1, 0)]
    [DataRow(3, 1)]
    public async Task DisposeAsyncWhenOwnerThrowsReleasesOnlyAnOpenClipboardAsync(int step, int locks)
    {
        RenderSource source = new() { ThrowAt = step };
        await using WindowsFileClipboardPort port = new(source);
        FileClipboardPublication result = await PublishAsync(port, OperationKind.Copy);
        Assert.AreSame(step == 1 ? FileClipboardPublication.Uncertain : FileClipboardPublication.Published, result);
        await port.DisposeAsync();
        Assert.AreSame(FileClipboardPublication.Uncertain, port.ExitPublication);
        Assert.AreEqual(locks, source.Closes);
        Assert.AreEqual(locks, source.Formats.Count);
    }

    /// <summary>A successful isolated Move or an uncertain new publication retires all prior Copy state.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [DataRow(0)]
    [DataRow(1)]
    public async Task DisposeAsyncWhenNewSubmissionReplacesCopyNeverRendersOldFormatsAsync(int status)
    {
        RenderSource source = new();
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, OperationKind.Copy));
        source.PublicationStatus = status;
        FileClipboardPublication next = await PublishAsync(port, OperationKind.Move);
        await port.DisposeAsync();
        Assert.AreSame(status == 0 ? FileClipboardPublication.Published : FileClipboardPublication.Uncertain, next);
        Assert.AreSame(next, port.ExitPublication);
        Assert.AreEqual(0, source.Opens);
        Assert.AreEqual(1, source.OwnerReads);
    }

    /// <summary>A negative final OLE check blocks the Win32 request even if the window and sequence still match.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task DisposeAsyncWhenOleReportsReplacementDoesNotOpenAsync()
    {
        RenderSource source = new();
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, OperationKind.Copy));
        source.OwnerStatus = 1;
        await port.DisposeAsync();
        Assert.AreSame(FileClipboardPublication.Replaced, port.ExitPublication);
        Assert.AreEqual(0, source.Opens);
    }

    private static async Task AssertUncertainAsync(RenderSource source, int opens, int closes, int requests)
    {
        await using WindowsFileClipboardPort port = new(source);
        Assert.AreSame(FileClipboardPublication.Published, await PublishAsync(port, OperationKind.Copy));
        await port.DisposeAsync();
        Assert.AreSame(FileClipboardPublication.Uncertain, port.ExitPublication);
        Assert.AreEqual(opens, source.Opens);
        Assert.AreEqual(closes, source.Closes);
        Assert.AreEqual(requests, source.Formats.Count);
    }

    private static Task<FileClipboardPublication> PublishAsync(WindowsFileClipboardPort port, OperationKind preference)
    {
        return port.PublishAsync([WindowsLocalOperationTestContext.ParsePath(@"C:\sample.txt")], preference, CancellationToken.None);
    }

    private sealed class RenderSource : IWindowsClipboardRenderSource
    {
        private Thread? _publisher;
        private int _samples;
        private bool _open;

        public bool IsIsolatedMoveTrial => true;
        internal int SequenceChange { get; init; } = int.MaxValue;
        internal int OwnerChange { get; init; }
        internal int ThrowAt { get; init; }
        internal int Failure { get; init; }
        internal int PublicationStatus { get; set; }
        internal int OwnerStatus { get; set; }
        internal int OwnerReads { get; private set; }
        internal int Publications { get; private set; }
        internal int Checks { get; private set; }
        internal int Opens { get; private set; }
        internal int Closes { get; private set; }
        internal List<uint> Formats { get; } = [];

        public uint RegisterPreference()
        {
            return 0xC211;
        }

        public int Publish(INativeWindowsFileOffer data)
        {
            _publisher = Thread.CurrentThread;
            Publications++;
            return PublicationStatus;
        }

        public int IsCurrent(INativeWindowsFileOffer data)
        {
            Checks++;
            return OwnerStatus;
        }

        public uint ReadSequence()
        {
            _samples++;
            return _samples >= SequenceChange ? 499U : 494U;
        }

        public IntPtr ReadLocalOwner()
        {
            Assert.AreSame(_publisher, Thread.CurrentThread);
            OwnerReads++;
            if (OwnerReads == ThrowAt)
            {
                Marshal.ThrowExceptionForHR(OwnedFileDropOffer.Busy);
            }
            return OwnerChange != OwnerReads ? new IntPtr(7) : OwnerReads == 1 ? IntPtr.Zero : new IntPtr(8);
        }

        public bool TryOpen()
        {
            Assert.AreSame(_publisher, Thread.CurrentThread);
            Assert.IsFalse(_open);
            Opens++;
            _open = Failure != 1;
            return _open;
        }

        public bool TryRequest(uint format)
        {
            Assert.AreSame(_publisher, Thread.CurrentThread);
            Assert.IsTrue(_open);
            Formats.Add(format);
            return Failure != Formats.Count + 1;
        }

        public bool TryClose()
        {
            Assert.AreSame(_publisher, Thread.CurrentThread);
            Assert.IsTrue(_open);
            Closes++;
            _open = false;
            return Failure != 4;
        }

        public int Acquire(out INativeWindowsFileOffer? data)
        {
            throw new InvalidOperationException();
        }
    }
}
