using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Panes;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Checks localized clipboard outcomes independently of keyboard routing.</summary>
[TestClass]
[TestCategory("Adversarial")]
[TestProperty("ThreatId", "ADV-014")]
public sealed class FileClipboardStatusTests
{
    /// <summary>Each locale distinguishes confirmation, cancellation, refusal, replacement and uncertainty.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public void ForPublicationWhenReadingLocaleDistinguishesPublicationOutcomes(string locale)
    {
        PresentationResourceCatalog catalog = new(locale);
        HashSet<string> messages = [];
        foreach (OperationStatus refusal in new[] { OperationStatus.ExternalMoveUnsupported, OperationStatus.ClipboardChanged,
            OperationStatus.ClipboardOpenFailed, OperationStatus.PasteRequestRejected })
        {
            string message = catalog.Get(refusal.ResourceKey);
            Assert.IsFalse(string.IsNullOrWhiteSpace(message));
            Assert.IsTrue(messages.Add(message));
        }
        Check(OperationKind.Copy, FileClipboardPublication.Published, "OperationStatusClipboardCopyPublished");
        Check(OperationKind.Move, FileClipboardPublication.Published, "OperationStatusClipboardCutPublished");
        Check(OperationKind.Move, FileClipboardPublication.CutNotRetained, "OperationStatusClipboardCutNotRetained");
        Check(OperationKind.Move, FileClipboardPublication.Refused, "OperationStatusClipboardRefused");
        Check(OperationKind.Copy, FileClipboardPublication.Replaced, "OperationStatusClipboardReplaced");
        Check(OperationKind.Move, FileClipboardPublication.Uncertain, "OperationStatusClipboardUncertain");

        void Check(OperationKind kind, FileClipboardPublication publication, string expected)
        {
            OperationStatus status = OperationStatus.ForPublication(kind, publication);
            Assert.AreSame(publication == FileClipboardPublication.Published ? OperationBarTone.Idle : OperationBarTone.Failure,
                status.PublicationTone);
            string key = status.ResourceKey;
            Assert.AreEqual(expected, key);
            string text = catalog.Get(key);
            Assert.IsFalse(string.IsNullOrWhiteSpace(text));
            Assert.IsTrue(messages.Add(text));
        }
    }
}
