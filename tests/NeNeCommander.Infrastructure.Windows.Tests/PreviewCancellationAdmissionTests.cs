using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves cancellation takes precedence over syntax-only and incomplete-input outcomes.</summary>
[TestClass]
public sealed class PreviewCancellationAdmissionTests
{
    /// <summary>A cancelled partial or byte-limited PNG cannot become a publishable classification.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("8950")]
    [DataRow("89504E470D0A1A0A")]
    public async Task DecodeAsyncWhenPngClassificationIsAlreadyCancelledReturnsCancellationAsync(string hex)
    {
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        PreviewContentDecoder decoder = new(ForbiddenNative());

        PreviewDecodeOutcome result = await decoder.DecodeAsync(Convert.FromHexString(hex), ContentPreviewReadEnd.ByteCap, PreviewTestPolicy.Create(), cancellation.Token).ConfigureAwait(false);

        _ = Assert.IsInstanceOfType<PreviewDecodeCancelled>(result);
    }

    /// <summary>Provider/root shortcuts cannot replace an already requested cancellation with a refusal.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    [DataRow("C:\\")]
    [DataRow("\\\\server\\share\\")]
    [DataRow("\\\\server\\share\\file")]
    public async Task ReadAsyncWhenSyntaxOnlyTargetIsAlreadyCancelledReturnsCancellationAsync(string path)
    {
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        WindowsPreviewReadIo io = new((_, _, _, _) => throw new AssertFailedException("Cancelled input cannot read payload."));
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(), new WindowsLocalIoExecutionBoundary(), io, ForbiddenNative());
        ContentPreviewReadRequest request = PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path);

        ContentPreviewReadOutcome result = await port.ReadAsync(request, cancellation.Token).ConfigureAwait(false);

        _ = Assert.IsInstanceOfType<ContentPreviewReadCancelled>(result);
    }

    private static WindowsPreviewNativeApi ForbiddenNative()
    {
        return new WindowsPreviewNativeApi(
            _ => throw new AssertFailedException("Cancelled input cannot acquire an image stream."),
            () => throw new AssertFailedException("Cancelled input cannot acquire an image decoder."),
            _ => throw new AssertFailedException("Cancelled input cannot own a native image resource."), WindowsPreviewNativeResult.Observe);
    }
}
