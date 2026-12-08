using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves cancellation admission and final byte evidence through the borrowed-handle content boundary.</summary>
[TestClass]
public sealed class VerifiedHeldContentAdmissionTests
{
    /// <summary>Already cancelled verification must refuse before allocating a content buffer, as well as before native I/O.</summary>
    [TestMethod]
    [DataRow("read")]
    [DataRow("compare")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-011")]
    public async Task VerifyHeldAsyncWhenAlreadyCancelledRefusesBeforeBufferAllocation(string operation)
    {
        using WindowsTransferContentFixture fixture = WindowsTransferContentFixture.Create("same", "same", 4);
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        WindowsTransferContentIo io = new((_, _, _, _) => throw new AssertFailedException("Cancelled verification must not read."),
            (_, _, _, _) => throw new AssertFailedException("Verification must not write."),
            (_, _) => throw new AssertFailedException("Verification must not truncate."),
            _ => throw new AssertFailedException("Verification must not flush."));
        Func<Task<FileContentEvidence>> verify = operation == "read"
            ? () => VerifiedFileContent.ReadHeldAsync(fixture.Pair.Source, fixture.Pair.Size, io, cancellation.Token)
            : () => VerifiedFileContent.CompareHeldAsync(fixture.Pair, io, cancellation.Token);
        _ = await Assert.ThrowsAsync<OperationCanceledException>(verify);

        long before = GC.GetAllocatedBytesForCurrentThread();
        Task<FileContentEvidence> pending = verify();
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
        OperationCanceledException failure = await Assert.ThrowsAsync<OperationCanceledException>(() => pending);

        Assert.AreEqual(cancellation.Token, failure.CancellationToken);
        Assert.IsLessThan(WindowsTransferContentIo.BufferSize, allocated);
        Assert.AreEqual("same", fixture.Read("source"));
        Assert.AreEqual("same", fixture.Read("target"));
    }

    /// <summary>The held comparison must reject differing bytes independently of the exact-length checks.</summary>
    [TestMethod]
    public async Task CompareHeldAsyncWhenEqualLengthsHaveDifferentBytesReportsContentMismatch()
    {
        using WindowsTransferContentFixture fixture = WindowsTransferContentFixture.Create("abc", "abX", 3);

        IOException failure = await Assert.ThrowsExactlyAsync<IOException>(() =>
            VerifiedFileContent.CompareHeldAsync(fixture.Pair, WindowsTransferContentIo.Native, CancellationToken.None));

        Assert.AreEqual("The copied file bytes differ.", failure.Message);
        Assert.AreEqual("abc", fixture.Read("source"));
        Assert.AreEqual("abX", fixture.Read("target"));
    }

    /// <summary>Cancellation observed at the held stream EOF must prevent a successful read result.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-011")]
    public async Task ReadHeldAsyncWhenCancelledAtFinalEofReturnsNoEvidence()
    {
        using WindowsTransferContentFixture fixture = WindowsTransferContentFixture.Create("abc", "untouched", 3);
        using CancellationTokenSource cancellation = new();
        bool eofObserved = false;
        WindowsTransferContentIo io = new(async (handle, buffer, offset, token) =>
        {
            int count = await RandomAccess.ReadAsync(handle, buffer, offset, token);
            if (offset == 3 && count == 0)
            {
                eofObserved = true;
                cancellation.Cancel();
            }
            return count;
        }, RandomAccess.WriteAsync, RandomAccess.SetLength, RandomAccess.FlushToDisk);

        OperationCanceledException failure = await Assert.ThrowsAsync<OperationCanceledException>(() =>
            VerifiedFileContent.ReadHeldAsync(fixture.Pair.Source, fixture.Pair.Size, io, cancellation.Token));

        Assert.IsTrue(eofObserved);
        Assert.AreEqual(cancellation.Token, failure.CancellationToken);
        Assert.AreEqual("abc", fixture.Read("source"));
        Assert.AreEqual("untouched", fixture.Read("target"));
    }
}
