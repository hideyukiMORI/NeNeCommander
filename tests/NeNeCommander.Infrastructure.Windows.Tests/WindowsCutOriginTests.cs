using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Use private COM wrappers only. No system clipboard, registration or file access.</summary>
[TestClass]
public sealed class WindowsCutOriginTests
{
    /// <summary>Two publications carry identical paths and effects. Only the latest exact object can match, once.</summary>
    [TestMethod]
    [DataRow("original")]
    [DataRow("earlier")]
    [DataRow("republished")]
    [DataRow("replaced")]
    [DataRow("changed")]
    [DataRow("uncertain")]
    [DataRow("exception")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task AcquireAsyncWhenIdenticalCutsRequireExactCurrentObjectAsync(string scenario)
    {
        LocalSource source = new();
        await using WindowsFileClipboardPort port = new(source);
        FileSystemPath[] items = [WindowsLocalOperationTestContext.ParsePath(@"C:\item.txt")];
        FileSystemPath target = WindowsLocalOperationTestContext.ParsePath(@"D:\target");
        FileCutOrigin latest = FileCutOrigin.Create();
        Assert.AreSame(FileClipboardPublication.Published,
            await port.PublishAsync(items, OperationKind.Move, CancellationToken.None, FileCutOrigin.Create()));
        INativeWindowsFileOffer? earlier = source.Current;
        source.Sequence++;
        Assert.AreSame(FileClipboardPublication.Published,
            await port.PublishAsync(items, OperationKind.Move, CancellationToken.None, latest));
        uint publishedSequence = source.Sequence;
        source.PrepareAcquisition(scenario, earlier);
        await using (IFilePasteOffer offer = await port.AcquireAsync(target, CancellationToken.None))
        {
            if (scenario == "changed")
            {
                Assert.AreSame(FilePasteRequest.ClipboardChanged, offer.Creation);
                Assert.AreSame(PasteNotification.Refused, await offer.NotifyAsync(CancellationToken.None));
            }
            else
            {
                FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(offer.Creation);
                _ = Assert.IsInstanceOfType<MoveRequest>(accepted.Request);
            }
            Assert.AreSame(scenario == "original" ? latest : null, offer.CutOrigin);
        }
        Assert.AreEqual(scenario is "earlier" or "republished" ? 2 : 3, source.Checks);
        // Returning to the earlier sequence cannot revive an origin lost on first acquisition.
        source.PrepareReplay(publishedSequence);
        await using IFilePasteOffer replay = await port.AcquireAsync(target, CancellationToken.None);
        _ = Assert.IsInstanceOfType<FileOperationRequestAccepted>(replay.Creation);
        Assert.IsNull(replay.CutOrigin);
        Assert.AreEqual(scenario is "earlier" or "republished" ? 2 : 3, source.Checks);
    }

    /// <summary>Cancellation during the last ownership check must not leak a proven origin through refusal.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task AcquireAsyncWhenCancelledDuringOwnerCheckDropsOriginAsync()
    {
        using CancellationTokenSource stop = new();
        LocalSource source = new();
        await using WindowsFileClipboardPort port = new(source);
        FileSystemPath[] items = [WindowsLocalOperationTestContext.ParsePath(@"C:\item.txt")];
        FileSystemPath target = WindowsLocalOperationTestContext.ParsePath(@"D:\target");
        Assert.AreSame(FileClipboardPublication.Published,
            await port.PublishAsync(items, OperationKind.Move, CancellationToken.None, FileCutOrigin.Create()));
        source.Supplied = source.Current;
        source.DuringCheck = stop.Cancel;
        await using IFilePasteOffer refused = await port.AcquireAsync(target, stop.Token);
        Assert.AreSame(FilePasteRequest.InvalidOffer, refused.Creation);
        Assert.IsNull(refused.CutOrigin);
        Assert.IsTrue(stop.IsCancellationRequested);
        Assert.AreEqual(2, source.Checks);
        source.DuringCheck = null;
        await using IFilePasteOffer replay = await port.AcquireAsync(target, CancellationToken.None);
        _ = Assert.IsInstanceOfType<FileOperationRequestAccepted>(replay.Creation);
        Assert.IsNull(replay.CutOrigin);
        Assert.AreEqual(2, source.Checks);
    }

    /// <summary>Foreign COM exporters have no local origin even with a matching effect.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task AcquireAsyncWhenForeignWrapperReleasesWithoutOriginAsync()
    {
        OwnedFileDropOffer foreign = new() { Effect = 2 };
        int baseline = TestClipboardSource.ReferenceCount(foreign);
        TestClipboardSource source = new() { Data = foreign };
        await using WindowsFileClipboardPort port = new(source);
        FileSystemPath[] items = [WindowsLocalOperationTestContext.ParsePath(@"C:\item.txt")];
        FileSystemPath target = WindowsLocalOperationTestContext.ParsePath(@"D:\target");
        Assert.AreSame(FileClipboardPublication.Published,
            await port.PublishAsync(items, OperationKind.Move, CancellationToken.None, FileCutOrigin.Create()));
        await using (IFilePasteOffer offer = await port.AcquireAsync(target, CancellationToken.None))
        {
            _ = Assert.IsInstanceOfType<FileOperationRequestAccepted>(offer.Creation);
            Assert.IsNull(offer.CutOrigin);
        }
        Assert.AreEqual(1, source.Checks);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(foreign));
    }

