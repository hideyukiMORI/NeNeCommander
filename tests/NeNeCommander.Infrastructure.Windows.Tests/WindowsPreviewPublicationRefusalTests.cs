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

/// <summary>Proves the real held port refuses publication when native acquisition or retirement invalidates the request.</summary>
[TestClass]
public sealed class WindowsPreviewPublicationRefusalTests
{
    /// <summary>Cancellation at acquisition or after decoding, and a late drive remap, cannot expose the provisional image.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    public async Task ReadAsyncWhenNativeBoundaryInvalidatesRequestRetiresResourcesAsync(int stage)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2);
        string path = root.Resolve("image.png");
        File.WriteAllBytes(path, fixture.Encoded);
        using CancellationTokenSource cancellation = new();
        DriveType drive = DriveType.Fixed;
        WindowsPreviewNativeProbe native = CreateProbe(stage, cancellation, () => drive = DriveType.Network);
        SafeFileHandle? held = null;
        WindowsPreviewReadIo io = new(async (handle, buffer, offset, token) =>
        {
            held = handle;
            return await WindowsPreviewReadIo.Native.ReadAsync(handle, buffer, offset, token).ConfigureAwait(false);
        });
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(_ => drive), new WindowsLocalIoExecutionBoundary(), io, native.Api);
        ContentPreviewReadRequest request = PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path);

        ContentPreviewReadOutcome outcome = await port.ReadAsync(request, cancellation.Token).ConfigureAwait(false);

        if (stage == 4)
        {
            Assert.AreSame(FileOperationFailureKind.ProviderUnavailable, Assert.IsInstanceOfType<ContentPreviewReadFailed>(outcome).Failure);
        }
        else
        {
            _ = Assert.IsInstanceOfType<ContentPreviewReadCancelled>(outcome);
        }
        Assert.HasCount(stage < 3 ? stage : 3, native.Released);
        Assert.AreSame(native.Stream, native.Released[^1]);
        Assert.IsNotNull(held);
        Assert.IsTrue(held.IsClosed);
        CollectionAssert.AreEqual(fixture.Encoded, File.ReadAllBytes(path));
    }

    private static WindowsPreviewNativeProbe CreateProbe(int stage, CancellationTokenSource cancellation, System.Action remap)
    {
        int retired = 0;
        return new WindowsPreviewNativeProbe
        {
            AfterStream = () =>
            {
                if (stage == 1)
                {
                    cancellation.Cancel();
                }
            },
            AfterDecoder = () =>
            {
                if (stage == 2)
                {
                    cancellation.Cancel();
                }
            },
            AfterRelease = _ =>
            {
                retired++;
                if (retired == 3)
                {
                    if (stage == 3)
                    {
                        cancellation.Cancel();
                    }
                    else if (stage == 4)
                    {
                        remap();
                    }
                }
            }
        };
    }
}
