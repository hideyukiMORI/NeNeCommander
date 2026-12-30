using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Application.Preview;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Preview;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;

namespace NeNeCommander.Infrastructure.Windows.Tests;
/// <summary>Runs the existing RGB/RGBA independent pixel oracle against the real product port.</summary>
[TestClass]
public sealed class WindowsContentPreviewImageTests
{
    /// <summary>Preserves all five filters, packed RGB expansion and actual native retirement.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(1, 0, 3)]
    [DataRow(2, 0, 3)]
    [DataRow(3, 0, 3)]
    [DataRow(3, 1, 3)]
    [DataRow(3, 2, 3)]
    [DataRow(3, 3, 3)]
    [DataRow(3, 4, 3)]
    [DataRow(1367, 0, 3)]
    [DataRow(1367, 1, 3)]
    [DataRow(1367, 2, 3)]
    [DataRow(1367, 3, 3)]
    [DataRow(1367, 4, 3)]
    [DataRow(3, 0, 4)]
    [DataRow(3, 1, 4)]
    [DataRow(3, 2, 4)]
    [DataRow(3, 3, 4)]
    [DataRow(3, 4, 4)]
    public async Task ReadAsyncReturnsExactPixelsAndRetiresEveryNativeWrapper(int width, int filter, int channels)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        PreviewPngFixture fixture = PreviewPngSamples.Create(width, width < 3 ? 1 : 2, filter, channels);
        string path = root.Resolve("image.png");
        File.WriteAllBytes(path, fixture.Encoded);
        WindowsPreviewNativeProbe native = new();
        List<SafeFileHandle> handles = [];
        WindowsPreviewReadIo io = new(async (handle, buffer, offset, token) =>
        {
            handles.Add(handle);
            return await WindowsPreviewReadIo.Native.ReadAsync(handle, buffer, offset, token).ConfigureAwait(false);
        });
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(), new WindowsLocalIoExecutionBoundary(), io, native.Api);
        ContentPreviewReadRequest request = PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path);
        ContentPreviewReadObserved observed = Assert.IsInstanceOfType<ContentPreviewReadObserved>(await port.ReadAsync(request, CancellationToken.None).ConfigureAwait(false));
        using PreviewImageLease lease = Assert.IsInstanceOfType<ContentPreviewImage>(observed.Content).Lease;
        byte[] pixels = new byte[lease.ByteLength];
        lease.CopyTo(pixels);
        CollectionAssert.AreEqual(fixture.Pixels, pixels);
        Assert.AreSame(request.Policy, observed.Observation.Policy);
        AssertRetired(handles, native);
    }

    private static void AssertRetired(List<SafeFileHandle> handles, WindowsPreviewNativeProbe native)
    {
        Assert.IsNotEmpty(handles);
        Assert.IsTrue(handles.All(handle => handle.IsClosed));
        Assert.HasCount(3, native.Released);
        Assert.AreSame(native.Decoder, native.Released[1]);
        Assert.AreSame(native.Stream, native.Released[2]);
        Assert.IsNotNull(native.Frame);
        Assert.AreSame(native.Frame, native.Released[0]);
    }

    /// <summary>Preserves provisional resource cleanup when the native acquisition phase is cancelled.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(1)]
    [DataRow(2)]
    public async Task DecodeAsyncRetiresAcquisitionsBeforeReturningCancellation(int stage)
    {
        using CancellationTokenSource cancellation = new();
        WindowsPreviewNativeProbe native = new()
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
            }
        };
        PreviewDecodeOutcome outcome = await new WindowsPreviewImageDecoder(native.Api).DecodeAsync(PreviewPngSamples.Create(3, 2, 4, 3).Encoded, PreviewTestPolicy.Create(), cancellation.Token).ConfigureAwait(false);
        _ = Assert.IsInstanceOfType<PreviewDecodeCancelled>(outcome);
        Assert.HasCount(stage, native.Released);
        Assert.AreSame(native.Stream, native.Released[^1]);
    }

    /// <summary>Retains every exact retirement fault and still releases subsequent native wrappers.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncPreservesAllRetirementFailures()
    {
        InvalidOperationException frame = new("frame");
        OperationCanceledException decoder = new("decoder");
        IOException stream = new("stream");
        Queue<Exception> failures = new([frame, decoder, stream]);
        WindowsPreviewNativeProbe native = new()
        {
            AfterRelease = _ => throw failures.Dequeue()
        };
        AggregateException observed = await Assert.ThrowsExactlyAsync<AggregateException>(() => new WindowsPreviewImageDecoder(native.Api).DecodeAsync(PreviewPngSamples.Create(3, 2).Encoded, PreviewTestPolicy.Create(), CancellationToken.None)).ConfigureAwait(false);
        CollectionAssert.AreEqual(new Exception[] { frame, decoder, stream }, observed.InnerExceptions.ToArray());
        Assert.HasCount(3, native.Released);
        Assert.IsEmpty(failures);
    }
}
