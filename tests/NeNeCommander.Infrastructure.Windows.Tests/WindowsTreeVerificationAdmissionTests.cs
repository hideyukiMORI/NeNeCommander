using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves file-only overwrite and exact tree membership at the verification owner.</summary>
[TestClass]
public sealed class WindowsTreeVerificationAdmissionTests
{
    /// <summary>Directory content cannot produce a file-overwrite verification receipt, even for two empty directories.</summary>
    [TestMethod]
    public void VerifyEntryWhenOverwriteRequiresRegularFileRejectsDirectory()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileSystemPath source = Path(root.CreateDirectory("source"));
        FileSystemPath target = Path(root.CreateDirectory("target"));
        VerifiedTreeAccess access = new(new WindowsWslFileSystem());

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            WindowsLocalTreeCopy.VerifyEntry(source, target, access, FileVerificationRequirements.OverwriteContents));

        Assert.AreEqual("Overwrite verification requires a regular file.", failure.Message);
        Assert.IsEmpty(Directory.GetFileSystemEntries(source.CanonicalText));
        Assert.IsEmpty(Directory.GetFileSystemEntries(target.CanonicalText));
    }

    /// <summary>A regular source file opposite a target directory must stop at the kind check before byte comparison.</summary>
    [TestMethod]
    public void VerifyEntryWhenTargetKindDiffersRejectsDirectoryForFile()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileSystemPath source = Path(root.WriteFile("source", "original"));
        FileSystemPath target = Path(root.CreateDirectory("target"));
        VerifiedTreeAccess access = new(new WindowsWslFileSystem());

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            WindowsLocalTreeCopy.VerifyEntry(source, target, access, FileVerificationRequirements.DefaultStream));

        Assert.AreEqual("The copied entry kind differs.", failure.Message);
        Assert.AreEqual("original", File.ReadAllText(source.CanonicalText));
        Assert.IsEmpty(Directory.GetFileSystemEntries(target.CanonicalText));
    }

    /// <summary>Reading equal content cannot conceal a source change between its first capture and the target observation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public void VerifyEntryWhenSourceChangesDuringTargetObservationRejectsEvidence()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileSystemPath source = Path(root.WriteFile("source", "same"));
        FileSystemPath target = Path(root.WriteFile("target", "same"));
        root.SetLastWriteTimeUtc("source", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        bool changed = false;
        WindowsDriveBoundary drives = new(path =>
        {
            if (!changed && path == target)
            {
                changed = true;
                root.SetLastWriteTimeUtc("source", new DateTime(2020, 1, 2, 0, 0, 0, DateTimeKind.Utc));
            }
            return DriveType.Fixed;
        });
        VerifiedTreeAccess access = new(new WindowsWslFileSystem(), drives);

        IOException failure = Assert.ThrowsExactly<IOException>(() =>
            WindowsLocalTreeCopy.VerifyEntry(source, target, access, FileVerificationRequirements.DefaultStream));

        Assert.IsTrue(changed);
        Assert.AreEqual("An entry changed during verification.", failure.Message);
        Assert.AreEqual("same", File.ReadAllText(source.CanonicalText));
        Assert.AreEqual("same", File.ReadAllText(target.CanonicalText));
    }

    /// <summary>A missing mapped child and a surplus target child have distinct refusal points and preserve all contents.</summary>
    [TestMethod]
    [DataRow("missing")]
    [DataRow("surplus")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public void VerifyChildrenWhenMembershipDiffersRejectsExactMismatch(string difference)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("source");
        FileSystemPath child = Path(root.WriteFile("source/file", "original"));
        FileSystemPath target = Path(root.CreateDirectory("target"));
        if (difference == "surplus")
        {
            _ = root.WriteFile("target/file", "original");
            _ = root.WriteFile("target/foreign", "foreign");
        }
        VerifiedTreeAccess access = new(new WindowsWslFileSystem());

        IOException failure = Assert.ThrowsExactly<IOException>(() => WindowsLocalTreeCopy.VerifyChildren([child], target, access));

        Assert.AreEqual(difference == "missing" ? "The copied directory entry set differs." :
            "The copied directory contains an unexpected entry.", failure.Message);
        Assert.AreEqual("original", File.ReadAllText(child.CanonicalText));
        Assert.HasCount(difference == "missing" ? 0 : 2, Directory.GetFileSystemEntries(target.CanonicalText));
        if (difference == "surplus")
        {
            Assert.AreEqual("foreign", File.ReadAllText(root.Resolve("target/foreign")));
        }
    }

    private static FileSystemPath Path(string path)
    {
        return WindowsLocalOperationTestContext.ParsePath(path);
    }
}
