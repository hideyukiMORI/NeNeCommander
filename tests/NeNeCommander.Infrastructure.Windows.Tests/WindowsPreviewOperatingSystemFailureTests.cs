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

/// <summary>Proves actual operating-system read and open refusals remain typed, read-only outcomes.</summary>
[TestClass]
public sealed class WindowsPreviewOperatingSystemFailureTests
{
    /// <summary>A write-only native handle cannot produce preview bytes or be closed by the read adapter.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public async Task NativeReadAsyncWhenHandleDeniesReadReturnsAccessDeniedAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.WriteFile("text.txt", "kept");
        using SafeFileHandle handle = File.OpenHandle(path, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
        byte[] buffer = "hold"u8.ToArray();

        PreviewIoRefused<int> refused = Assert.IsInstanceOfType<PreviewIoRefused<int>>(await WindowsPreviewReadIo.Native.ReadAsync(handle, buffer, 0, CancellationToken.None).ConfigureAwait(false));

        Assert.AreSame(FileOperationFailureKind.AccessDenied, Assert.IsInstanceOfType<ContentPreviewReadFailed>(refused.Outcome).Failure);
        Assert.IsFalse(handle.IsClosed);
        CollectionAssert.AreEqual("hold"u8.ToArray(), buffer);
        handle.Dispose();
        Assert.AreEqual("kept", File.ReadAllText(path));
    }

    /// <summary>A missing leaf is refused before payload reads or native image acquisition and is never created.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public async Task ReadAsyncWhenLeafIsMissingReturnsNotFoundWithoutCreatingItAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.Resolve("missing.txt");
        WindowsPreviewReadIo io = new((_, _, _, _) => throw new InvalidOperationException("No payload read is permitted."));
        WindowsPreviewNativeApi native = new(
            _ => throw new InvalidOperationException("No stream acquisition is permitted."),
            () => throw new InvalidOperationException("No decoder acquisition is permitted."),
            _ => throw new InvalidOperationException("No resource may require retirement."), WindowsPreviewNativeResult.Observe);
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(), new WindowsLocalIoExecutionBoundary(), io, native);
        ContentPreviewReadRequest request = PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path);

        ContentPreviewReadFailed failed = Assert.IsInstanceOfType<ContentPreviewReadFailed>(await port.ReadAsync(request, CancellationToken.None).ConfigureAwait(false));

        Assert.AreSame(FileOperationFailureKind.NotFound, failed.Failure);
        Assert.IsFalse(File.Exists(path));
    }
}
