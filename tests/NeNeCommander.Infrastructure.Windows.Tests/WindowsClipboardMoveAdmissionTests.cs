using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Global activation stays off. Probe only the system adapter's static policy and use private data for all calls.</summary>
[TestClass]
public sealed class WindowsClipboardMoveAdmissionTests
{
    /// <summary>The real adapter cannot opt into unbound Move publication or acquisition.</summary>
    [TestMethod]
    public void IsIsolatedMoveTrialWhenSystemSourceAlwaysRefuses()
    {
        IWindowsClipboardSource source = new WindowsClipboardSource();
        Assert.IsFalse(source.IsIsolatedMoveTrial);
    }

    /// <summary>Never expose a Cut or disturb the previous Copy on a non-isolated transport.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task PublishAsyncWhenMoveIsBlockedPreservesPreviousCopyAsync()
    {
        int registrations = 0;
        TestClipboardSource source = new() { IsIsolatedMoveTrial = false, DuringRegistration = () => registrations++ };
        await using WindowsFileClipboardPort port = new(source);
        FileSystemPath[] items = [WindowsLocalOperationTestContext.ParsePath(@"C:\item.txt")];
        Assert.AreSame(FileClipboardPublication.Published, await port.PublishAsync(items, OperationKind.Copy, CancellationToken.None));
        INativeWindowsFileOffer? copy = source.Published;
        Assert.AreSame(FileClipboardPublication.Refused, await port.PublishAsync(items, OperationKind.Move, CancellationToken.None));
        await port.DisposeAsync();
        Assert.AreEqual(1, registrations);
        Assert.AreEqual(1, source.Publications);
        Assert.AreSame(copy, source.Checked);
        Assert.AreSame(FileClipboardPublication.Published, port.ExitPublication);
    }

    /// <summary>Release an imported Move without exposing a request. A subsequent Copy still works on the same port.</summary>
    [TestMethod]
    [DataRow(1)]
    [DataRow(5)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    public async Task AcquireAsyncWhenMoveIsBlockedNeverDowngradesToCopyAsync(int copyEffect)
    {
        OwnedFileDropOffer move = new() { Effect = 2 };
        int baseline = TestClipboardSource.ReferenceCount(move);
        TestClipboardSource source = new() { IsIsolatedMoveTrial = false, Data = move };
        FileSystemPath target = WindowsLocalOperationTestContext.ParsePath(@"D:\target");
        await using WindowsFileClipboardPort port = new(source);
        await using IFilePasteOffer blocked = await port.AcquireAsync(target, CancellationToken.None);
        Assert.AreSame(FilePasteRequest.ExternalMoveUnsupported, blocked.Creation);
        Assert.IsNull(blocked.CutOrigin);
        Assert.AreEqual(1, move.PreferenceReads);
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(move));
        source.Data = new OwnedFileDropOffer { Effect = copyEffect };
        await using IFilePasteOffer next = await port.AcquireAsync(target, CancellationToken.None);
        Assert.AreSame(PasteNotification.Refused, await blocked.NotifyAsync(CancellationToken.None));
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(next.Creation);
        _ = Assert.IsInstanceOfType<CopyRequest>(accepted.Request);
        Assert.AreEqual(2, source.Calls);
    }
}
