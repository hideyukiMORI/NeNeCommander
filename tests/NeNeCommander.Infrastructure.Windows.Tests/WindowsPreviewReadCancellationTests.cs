using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Preview;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves cancellation and typed read refusals terminate the held preview without decoding or retaining a handle.</summary>
[TestClass]
public sealed class WindowsPreviewReadCancellationTests
{
    /// <summary>An already cancelled request never acquires a payload or native decoder.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public async Task ReadAsyncWhenAlreadyCancelledDoesNotReadAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.WriteFile("text.txt", "kept");
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        WindowsPreviewReadIo io = new((_, _, _, _) => throw new InvalidOperationException("Payload read is forbidden."));
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(), new WindowsLocalIoExecutionBoundary(), io, ForbiddenNative());
        ContentPreviewReadRequest request = PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path);

        _ = Assert.IsInstanceOfType<ContentPreviewReadCancelled>(await port.ReadAsync(request, cancellation.Token).ConfigureAwait(false));
        Assert.AreEqual("kept", File.ReadAllText(path));
    }

    /// <summary>The actual native adapter translates its own cancellation to the typed refusal.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public async Task NativeReadAsyncWhenCancelledReturnsOwnedCancellationAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.WriteFile("text.txt", "kept");
        using SafeFileHandle handle = File.OpenHandle(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();

        PreviewIoRefused<int> refused = Assert.IsInstanceOfType<PreviewIoRefused<int>>(await WindowsPreviewReadIo.Native.ReadAsync(handle, new byte[4], 0, cancellation.Token).ConfigureAwait(false));

        _ = Assert.IsInstanceOfType<ContentPreviewReadCancelled>(refused.Outcome);
        Assert.IsFalse(handle.IsClosed);
        Assert.AreEqual("kept", File.ReadAllText(path));
    }

    /// <summary>A read cancellation remains the exact refusal while the port retires its held handle.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public async Task ReadAsyncWhenIoRefusesCancellationPreservesOutcomeAsync()
    {
        await AssertReadRefusalAsync(ContentPreviewReadOutcome.Cancelled()).ConfigureAwait(false);
    }

    /// <summary>An access refusal cannot be converted into empty successful content or a decoder result.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public async Task ReadAsyncWhenIoRefusesAccessPreservesOutcomeAsync()
    {
        await AssertReadRefusalAsync(ContentPreviewReadOutcome.Failed(FileOperationFailureKind.AccessDenied)).ConfigureAwait(false);
    }

    /// <summary>Cancellation after the EOF observation still prevents decoding and publication.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public async Task ReadAsyncWhenEofCallbackCancelsDoesNotPublishAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.WriteFile("text.txt", "kept");
        using CancellationTokenSource cancellation = new();
        SafeFileHandle? held = null;
        int calls = 0;
        WindowsPreviewReadIo io = new(async (handle, buffer, offset, token) =>
        {
            held = handle;
            calls++;
            Assert.AreEqual(cancellation.Token, token);
            PreviewIoOutcome<int> read = await WindowsPreviewReadIo.Native.ReadAsync(handle, buffer, offset, token).ConfigureAwait(false);
            if (Assert.IsInstanceOfType<PreviewIoSucceeded<int>>(read).Value == 0)
            {
                cancellation.Cancel();
            }
            return read;
        });
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(), new WindowsLocalIoExecutionBoundary(), io, ForbiddenNative());
        ContentPreviewReadRequest request = PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path);

        _ = Assert.IsInstanceOfType<ContentPreviewReadCancelled>(await port.ReadAsync(request, cancellation.Token).ConfigureAwait(false));

        Assert.AreEqual(2, calls);
        Assert.IsNotNull(held);
        Assert.IsTrue(held.IsClosed);
        Assert.AreEqual("kept", File.ReadAllText(path));
    }

    private static async Task AssertReadRefusalAsync(ContentPreviewReadOutcome expected)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.WriteFile("text.txt", "kept");
        SafeFileHandle? held = null;
        int calls = 0;
        WindowsPreviewReadIo io = new((handle, _, _, _) =>
        {
            held = handle;
            calls++;
            return ValueTask.FromResult(PreviewIoOutcome<int>.Refused(expected));
        });
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(), new WindowsLocalIoExecutionBoundary(), io, ForbiddenNative());
        ContentPreviewReadRequest request = PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path);

        ContentPreviewReadOutcome outcome = await port.ReadAsync(request, CancellationToken.None).ConfigureAwait(false);

        Assert.AreSame(expected, outcome);
        Assert.AreEqual(1, calls);
        Assert.IsNotNull(held);
        Assert.IsTrue(held.IsClosed);
        Assert.AreEqual("kept", File.ReadAllText(path));
    }

    private static WindowsPreviewNativeApi ForbiddenNative()
    {
        return new WindowsPreviewNativeApi(
            _ => throw new InvalidOperationException("Native stream acquisition is forbidden."),
            () => throw new InvalidOperationException("Native decoder acquisition is forbidden."),
            _ => throw new InvalidOperationException("No native resource may require retirement."), WindowsPreviewNativeResult.Observe);
    }
}
