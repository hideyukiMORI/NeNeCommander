using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves full original observations cannot silently refresh while the held native object remains unchanged.</summary>
[TestClass]
public sealed class WindowsTransferOriginalObservationTests
{
    /// <summary>A changed file or directory keeps the held object identity but cannot replace the saved full observation.</summary>
    [TestMethod]
    [DataRow("file")]
    [DataRow("directory")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public void ObserveOriginalWhenMetadataChangesRejectsWithoutReplacingBaseline(string kind)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string path = kind == "file" ? root.WriteFile("entry", "original") : root.CreateDirectory("entry");
        using SafeFileHandle handle = WindowsFileIdentifier.OpenForAttributes(path);
        using WindowsTransferHeldEntry entry = WindowsTransferHeldEntry.Take(WindowsTransferRecoveryTestFixture.Path(path), handle);
        VerifiedEntrySnapshot baseline = entry.Baseline;
        root.SetLastWriteTimeUtc("entry", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));
        Assert.AreEqual(baseline.ObjectIdentity, WindowsFileIdentifier.ReadLocalFacts(handle).ObjectIdentity);

        IOException failure = Assert.ThrowsExactly<IOException>(entry.ObserveOriginal);

        Assert.AreEqual("The original transfer entry changed.", failure.Message);
        Assert.AreSame(baseline, entry.Baseline);
        Assert.IsFalse(handle.IsClosed);
        Assert.IsTrue(File.Exists(path) || Directory.Exists(path));
    }
}
