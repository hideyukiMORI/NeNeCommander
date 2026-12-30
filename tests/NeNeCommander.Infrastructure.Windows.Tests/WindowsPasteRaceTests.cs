using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Two private clipboard consumers, independent gateways and real files under one owned root.</summary>
[TestClass]
public sealed class WindowsPasteRaceTests
{
    /// <summary>Resume an older conflict while the winner is notifying the shared offer about its completed move.</summary>
    [TestMethod]
    [DataRow("Before")]
    [DataRow("During")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-005")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task ResumeAsyncWhenAnotherConsumerMovesAndRecreatesSourcePreservesAllIdentitiesAsync(string timing)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.WriteFile("item.txt", "original");
        FileObjectIdentity original = Identity(path);
        FileSystemPath firstTarget = WindowsLocalOperationTestContext.ParsePath(root.CreateDirectory("first"));
        FileSystemPath secondTarget = WindowsLocalOperationTestContext.ParsePath(root.CreateDirectory("second"));
        FileObjectIdentity existing = Identity(root.WriteFile(@"second\item.txt", "existing"));
        using ManualResetEvent resume = new(false);
        Receipt receipt = new(resume, timing);
        OwnedFileDropOffer cut = new() { ItemPath = path, Receive = receipt.Receive };
        int baseline = TestClipboardSource.ReferenceCount(cut);
        IsolatedPasteSource source = new(cut);
        await using WindowsFileClipboardPort first = new(source);
        await using WindowsFileClipboardPort second = new(source);
        await using IFilePasteOffer winner = await first.AcquireAsync(firstTarget, CancellationToken.None);
        await using IFilePasteOffer competitor = await second.AcquireAsync(secondTarget, CancellationToken.None);
        using FileOperationGateway gateway = Gateway();
        FileOperationOutcome paused = await ExecuteAsync(gateway, competitor);
        Assert.IsEmpty(paused.Effects);
        TransferContinuation pending = Assert.IsInstanceOfType<TransferContinuation>(paused.Continuation);
        await MoveOriginalAsync(winner, root, original);
        source.Inner.Data = new OwnedFileDropOffer { ItemPath = root.WriteFile("new.txt", "sentinel"), Effect = 1 };
        FileObjectIdentity replacement = await RecreateAndResumeAsync(root, winner, receipt, () => ResumeAsync(gateway, pending));
        await competitor.DisposeAsync();
        await winner.DisposeAsync();
        await first.DisposeAsync();
        VerifyOriginalLease(source, cut, baseline);
        await VerifyNewOfferAsync(second, secondTarget, source.Inner.Data);
        VerifyFile(path, replacement, "replaced");
        Assert.AreNotEqual(original, replacement);
        VerifyFile(root.Resolve(@"first\item.txt"), original, "original");
        VerifyFile(root.Resolve(@"second\item.txt"), existing, "existing");
        Assert.HasCount(1, Directory.GetFileSystemEntries(secondTarget.CanonicalText));
    }

    private static void VerifyOriginalLease(IsolatedPasteSource source, OwnedFileDropOffer cut, int baseline)
    {
        Assert.AreEqual(baseline, TestClipboardSource.ReferenceCount(cut));
        Assert.AreEqual(2, cut.FileReads);
        Assert.AreEqual(2, cut.PreferenceReads);
        Assert.AreEqual(2, source.Inner.Calls);
    }

    private static async Task MoveOriginalAsync(IFilePasteOffer winner, TestOwnedTemporaryRoot root, FileObjectIdentity original)
    {
        using FileOperationGateway gateway = Gateway();
        FileOperationOutcome result = await ExecuteAsync(gateway, winner);
        Assert.AreSame(FileOperationCompletionKind.Succeeded, result.Completion);
        Assert.IsEmpty(result.NotTransferred);
        Assert.HasCount(1, result.Effects);
        Assert.AreSame(FileOperationEffectKind.AtomicallyMoved, result.Effects[0].Kind);
        Assert.IsFalse(File.Exists(root.Resolve("item.txt")));
        VerifyFile(root.Resolve(@"first\item.txt"), original, "original");
    }

