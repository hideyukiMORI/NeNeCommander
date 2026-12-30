using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves malformed native acquisition results cannot publish content or strand an acquired wrapper.</summary>
[TestClass]
public sealed class WindowsPreviewAcquisitionFailureTests
{
    /// <summary>A missing stream is a boundary defect and cannot advance to decoder acquisition.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncWhenStreamIsAbsentStopsBeforeDecoderAsync()
    {
        int streams = 0;
        WindowsPreviewNativeApi native = new(_ =>
        {
            streams++;
            return null;
        }, () => throw new AssertFailedException("Decoder acquisition is forbidden."), _ => throw new AssertFailedException("No resource was acquired."), WindowsPreviewNativeResult.Observe);

        InvalidOperationException failure = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => new WindowsPreviewImageDecoder(native).DecodeAsync(PreviewPngSamples.Create(3, 2).Encoded, PreviewTestPolicy.Create(), CancellationToken.None)).ConfigureAwait(false);

        Assert.AreEqual("Native memory stream acquisition returned no wrapper.", failure.Message);
        Assert.AreEqual(1, streams);
    }

    /// <summary>A successful HRESULT without a decoder is a defect; the actual acquired stream still retires once.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(0)]
    [DataRow(1)]
    public async Task DecodeAsyncWhenSuccessfulDecoderIsAbsentRetiresStreamAsync(int hresult)
    {
        INativePreviewStream? stream = null;
        List<object> released = [];
        WindowsPreviewNativeApi native = new(bytes =>
        {
            stream = WindowsPreviewNativeApi.Native.OpenStream(bytes);
            return stream;
        }, () => WindowsPreviewDecoderAcquisition.Create(hresult, null), resource =>
        {
            WindowsPreviewNativeApi.Native.Release(resource);
            released.Add(resource);
        }, WindowsPreviewNativeResult.Observe);

        InvalidOperationException failure = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => new WindowsPreviewImageDecoder(native).DecodeAsync(PreviewPngSamples.Create(3, 2).Encoded, PreviewTestPolicy.Create(), CancellationToken.None)).ConfigureAwait(false);

        Assert.AreEqual("Successful decoder acquisition returned no wrapper.", failure.Message);
        Assert.IsNotNull(stream);
        CollectionAssert.AreEqual(new object[] { stream }, released.ToArray());
    }

    /// <summary>Decoder acquisition failure remains a defect even for payload-specific HRESULTs and retires provisional wrappers.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(unchecked((int)0x88982f60))]
    [DataRow(unchecked((int)0x80004005))]
    public async Task DecodeAsyncWhenDecoderAcquisitionFailsRetiresReturnedWrapperAsync(int hresult)
    {
        INativePreviewStream? stream = null;
        INativePreviewDecoder? decoder = null;
        List<object> released = [];
        WindowsPreviewNativeApi native = new(bytes =>
        {
            stream = WindowsPreviewNativeApi.Native.OpenStream(bytes);
            return stream;
        }, () =>
        {
            WindowsPreviewDecoderAcquisition acquired = WindowsPreviewNativeApi.Native.OpenDecoder();
            Assert.IsTrue(acquired.HResult >= 0);
            decoder = acquired.Decoder;
            return WindowsPreviewDecoderAcquisition.Create(hresult, decoder);
        }, resource =>
        {
            WindowsPreviewNativeApi.Native.Release(resource);
            released.Add(resource);
        }, WindowsPreviewNativeResult.Observe);

        COMException failure = await Assert.ThrowsExactlyAsync<COMException>(() => new WindowsPreviewImageDecoder(native).DecodeAsync(PreviewPngSamples.Create(3, 2).Encoded, PreviewTestPolicy.Create(), CancellationToken.None)).ConfigureAwait(false);

        Assert.AreEqual(hresult, failure.HResult);
        Assert.IsNotNull(stream);
        Assert.IsNotNull(decoder);
        CollectionAssert.AreEqual(new object[] { decoder, stream }, released.ToArray());
    }

    /// <summary>An unexpected cancellation thrown before stream ownership is preserved without fabricated retirement.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncWhenStreamCallbackThrowsCancellationRetainsOriginalAsync()
    {
        OperationCanceledException original = new("Unexpected stream callback cancellation.");
        WindowsPreviewNativeApi native = new(_ => throw original,
            () => throw new AssertFailedException("Decoder acquisition is forbidden."), _ => throw new AssertFailedException("No resource was acquired."), WindowsPreviewNativeResult.Observe);

        OperationCanceledException failure = await Assert.ThrowsExactlyAsync<OperationCanceledException>(() => new WindowsPreviewImageDecoder(native).DecodeAsync(PreviewPngSamples.Create(3, 2).Encoded, PreviewTestPolicy.Create(), CancellationToken.None)).ConfigureAwait(false);

        Assert.AreSame(original, failure);
    }
}