    /// <summary>Reject attaching a Cut origin to Copy before any call to the transport.</summary>
    [TestMethod]
    public async Task PublishAsyncWhenCopyCarriesCutOriginRefusesAsync()
    {
        TestClipboardSource source = new();
        await using WindowsFileClipboardPort port = new(source);
        FileSystemPath[] items = [WindowsLocalOperationTestContext.ParsePath(@"C:\item.txt")];
        Assert.AreSame(FileClipboardPublication.Refused,
            await port.PublishAsync(items, OperationKind.Copy, CancellationToken.None, FileCutOrigin.Create()));
        Assert.AreEqual(0, source.Publications);
    }

    /// <summary>The same exporter cannot revive a Cut whose initial ownership observation was unstable.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PublishAsyncWhenOwnerChangesDuringConfirmationRetiresCutAsync()
    {
        LocalSource source = new();
        source.DuringCheck = () => source.Sequence++;
        await using WindowsFileClipboardPort port = new(source);
        FileSystemPath[] items = [WindowsLocalOperationTestContext.ParsePath(@"C:\item.txt")];
        FileSystemPath target = WindowsLocalOperationTestContext.ParsePath(@"D:\target");

        Assert.AreSame(FileClipboardPublication.Uncertain,
            await port.PublishAsync(items, OperationKind.Move, CancellationToken.None, FileCutOrigin.Create()));
        source.DuringCheck = null;
        source.Supplied = source.Current;
        await using (IFilePasteOffer replay = await port.AcquireAsync(target, CancellationToken.None))
        {
            _ = Assert.IsInstanceOfType<FileOperationRequestAccepted>(replay.Creation);
            Assert.IsNull(replay.CutOrigin);
        }
        await port.DisposeAsync();

        Assert.AreSame(FileClipboardPublication.Uncertain, port.ExitPublication);
        Assert.AreEqual(1, source.Checks);
    }

    private sealed class LocalSource : IWindowsClipboardSource
    {
        public bool IsIsolatedMoveTrial => true;
        internal string Scenario { get; set; } = "original";
        internal INativeWindowsFileOffer? Current { get; private set; }
        internal INativeWindowsFileOffer? Supplied { get; set; }
        internal Action? DuringCheck { get; set; }
        internal int Checks { get; private set; }

        internal uint Sequence { get; set; } = 1;

        internal void PrepareReplay(uint publishedSequence)
        {
            Sequence = publishedSequence;
            DuringCheck = null;
            Scenario = "original";
            Supplied = Current;
        }

        internal void PrepareAcquisition(string scenario, INativeWindowsFileOffer? earlier)
        {
            Supplied = scenario == "earlier" ? earlier : Current;
            Scenario = scenario;
            if (scenario == "republished")
            {
                // The same exporter can be current again under a different clipboard publication.
                Sequence++;
            }
            if (scenario == "changed")
            {
                DuringCheck = () => Sequence++;
            }
        }

        public uint ReadSequence()
        {
            return Sequence;
        }

        public uint RegisterPreference()
        {
            return OwnedFileDropOffer.Preference;
        }

        public int Publish(INativeWindowsFileOffer data)
        {
            Current = data;
            return 0;
        }

        public int IsCurrent(INativeWindowsFileOffer data)
        {
            Checks++;
            DuringCheck?.Invoke();
            Assert.AreSame(Current, data);
            if (Scenario == "exception")
            {
                Marshal.ThrowExceptionForHR(unchecked((int)0x80004005), new IntPtr(-1));
            }
            return Scenario switch
            {
                "uncertain" => -1,
                "replaced" => 1,
                _ => 0,
            };
        }

        public int Acquire(out INativeWindowsFileOffer? data)
        {
            Assert.IsNotNull(Supplied);
            StrategyBasedComWrappers producer = new();
            IntPtr pointer = producer.GetOrCreateComInterfaceForObject(Supplied, CreateComInterfaceFlags.None);
            try
            {
                StrategyBasedComWrappers consumer = new();
                data = (INativeWindowsFileOffer)consumer.GetOrCreateObjectForComInstance(pointer, CreateObjectFlags.UniqueInstance);
                return 0;
            }
            finally
            {
                _ = Marshal.Release(pointer);
            }
        }
    }
}
