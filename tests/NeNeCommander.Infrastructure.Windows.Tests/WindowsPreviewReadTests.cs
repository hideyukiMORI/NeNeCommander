using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Preview;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;

namespace NeNeCommander.Infrastructure.Windows.Tests;
/// <summary>Proves migrated capped reads, target classification and original callback-fault boundaries.</summary>
[TestClass]
public sealed class WindowsPreviewReadTests
{
    /// <summary>Length hints never replace EOF and the extra cap byte is observed but not interpreted.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    [DataRow(0, 0, 4)]
    [DataRow(2, 8, 4)]
    [DataRow(8, 0, 8)]
    [DataRow(4, 4, 4)]
    [DataRow(5, 4, 4)]
    [DataRow(8193, 1, 8192)]
    public async Task ReadAsyncUsesActualByteCounts(int length, int hint, int cap)
    {
        byte[] source = [.. Enumerable.Range(0, length).Select(i => (byte)i)];
        WindowsPreviewReadIo io = new((_, buffer, offset, _) =>
        {
            int count = Math.Min(buffer.Length, source.Length - (int)offset);
            source.AsMemory((int)offset, count).CopyTo(buffer);
            return ValueTask.FromResult(PreviewIoOutcome<int>.Succeeded(count));
        });
        using SafeFileHandle handle = new(IntPtr.Zero, false);
        PreviewInputBytes observed = Assert.IsInstanceOfType<PreviewIoSucceeded<PreviewInputBytes>>(await new WindowsPreviewByteReader(io).ReadAsync(handle, hint, cap, CancellationToken.None).ConfigureAwait(false)).Value;
        CollectionAssert.AreEqual(source[..Math.Min(length, cap)], observed.Payload.ToArray());
        Assert.AreEqual(Math.Min(length, cap + 1), observed.ObservedBytes);
        Assert.AreEqual(length > cap ? ContentPreviewReadEnd.ByteCap : ContentPreviewReadEnd.Eof, observed.End);
    }

    /// <summary>Provider roots are syntax-only; remote nonroots refuse before any payload read.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    [DataRow("C:\\", typeof(ContentPreviewReadNotApplicable))]
    [DataRow("\\\\server\\share\\", typeof(ContentPreviewReadNotApplicable))]
    [DataRow("\\\\server\\share\\file", typeof(ContentPreviewReadFailed))]
    [DataRow("\\\\wsl.localhost\\Ubuntu\\home", typeof(ContentPreviewReadFailed))]
    public async Task ReadAsyncClassifiesProviderBeforePayload(string text, Type expected)
    {
        WindowsPreviewReadIo io = new((_, _, _, _) => throw new InvalidOperationException("Payload read is forbidden."));
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(), new WindowsLocalIoExecutionBoundary(), io, WindowsPreviewNativeApi.Native);
        ContentPreviewReadOutcome outcome = await port.ReadAsync(PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(text)).Path), CancellationToken.None).ConfigureAwait(false);
        Assert.IsInstanceOfType(outcome, expected);
        if (outcome is ContentPreviewReadFailed failed)
        {
            Assert.AreEqual(FileOperationFailureKind.ProviderUnavailable, failed.Failure);
        }
    }

    /// <summary>A live directory and link use the canonical held-path admission and never read payload.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public async Task ReadAsyncClassifiesDirectoryAndExcludedPath()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string directory = root.CreateDirectory("directory");
        string link = root.CreateJunction("link", "directory");
        WindowsPreviewReadIo io = new((_, _, _, _) => throw new InvalidOperationException("Payload read is forbidden."));
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(), new WindowsLocalIoExecutionBoundary(), io, WindowsPreviewNativeApi.Native);
        ContentPreviewReadNotApplicable folder = Assert.IsInstanceOfType<ContentPreviewReadNotApplicable>(await port.ReadAsync(PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(directory)).Path), CancellationToken.None).ConfigureAwait(false));
        ContentPreviewReadNotApplicable excluded = Assert.IsInstanceOfType<ContentPreviewReadNotApplicable>(await port.ReadAsync(PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(link)).Path), CancellationToken.None).ConfigureAwait(false));
        Assert.AreEqual(ContentPreviewTargetReason.Directory, folder.Reason);
        Assert.AreEqual(ContentPreviewTargetReason.ExcludedPath, excluded.Reason);
    }

    /// <summary>Unexpected read callback failures stay original and the actual held file closes.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public async Task ReadAsyncRetainsOriginalCallbackFailureAndClosesHandle()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.WriteFile("text", "contents");
        IOException original = new("callback");
        SafeFileHandle? held = null;
        WindowsPreviewReadIo io = new((handle, _, _, _) =>
        {
            held = handle;
            throw original;
        });
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(), new WindowsLocalIoExecutionBoundary(), io, WindowsPreviewNativeApi.Native);
        IOException observed = await Assert.ThrowsExactlyAsync<IOException>(() => port.ReadAsync(PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path), CancellationToken.None)).ConfigureAwait(false);
        Assert.AreSame(original, observed);
        Assert.IsNotNull(held);
        Assert.IsTrue(held.IsClosed);
    }
}
