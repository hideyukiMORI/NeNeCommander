using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves decoder chunk boundaries and line counts preserve complete validated text.</summary>
[TestClass]
public sealed class PreviewTextChunkBoundaryTests
{
    /// <summary>A scalar or CRLF across a conversion block cannot truncate the remaining text.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("😀")]
    [DataRow("\r\n")]
    public void DecodeWhenTextCrossesConversionBlockPreservesCompleteTail(string boundary)
    {
        string expected = new string('a', 255) + boundary + new string('z', 80);

        ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode(Encoding.UTF8.GetBytes(expected), ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create()));

        Assert.AreEqual(expected, text.Text);
        Assert.AreSame(TextPreviewDisplayEnd.Full, text.DisplayEnd);
    }

    /// <summary>Invalid bytes after multiple conversion blocks cannot hide behind a display cap.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void DecodeWhenInvalidTailFollowsConversionBlockRejectsWholeInput()
    {
        byte[] bytes = [.. Encoding.UTF8.GetBytes(new string('a', 300)), 0xff];

        ContentPreviewContent content = PreviewTestPolicy.Decode(bytes, ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create(characters: 1));

        Assert.AreSame(ContentPreviewContent.TextInvalid, content);
    }

    /// <summary>Each admitted separator consumes exactly one of two available display lines.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("\n")]
    [DataRow("\r")]
    [DataRow("\r\n")]
    [DataRow("\u0085")]
    [DataRow("\u2028")]
    [DataRow("\u2029")]
    public void DecodeWhenThirdLineExceedsLimitRetainsFirstTwoLines(string separator)
    {
        ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode(Encoding.UTF8.GetBytes("a" + separator + "b" + separator + "c"), ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create(lines: 2)));

        Assert.AreEqual("a" + separator + "b", text.Text);
        Assert.AreSame(TextPreviewDisplayEnd.Lines, text.DisplayEnd);
    }
}
