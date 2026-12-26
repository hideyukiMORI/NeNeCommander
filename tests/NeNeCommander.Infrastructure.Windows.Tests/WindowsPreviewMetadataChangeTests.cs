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

/// <summary>Proves a real held object's changed metadata prevents both text and image publication.</summary>
[TestClass]
public sealed class WindowsPreviewMetadataChangeTests
{
    /// <summary>Changed attributes invalidate the held text observation even when the file bytes are identical.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public async Task ReadAsyncWhenTextMetadataChangesRefusesObservationAsync()
    {
        await AssertChangedMetadataAsync([107, 101, 112, 116], 0).ConfigureAwait(false);
    }

    /// <summary>Native decoding does not authorize publication after the held file's metadata changes.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public async Task ReadAsyncWhenImageMetadataChangesRefusesObservationAsync()
    {
        await AssertChangedMetadataAsync(PreviewPngSamples.Create(3, 2).Encoded, 3).ConfigureAwait(false);
    }

    private static async Task AssertChangedMetadataAsync(byte[] payload, int expectedNativeRetirements)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = root.Resolve("content");
        File.WriteAllBytes(path, payload);
        FileAttributes originalAttributes = File.GetAttributes(path);
        WindowsPreviewNativeProbe native = new();
        SafeFileHandle? held = null;
        int changes = 0;
        WindowsPreviewReadIo io = new(async (handle, buffer, offset, token) =>
        {
            held = handle;
            PreviewIoOutcome<int> read = await WindowsPreviewReadIo.Native.ReadAsync(handle, buffer, offset, token).ConfigureAwait(false);
            if (offset == 0)
            {
                File.SetAttributes(path, originalAttributes | FileAttributes.Hidden);
                changes++;
            }
            return read;
        });
        WindowsContentPreviewPort port = new(new WindowsDriveBoundary(), new WindowsLocalIoExecutionBoundary(), io, native.Api);
        ContentPreviewReadRequest request = PreviewTestPolicy.Request(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path);

        ContentPreviewReadFailed outcome = Assert.IsInstanceOfType<ContentPreviewReadFailed>(await port.ReadAsync(request, CancellationToken.None).ConfigureAwait(false));

        Assert.AreSame(FileOperationFailureKind.IdentityChanged, outcome.Failure);
        Assert.AreEqual(1, changes);
        Assert.HasCount(expectedNativeRetirements, native.Released);
        Assert.IsNotNull(held);
        Assert.IsTrue(held.IsClosed);
        CollectionAssert.AreEqual(payload, File.ReadAllBytes(path));
        Assert.AreEqual(originalAttributes | FileAttributes.Hidden, File.GetAttributes(path));
    }
}
