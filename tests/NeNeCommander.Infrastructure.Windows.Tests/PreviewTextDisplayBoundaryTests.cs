using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves newline completion and binary classification independently from display limits.</summary>
[TestClass]
public sealed class PreviewTextDisplayBoundaryTests
{
    /// <summary>A final CR at actual EOF is complete text and remains visible.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void DecodeWhenCrEndsAtEofPreservesCompleteCr()
    {
        ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode(Encoding.UTF8.GetBytes("a\r"), ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create()));

        Assert.AreEqual("a\r", text.Text);
        Assert.AreSame(TextPreviewDisplayEnd.Full, text.DisplayEnd);
    }

    /// <summary>A CR at the byte cap waits for a possible LF and cannot become a split line break.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void DecodeWhenCrEndsAtByteCapDefersIncompleteLineBreak()
    {
        ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode(Encoding.UTF8.GetBytes("a\r"), ContentPreviewReadEnd.ByteCap, PreviewTestPolicy.Create(input: 2)));

        Assert.AreEqual("a", text.Text);
        Assert.AreSame(TextPreviewDisplayEnd.Full, text.DisplayEnd);
    }

    /// <summary>A character limit cannot retain only the CR half of a complete CRLF.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void DecodeWhenCrLfExceedsCharacterLimitRetainsNeitherHalf()
    {
        ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode(Encoding.UTF8.GetBytes("a\r\nb"), ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create(characters: 2)));

        Assert.AreEqual("a", text.Text);
        Assert.AreSame(TextPreviewDisplayEnd.Characters, text.DisplayEnd);
    }

    /// <summary>Lone CR and all admitted Unicode separators consume one line boundary without becoming binary.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("\r")]
    [DataRow("\u0085")]
    [DataRow("\u2028")]
    [DataRow("\u2029")]
    public void DecodeWhenLineSeparatorExceedsLineLimitStopsBeforeBreak(string separator)
    {
        ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode(Encoding.UTF8.GetBytes("a" + separator + "b"), ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create(lines: 1)));

        Assert.AreEqual("a", text.Text);
        Assert.AreSame(TextPreviewDisplayEnd.Lines, text.DisplayEnd);
    }

    /// <summary>DEL/C1 controls remain binary even after the visible text is full, while NEL is separately admitted.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(0x7f)]
    [DataRow(0x80)]
    [DataRow(0x84)]
    [DataRow(0x86)]
    [DataRow(0x9f)]
    public void DecodeWhenControlFollowsDisplayLimitClassifiesWholeInputAsBinary(int control)
    {
        ContentPreviewContent content = PreviewTestPolicy.Decode(Encoding.UTF8.GetBytes("a" + (char)control), ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create(characters: 1));

        Assert.AreSame(ContentPreviewContent.TextBinary, content);
    }

    /// <summary>Tab is supported text rather than a rejected C0 control.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    public void DecodeWhenTextContainsTabPreservesText()
    {
        ContentPreviewText text = Assert.IsInstanceOfType<ContentPreviewText>(PreviewTestPolicy.Decode(Encoding.UTF8.GetBytes("a\tb"), ContentPreviewReadEnd.Eof, PreviewTestPolicy.Create()));

        Assert.AreEqual("a\tb", text.Text);
        Assert.AreSame(TextPreviewDisplayEnd.Full, text.DisplayEnd);
    }
}
