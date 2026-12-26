using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;
/// <summary>Preserves the existing call-qualified HRESULT and original multi-failure ownership contract.</summary>
[TestClass]
public sealed class WindowsPreviewNativeFailureTests
{
    /// <summary>Reviewed payload failures never excuse decoder creation or an unknown HRESULT.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void NativeResultsKeepCallQualifiedRefusals()
    {
        WindowsPreviewNativeCall[] payload = [WindowsPreviewNativeCall.Initialize, WindowsPreviewNativeCall.FrameCount, WindowsPreviewNativeCall.Frame, WindowsPreviewNativeCall.Size, WindowsPreviewNativeCall.PixelFormat, WindowsPreviewNativeCall.CopyPixels];
        int[] recognized = [unchecked((int)0x88982f07), unchecked((int)0x88982f60), unchecked((int)0x88982f61), unchecked((int)0x88982f70), unchecked((int)0x88982f80)];
        foreach (WindowsPreviewNativeCall call in payload)
        {
            Assert.AreEqual(WindowsPreviewNativeStatus.Accepted, WindowsPreviewNativeResult.Observe(call, 0));
            foreach (int code in recognized)
            {
                Assert.AreEqual(WindowsPreviewNativeStatus.Refused, WindowsPreviewNativeResult.Observe(call, code));
            }

            System.Runtime.InteropServices.COMException unknown = Assert.ThrowsExactly<System.Runtime.InteropServices.COMException>(() => WindowsPreviewNativeResult.Observe(call, unchecked((int)0x80004005)));
            Assert.AreEqual(unchecked((int)0x80004005), unknown.HResult);
        }

        foreach (int code in recognized)
        {
            System.Runtime.InteropServices.COMException acquisition = Assert.ThrowsExactly<System.Runtime.InteropServices.COMException>(() => WindowsPreviewNativeResult.Observe(WindowsPreviewNativeCall.CreateDecoder, code));
            Assert.AreEqual(code, acquisition.HResult);
        }
    }

    /// <summary>Unexpected cancellation exceptions retain their original identity alongside cleanup failures.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncRetainsOriginalBodyAndRetirementFailures()
    {
        OperationCanceledException original = new("Unexpected native cancellation.");
        IOException retirement = new("Retirement.");
        List<object> released = [];
        WindowsPreviewNativeApi native = new(WindowsPreviewNativeApi.Native.OpenStream, () => throw original, resource =>
        {
            WindowsPreviewNativeApi.Native.Release(resource);
            released.Add(resource);
            throw retirement;
        }, WindowsPreviewNativeResult.Observe);
        AggregateException observed = await Assert.ThrowsExactlyAsync<AggregateException>(() => new WindowsPreviewImageDecoder(native).DecodeAsync(PreviewPngSamples.Create(3, 2).Encoded, PreviewTestPolicy.Create(), CancellationToken.None)).ConfigureAwait(false);
        CollectionAssert.AreEqual(new Exception[] { original, retirement }, observed.InnerExceptions.ToArray());
        Assert.HasCount(1, released);
    }

    /// <summary>A sole callback defect is rethrown unchanged after the already-owned stream retires.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public async Task DecodeAsyncPreservesSingleOriginalFault()
    {
        InvalidOperationException original = new("Original acquisition fault.");
        int releases = 0;
        WindowsPreviewNativeApi native = new(WindowsPreviewNativeApi.Native.OpenStream, () => throw original, resource =>
        {
            WindowsPreviewNativeApi.Native.Release(resource);
            releases++;
        }, WindowsPreviewNativeResult.Observe);
        InvalidOperationException observed = await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => new WindowsPreviewImageDecoder(native).DecodeAsync(PreviewPngSamples.Create(3, 2).Encoded, PreviewTestPolicy.Create(), CancellationToken.None)).ConfigureAwait(false);
        Assert.AreSame(original, observed);
        Assert.AreEqual(1, releases);
    }
}
