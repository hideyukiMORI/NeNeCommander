using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves actual native wrapper retirement and cancellation at the image owner's entry.</summary>
[TestClass]
public sealed class WindowsPreviewNativeRetirementTests
{
    /// <summary>Retirement disables later generated COM interface queries on the exact acquired wrapper.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void NativeReleaseRetiresTheGeneratedWrapper()
    {
        INativePreviewStream? stream = WindowsPreviewNativeApi.Native.OpenStream(PreviewPngSamples.Create(3, 2).Encoded);
        ComObject wrapper = Assert.IsInstanceOfType<ComObject>(stream);
        try
        {
            IDynamicInterfaceCastable interfaces = wrapper;
            Assert.IsTrue(interfaces.IsInterfaceImplemented(typeof(INativePreviewStream).TypeHandle, true));

            WindowsPreviewNativeApi.Native.Release(wrapper);

            _ = Assert.ThrowsExactly<ObjectDisposedException>(() => interfaces.IsInterfaceImplemented(typeof(INativePreviewStream).TypeHandle, true));
        }
        finally
        {
            wrapper.FinalRelease();
        }
    }

    /// <summary>A foreign managed object cannot be treated as an owned native wrapper.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void NativeReleaseRefusesForeignOwnership()
    {
        InvalidOperationException failure = Assert.ThrowsExactly<InvalidOperationException>(() => WindowsPreviewNativeApi.Native.Release(new object()));

        Assert.AreEqual("A unique generated COM wrapper is required.", failure.Message);
    }

    /// <summary>A validated request cancelled before image-owner entry cannot acquire a stream.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task RunAsyncWhenCancelledBeforeNativeEntryDoesNotAcquireAsync()
    {
        byte[] input = PreviewPngSamples.Create(3, 2).Encoded;
        ContentPreviewPolicy policy = PreviewTestPolicy.Create();
        PreviewPngShape shape = Assert.IsInstanceOfType<PreviewPngAccepted<PreviewPngShape>>(PreviewPngValidator.Inspect(input, policy, CancellationToken.None)).Value;
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        WindowsPreviewNativeApi native = new(_ => throw new AssertFailedException("Stream acquisition is forbidden."),
            () => throw new AssertFailedException("Decoder acquisition is forbidden."),
            _ => throw new AssertFailedException("No wrapper was acquired."), WindowsPreviewNativeResult.Observe);

        PreviewDecodeOutcome result = await new WindowsPreviewImageRead(WindowsPreviewImageRequest.Create(shape, policy), input, native, cancellation.Token).RunAsync().ConfigureAwait(false);

        _ = Assert.IsInstanceOfType<PreviewDecodeCancelled>(result);
    }
}
