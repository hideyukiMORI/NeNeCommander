using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves actual native calls stop at qualified refusal/cancellation and retire every acquired wrapper.</summary>
[TestClass]
public sealed class WindowsPreviewNativeCallBoundaryTests
{
    /// <summary>The observing adapter preserves the real decoder's exact pixels and seven-call protocol.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncWhenWitnessDoesNotAlterCallsRetainsExactPixelsAsync()
    {
        PreviewPngFixture fixture = PreviewPngSamples.Create(3, 2);
        PreviewNativeCallProbe probe = new(WindowsPreviewNativeResult.Observe);

        PreviewDecodeCompleted result = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new WindowsPreviewImageDecoder(probe.Api).DecodeAsync(fixture.Encoded, PreviewTestPolicy.Create(), CancellationToken.None).ConfigureAwait(false));
        using PreviewImageLease lease = Assert.IsInstanceOfType<ContentPreviewImage>(result.Content).Lease;
        byte[] pixels = new byte[lease.ByteLength];
        lease.CopyTo(pixels);

        CollectionAssert.AreEqual(fixture.Pixels, pixels);
        CollectionAssert.AreEqual(new WindowsPreviewNativeCall[] { WindowsPreviewNativeCall.CreateDecoder, WindowsPreviewNativeCall.Initialize, WindowsPreviewNativeCall.FrameCount, WindowsPreviewNativeCall.Frame, WindowsPreviewNativeCall.Size, WindowsPreviewNativeCall.PixelFormat, WindowsPreviewNativeCall.CopyPixels }, probe.Calls.ToArray());
        AssertReleased(probe, 3);
    }

    /// <summary>Every qualified payload refusal stops before later calls, including an acquired but refused frame.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("Initialize", 2, 2)]
    [DataRow("FrameCount", 3, 2)]
    [DataRow("Frame", 4, 3)]
    [DataRow("Size", 5, 3)]
    [DataRow("PixelFormat", 6, 3)]
    [DataRow("CopyPixels", 7, 3)]
    public async Task DecodeAsyncWhenNativePayloadCallRefusesStopsAndRetiresAsync(string stage, int calls, int resources)
    {
        WindowsPreviewNativeCall target = Call(stage);
        PreviewNativeCallProbe probe = new((call, result) => WindowsPreviewNativeResult.Observe(call, call == target ? unchecked((int)0x88982f07) : result));

        PreviewDecodeCompleted result = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new WindowsPreviewImageDecoder(probe.Api).DecodeAsync(PreviewPngSamples.Create(3, 2).Encoded, PreviewTestPolicy.Create(), CancellationToken.None).ConfigureAwait(false));
        try
        {
            Assert.AreSame(ContentPreviewContent.ImageDecoderRefused, result.Content);
            Assert.HasCount(calls, probe.Calls);
            Assert.AreSame(target, probe.Calls[^1]);
            AssertReleased(probe, resources);
        }
        finally
        {
            if (result.Content is ContentPreviewImage image)
            {
                image.Lease.Dispose();
            }
        }
    }

    /// <summary>Cancellation at established native checkpoints cannot publish pixels or continue into the next call.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("CreateDecoder", 1, 2)]
    [DataRow("Initialize", 2, 2)]
    [DataRow("Frame", 4, 3)]
    [DataRow("PixelFormat", 6, 3)]
    [DataRow("CopyPixels", 7, 3)]
    public async Task DecodeAsyncWhenNativeCheckpointCancelsStopsAndRetiresAsync(string stage, int calls, int resources)
    {
        using CancellationTokenSource cancellation = new();
        WindowsPreviewNativeCall target = Call(stage);
        PreviewNativeCallProbe probe = new((call, result) =>
        {
            if (call == target)
            {
                cancellation.Cancel();
            }
            return WindowsPreviewNativeResult.Observe(call, result);
        });

        PreviewDecodeOutcome result = await new WindowsPreviewImageDecoder(probe.Api).DecodeAsync(PreviewPngSamples.Create(3, 2).Encoded, PreviewTestPolicy.Create(), cancellation.Token).ConfigureAwait(false);

        _ = Assert.IsInstanceOfType<PreviewDecodeCancelled>(result);
        Assert.HasCount(calls, probe.Calls);
        Assert.AreSame(target, probe.Calls[^1]);
        AssertReleased(probe, resources);
    }

    /// <summary>An unexpected callback cancellation remains the exact defect after all native wrappers retire.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("Frame", 4)]
    [DataRow("CopyPixels", 7)]
    public async Task DecodeAsyncWhenResultCallbackThrowsPreservesOriginalAndRetiresAsync(string stage, int calls)
    {
        OperationCanceledException original = new("Unexpected result callback cancellation.");
        WindowsPreviewNativeCall target = Call(stage);
        PreviewNativeCallProbe probe = new((call, result) => call == target ? throw original : WindowsPreviewNativeResult.Observe(call, result));

        OperationCanceledException observed = await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => new WindowsPreviewImageDecoder(probe.Api).DecodeAsync(PreviewPngSamples.Create(3, 2).Encoded, PreviewTestPolicy.Create(), CancellationToken.None)).ConfigureAwait(false);

        Assert.AreSame(original, observed);
        Assert.HasCount(calls, probe.Calls);
        Assert.AreSame(target, probe.Calls[^1]);
        AssertReleased(probe, 3);
    }

    private static void AssertReleased(PreviewNativeCallProbe probe, int resources)
    {
        Assert.HasCount(resources, probe.Released);
        Assert.HasCount(resources, probe.Released.Distinct().ToArray());
        Assert.IsNotNull(probe.Decoder);
        Assert.AreSame(probe.Decoder, probe.Released[^2]);
        Assert.IsNotNull(probe.Stream);
        Assert.AreSame(probe.Stream, probe.Released[^1]);
        if (resources == 3)
        {
            Assert.IsNotNull(probe.Frame);
            Assert.AreSame(probe.Frame, probe.Released[0]);
        }
    }

    private static WindowsPreviewNativeCall Call(string stage)
    {
        return stage switch
        {
            "CreateDecoder" => WindowsPreviewNativeCall.CreateDecoder,
            "Initialize" => WindowsPreviewNativeCall.Initialize,
            "FrameCount" => WindowsPreviewNativeCall.FrameCount,
            "Frame" => WindowsPreviewNativeCall.Frame,
            "Size" => WindowsPreviewNativeCall.Size,
            "PixelFormat" => WindowsPreviewNativeCall.PixelFormat,
            "CopyPixels" => WindowsPreviewNativeCall.CopyPixels,
            _ => throw new ArgumentOutOfRangeException(nameof(stage))
        };
    }
}
