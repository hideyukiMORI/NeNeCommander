using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves short ordinary bytes retain text classification through the shared decoder.</summary>
[TestClass]
public sealed class PreviewContentClassificationTests
{
    /// <summary>Non-signature input cannot be mistaken for a partial PNG or require native acquisition.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("")]
    [DataRow("a")]
    [DataRow(" ")]
    [DataRow("abcdefg")]
    [DataRow("abcdefgh")]
    public async Task DecodeAsyncWhenShortInputIsOrdinaryTextPreservesExactTextAsync(string expected)
    {
        WindowsPreviewNativeApi native = new(
            _ => throw new AssertFailedException("Text cannot acquire a native image stream."),
            () => throw new AssertFailedException("Text cannot acquire a native image decoder."),
            _ => throw new AssertFailedException("Text cannot own a native image resource."), WindowsPreviewNativeResult.Observe);

        PreviewDecodeCompleted result = Assert.IsInstanceOfType<PreviewDecodeCompleted>(await new PreviewContentDecoder(native).DecodeAsync(Encoding.UTF8.GetBytes(expected), ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create(), CancellationToken.None).ConfigureAwait(false));
        ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(result.Content);

        Assert.AreEqual(expected, text.Text);
        Assert.AreSame(TextPreviewEncoding.Utf8, text.Encoding);
        Assert.AreSame(TextPreviewDisplayEnd.Full, text.DisplayEnd);
    }

    /// <summary>Both supported UTF-16 byte orders retain their observable encoding identity.</summary>
    [TestMethod]
    [DataRow("FFFE6100", "LE")]
    [DataRow("FEFF0061", "BE")]
    public void DecodeWhenUtf16HasBomRetainsEncoding(string hex, string order)
    {
        ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode(Convert.FromHexString(hex), ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create()));

        Assert.AreEqual("a", text.Text);
        Assert.AreSame(order == "LE" ? TextPreviewEncoding.Utf16Le : TextPreviewEncoding.Utf16Be, text.Encoding);
        Assert.AreSame(TextPreviewDisplayEnd.Full, text.DisplayEnd);
    }
}
