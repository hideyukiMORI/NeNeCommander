using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.Application.Tests;

/// <summary>Proves strict scalar syntax and observable display/byte facts through the public content factory.</summary>
[TestClass]
public sealed class PreviewTextContractTests
{
    /// <summary>Allowed controls, complete scalars and CRLF survive without normalization.</summary>
    [TestMethod]
    [DataRow("")]
    [DataRow("a")]
    [DataRow("é")]
    [DataRow("漢")]
    [DataRow("😀")]
    [DataRow("\t")]
    [DataRow("\r")]
    [DataRow("\n")]
    [DataRow("a\r\nb")]
    [DataRow("a\rb")]
    [DataRow("a\nb")]
    [DataRow("a\u0085b")]
    [DataRow("a\u2028b")]
    [DataRow("a\u2029b")]
    [DataRow("\u00A0")]
    public void FullUtf8PreservesExactDisplayAndEncodedByteCount(string text)
    {
        int bytes = Encoding.UTF8.GetByteCount(text);
        ContentPreviewReadObserved outcome = PreviewContractValues.Observe(text, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(bytes, ContentPreviewReadEnd.Eof));
        ContentPreviewText content = Assert.IsInstanceOfType<ContentPreviewText>(outcome.Content);
        Assert.AreEqual(text, content.Text);
        Assert.AreSame(TextPreviewEncoding.Utf8, content.Encoding);
        Assert.AreSame(TextPreviewDisplayEnd.Full, content.DisplayEnd);
        if (bytes > 0)
        {
            _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe(text, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(bytes - 1, ContentPreviewReadEnd.Eof)));
        }
    }

    /// <summary>Incomplete scalars and disallowed C0/C1 controls cannot become display content.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow("a\0")]
    [DataRow("\u001F")]
    [DataRow("\u007F")]
    [DataRow("\u0084")]
    [DataRow("\u0086")]
    [DataRow("\u009F")]
    public void TextRejectsInvalidScalarsAndControls(string text)
    {
        _ = Assert.ThrowsExactly<ArgumentException>(() => ContentPreviewContent.Text(text, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full));
    }

    /// <summary>Constructs malformed UTF-16 at runtime so attribute metadata cannot replace isolated surrogates.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DataRow(0xD800, "")]
    [DataRow(0xDC00, "")]
    [DataRow(0xD800, "a")]
    public void TextRejectsInvalidScalarSequences(int codeUnit, string suffix)
    {
        string text = new((char)codeUnit, 1);
        text += suffix;
        Assert.AreEqual((char)codeUnit, text[0]);
        _ = Assert.ThrowsExactly<ArgumentException>(() => ContentPreviewContent.Text(text, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full));
    }

    /// <summary>UTF-16 display requires its two-byte BOM and exact complete code units.</summary>
    [TestMethod]
    [DataRow("")]
    [DataRow("a")]
    [DataRow("😀")]
    public void FullUtf16RequiresBomAndExactUnitBytes(string text)
    {
        int bytes = Encoding.Unicode.GetByteCount(text) + 2;
        foreach (TextPreviewEncoding encoding in new[] { TextPreviewEncoding.Utf16Le, TextPreviewEncoding.Utf16Be })
        {
            ContentPreviewReadObserved accepted = PreviewContractValues.Observe(text, encoding, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(bytes, ContentPreviewReadEnd.Eof));
            Assert.AreSame(encoding, Assert.IsInstanceOfType<ContentPreviewText>(accepted.Content).Encoding);
            _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe(text, encoding, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(bytes - 1, ContentPreviewReadEnd.Eof)));
        }
    }

    /// <summary>Display limits count CRLF once, refuse surplus lines and retain scalar-safe character truncation.</summary>
    [TestMethod]
    public void ObservedEnforcesIndependentCharacterAndLogicalLineLimits()
    {
        _ = PreviewContractValues.Observe("a\r\nb", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(4, ContentPreviewReadEnd.Eof, characters: 4));
        _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe("abcde", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(5, ContentPreviewReadEnd.Eof, characters: 4)));
        foreach (string text in new[] { "a\nb\nc", "a\r\nb\r\nc", "\u0085\u2028", "\u2029\r" })
        {
            _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe(text, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(Encoding.UTF8.GetByteCount(text), ContentPreviewReadEnd.Eof)));
        }
        _ = PreviewContractValues.Observe("abc", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, PreviewContractValues.TextRead(16, ContentPreviewReadEnd.Eof, characters: 4));
        _ = PreviewContractValues.Observe("abcd", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, PreviewContractValues.TextRead(16, ContentPreviewReadEnd.Eof, characters: 4));
        _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe("ab", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, PreviewContractValues.TextRead(16, ContentPreviewReadEnd.Eof, characters: 4)));
        _ = PreviewContractValues.Observe("a\nb", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines, PreviewContractValues.TextRead(16, ContentPreviewReadEnd.Eof));
        _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe("abc", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines, PreviewContractValues.TextRead(16, ContentPreviewReadEnd.Eof)));
        _ = PreviewContractValues.Observe(string.Empty, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, PreviewContractValues.TextRead(4, ContentPreviewReadEnd.Eof, characters: 1));
        _ = PreviewContractValues.Observe(string.Empty, TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines, PreviewContractValues.TextRead(1, ContentPreviewReadEnd.Eof, lines: 1));
    }

    /// <summary>Supplies the twelve previously reproduced impossible trusted-producer combinations.</summary>
    public static IEnumerable<object[]> ImpossibleFacts()
    {
        return [
            ["a", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, PreviewContractValues.TextRead(1, ContentPreviewReadEnd.Eof, 1, 2)],
            ["", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, PreviewContractValues.TextRead(1, ContentPreviewReadEnd.Eof, 1, 2)],
            ["a", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(2, ContentPreviewReadEnd.Eof, 8, 2)],
            ["a", TextPreviewEncoding.Utf16Le, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(5, ContentPreviewReadEnd.Eof, 8, 2)],
            ["\uFEFF", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(3, ContentPreviewReadEnd.Eof, 8, 2)],
            ["a", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines, PreviewContractValues.TextRead(2, ContentPreviewReadEnd.Eof, 1, 1)],
            ["a", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(9, ContentPreviewReadEnd.ByteCap, 8, 2)],
            ["a", TextPreviewEncoding.Utf16Be, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(10, ContentPreviewReadEnd.ByteCap, 8, 2)],
            ["\r", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(1, ContentPreviewReadEnd.ByteCap, 8, 2)],
            ["", TextPreviewEncoding.Utf16Le, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(2, ContentPreviewReadEnd.ByteCap, 8, 2)],
            ["\uFEFF", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, PreviewContractValues.TextRead(4, ContentPreviewReadEnd.Eof, 1, 2)],
            ["\r", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines, PreviewContractValues.TextRead(2, ContentPreviewReadEnd.ByteCap, 8, 2)],
        ];
    }

    /// <summary>False completeness, missing omitted bytes and impossible capped tails stay refused.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-027")]
    [DynamicData(nameof(ImpossibleFacts))]
    public void ObservedRejectsImpossibleProducerFacts(string text, TextPreviewEncoding encoding,
        TextPreviewDisplayEnd display, ContentPreviewObservation observation)
    {
        _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe(text, encoding, display, observation));
    }

    /// <summary>Full display can end before input EOF, including the seven-byte BOM/CR/incomplete-scalar tail.</summary>
    [TestMethod]
    public void CappedFullDisplayPreservesAdmittedTailBoundaries()
    {
        _ = PreviewContractValues.Observe("bounded", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(7, ContentPreviewReadEnd.ByteCap));
        _ = PreviewContractValues.Observe("\uFEFF", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(6, ContentPreviewReadEnd.Eof));
        _ = PreviewContractValues.Observe("a", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(4, ContentPreviewReadEnd.Eof));
        _ = PreviewContractValues.Observe("a", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(8, ContentPreviewReadEnd.ByteCap));
        _ = PreviewContractValues.Observe("\uFEFF", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(10, ContentPreviewReadEnd.ByteCap));
        _ = PreviewContractValues.Observe("\r", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(8, ContentPreviewReadEnd.ByteCap));
        foreach (TextPreviewEncoding encoding in new[] { TextPreviewEncoding.Utf16Le, TextPreviewEncoding.Utf16Be })
        {
            _ = PreviewContractValues.Observe("a", encoding, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(9, ContentPreviewReadEnd.ByteCap));
            _ = PreviewContractValues.Observe("\r", encoding, TextPreviewDisplayEnd.Full, PreviewContractValues.TextRead(9, ContentPreviewReadEnd.ByteCap));
            _ = PreviewContractValues.Observe("a", encoding, TextPreviewDisplayEnd.Characters, PreviewContractValues.TextRead(6, ContentPreviewReadEnd.Eof, characters: 1));
            _ = PreviewContractValues.Observe("", encoding, TextPreviewDisplayEnd.Characters, PreviewContractValues.TextRead(6, ContentPreviewReadEnd.Eof, characters: 1));
            _ = PreviewContractValues.Observe("\r", encoding, TextPreviewDisplayEnd.Lines, PreviewContractValues.TextRead(6, ContentPreviewReadEnd.ByteCap));
            _ = Assert.ThrowsExactly<ArgumentException>(() => PreviewContractValues.Observe("a", encoding, TextPreviewDisplayEnd.Characters, PreviewContractValues.TextRead(7, ContentPreviewReadEnd.Eof, characters: 1)));
        }
        _ = PreviewContractValues.Observe("\r", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Lines, PreviewContractValues.TextRead(3, ContentPreviewReadEnd.ByteCap));
        _ = PreviewContractValues.Observe("\uFEFF", TextPreviewEncoding.Utf8, TextPreviewDisplayEnd.Characters, PreviewContractValues.TextRead(7, ContentPreviewReadEnd.Eof, characters: 1));
    }
}
