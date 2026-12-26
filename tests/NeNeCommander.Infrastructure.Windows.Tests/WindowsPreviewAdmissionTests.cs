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

/// <summary>Proves preview consumers retain the canonical local drive admission before and after reading.</summary>
[TestClass]
public sealed class WindowsPreviewAdmissionTests
{
    /// <summary>A drive letter never permits preview payload access without a known local drive fact.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    [DataRow(DriveType.Network)]
    [DataRow(DriveType.Unknown)]
    [DataRow(DriveType.NoRootDirectory)]
    [DataRow((DriveType)1234)]
    public async Task ReadAsyncWhenDriveIsNotKnownLocalRefusesBeforePayloadAsync(DriveType observed)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.WriteFile("text.txt", "kept");
        WindowsPreviewReadIo io = new((_, _, _, _) => throw new InvalidOperationException("Payload read is forbidden."));
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(_ => observed), new WindowsLocalIoExecutionBoundary(), io, WindowsPreviewNativeApi.Native);
        ContentPreviewReadRequest request = PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path);

        ContentPreviewReadFailed refused = Assert.IsInstanceOfType<ContentPreviewReadFailed>(await port.ReadAsync(request, CancellationToken.None).ConfigureAwait(false));

        Assert.AreSame(FileOperationFailureKind.ProviderUnavailable, refused.Failure);
        Assert.AreEqual("kept", File.ReadAllText(path));
    }

    /// <summary>A remap observed after payload access rejects publication and still closes its held handle.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public async Task ReadAsyncWhenDriveRemapsDuringReadRefusesContentAndClosesHandleAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.WriteFile("text.txt", "kept");
        DriveType observed = DriveType.Fixed;
        SafeFileHandle? held = null;
        WindowsPreviewReadIo io = new(async (handle, buffer, offset, token) =>
        {
            held = handle;
            PreviewIoOutcome<int> read = await WindowsPreviewReadIo.Native.ReadAsync(handle, buffer, offset, token).ConfigureAwait(false);
            observed = DriveType.Network;
            return read;
        });
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(_ => observed), new WindowsLocalIoExecutionBoundary(), io, WindowsPreviewNativeApi.Native);
        ContentPreviewReadRequest request = PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path);

        ContentPreviewReadFailed refused = Assert.IsInstanceOfType<ContentPreviewReadFailed>(await port.ReadAsync(request, CancellationToken.None).ConfigureAwait(false));

        Assert.AreSame(FileOperationFailureKind.ProviderUnavailable, refused.Failure);
        Assert.IsNotNull(held);
        Assert.IsTrue(held.IsClosed);
        Assert.AreEqual("kept", File.ReadAllText(path));
    }
}