    private static async Task<FileObjectIdentity> RecreateAndResumeAsync(
        TestOwnedTemporaryRoot root, IFilePasteOffer winner, Receipt receipt,
        Func<Task<FileOperationOutcome>> resumeConflict)
    {
        if (receipt.Timing == "Before")
        {
            _ = root.WriteFile("item.txt", "replaced");
        }
        Task<PasteNotification> notification = winner.NotifyAsync(CancellationToken.None);
        FileObjectIdentity replacement;
        try
        {
            await receipt.Entered.Task.WaitAsync(TimeSpan.FromSeconds(15));
            if (receipt.Timing == "During")
            {
                _ = root.WriteFile("item.txt", "replaced");
            }
            replacement = Identity(root.Resolve("item.txt"));
            FileOperationOutcome stale = await resumeConflict();
            Assert.AreSame(FileOperationFailureKind.IdentityChanged, stale.Failure);
            Assert.IsNull(stale.Continuation);
            Assert.IsEmpty(stale.Effects);
            Assert.IsEmpty(stale.ProviderSteps);
            Assert.IsFalse(notification.IsCompleted);
            Assert.AreEqual(1, receipt.Count);
        }
        finally
        {
            _ = receipt.Resume.Set();
        }
        Assert.AreSame(PasteNotification.Delivered, await notification);
        Assert.AreEqual(2, receipt.Count);
        return replacement;
    }

    private static async Task VerifyNewOfferAsync(WindowsFileClipboardPort port, FileSystemPath target, OwnedFileDropOffer sentinel)
    {
        Assert.AreEqual(0, sentinel.FileReads);
        await using IFilePasteOffer newer = await port.AcquireAsync(target, CancellationToken.None);
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(newer.Creation);
        CopyRequest copy = Assert.IsInstanceOfType<CopyRequest>(accepted.Request);
        Assert.HasCount(1, copy.Sources);
        Assert.AreEqual(sentinel.ItemPath, copy.Sources[0].CanonicalText);
        Assert.AreEqual("sentinel", File.ReadAllText(sentinel.ItemPath));
    }

    private static void VerifyFile(string path, FileObjectIdentity expected, string contents)
    {
        Assert.AreEqual(expected, Identity(path));
        Assert.AreEqual(contents, File.ReadAllText(path));
    }

    private static FileObjectIdentity Identity(string path)
    {
        WindowsLocalPath local = Assert.IsInstanceOfType<WindowsLocalPath>(WindowsLocalOperationTestContext.ParsePath(path));
        return WindowsLocalEntryIdentity.Capture(local, new FileInfo(path)).ObjectIdentity;
    }

    private static FileOperationGateway Gateway()
    {
        WindowsRecycleBin recycle = new(new ScriptedWindowsRecycleShell { BinQueryResult = -1 });
        return new FileOperationGateway(new WindowsLocalFileOperationAdapter(new(), recycle, new DeterministicIdentifierSource()));
    }

    private static Task<FileOperationOutcome> ExecuteAsync(FileOperationGateway gateway, IFilePasteOffer held)
    {
        FileOperationRequestAccepted accepted = Assert.IsInstanceOfType<FileOperationRequestAccepted>(held.Creation);
        MoveRequest request = Assert.IsInstanceOfType<MoveRequest>(accepted.Request);
        return gateway.ExecuteAsync(request, IgnoredFileOperationProgress.Create(), CancellationToken.None);
    }

    private static Task<FileOperationOutcome> ResumeAsync(FileOperationGateway gateway, TransferContinuation pending)
    {
        return gateway.ResumeAsync(pending, TransferConflictResponse.Create(TransferConflictDecision.KeepBoth, TransferConflictScope.Current),
            IgnoredFileOperationProgress.Create(), CancellationToken.None);
    }

    private sealed class Receipt
    {
        internal Receipt(ManualResetEvent resume, string timing)
        {
            Resume = resume;
            Timing = timing;
        }

        internal string Timing { get; }
        internal ManualResetEvent Resume { get; }
        internal TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal int Count { get; private set; }

        internal int Receive(IntPtr descriptor, IntPtr medium, int release)
        {
            ushort format = unchecked((ushort)Marshal.ReadInt16(descriptor));
            Count++;
            Assert.AreEqual(0, release);
            Assert.AreEqual(Count == 1 ? IsolatedPasteSource.Performed : IsolatedPasteSource.Succeeded, format);
            WindowsFileDropMedium reader = new();
            Assert.IsNull(reader.CopyBytes(medium, format, out ReadOnlyMemory<byte> bytes));
            Assert.AreEqual(Count == 1 ? 0 : 2, BitConverter.ToInt32(bytes.Span));
            if (Count == 1)
            {
                Entered.SetResult();
                Assert.IsTrue(Resume.WaitOne(TimeSpan.FromSeconds(15)));
            }
            return 0;
        }
    }
}
