using System;
using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves retained entries keep full native identity and cancelled verification never starts observation.</summary>
[TestClass]
public sealed class VerifiedRetainedEntryBoundaryTests
{
    /// <summary>Both retained native kinds require their exact original full identity.</summary>
    [TestMethod]
    [DataRow("file")]
    [DataRow("directory")]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-007")]
    public void MatchesRetainedWhenMetadataChangesRejectsOriginalEntry(string kind)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string text = kind == "file" ? root.WriteFile("retained", "kept") : root.CreateDirectory("retained");
        VerifiedTreeAccess access = new(new ScriptedWslFileSystem());
        TransferDirectoryEntry original = TransferDirectoryEntry.Create(access.Capture(Path(text)),
            kind == "file" ? DirectoryEntryKind.File : DirectoryEntryKind.Directory);
        Assert.IsTrue(access.MatchesRetained(original));
        root.SetLastWriteTimeUtc("retained", new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc));

        Assert.IsFalse(access.MatchesRetained(original));

        Assert.IsTrue(File.Exists(text) || Directory.Exists(text));
    }

    /// <summary>Unsupported retained providers return refusal without native drive probing.</summary>
    [TestMethod]
    public void MatchesRetainedWhenPathIsNotLocalReturnsFalse()
    {
        VerifiedTreeAccess access = Access(CancellationToken.None);
        TransferDirectoryEntry entry = TransferDirectoryEntry.Create(
            VerifiedEntrySnapshot.Create(Path(@"\\server\share\retained"), Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("identity")).Identity, FileObjectIdentity.Create("object")),
            DirectoryEntryKind.File);

        Assert.IsFalse(access.MatchesRetained(entry));
    }

    /// <summary>Cancellation has priority over provider rejection and native observation.</summary>
    [TestMethod]
    [DataRow("retained")]
    [DataRow("resolve")]
    public void InvokeWhenAlreadyCancelledStopsBeforeObservation(string operation)
    {
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        VerifiedTreeAccess access = Access(cancellation.Token);
        FileSystemPath path = Path(@"D:\proof\absent");
        TransferDirectoryEntry entry = TransferDirectoryEntry.Create(
            VerifiedEntrySnapshot.Create(path, Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("identity")).Identity, FileObjectIdentity.Create("object")), DirectoryEntryKind.File);
        Action invoke = operation == "retained" ? () => access.MatchesRetained(entry) : () => access.Resolve(path);

        OperationCanceledException failure = Assert.ThrowsExactly<OperationCanceledException>(invoke);

        Assert.AreEqual(cancellation.Token, failure.CancellationToken);
    }

    /// <summary>Unsupported providers retain the precise directory or verification refusal reason.</summary>
    [TestMethod]
    [DataRow("directory", "Planned directories require the admitted local NTFS boundary.")]
    [DataRow("resolve", "The verification provider is unavailable.")]
    public void InvokeWhenProviderUnavailableRejectsWithoutNativeObservation(string operation, string reason)
    {
        VerifiedTreeAccess access = Access(CancellationToken.None);
        FileSystemPath path = Path(@"\\server\share\retained");
        Action invoke = operation == "directory" ? () => access.CaptureDirectory(path) : () => access.Resolve(path);

        IOException failure = Assert.ThrowsExactly<IOException>(invoke);

        Assert.AreEqual(reason, failure.Message);
    }

    /// <summary>A file cannot supply directory children even when its own identity is available.</summary>
    [TestMethod]
    public void ChildrenWhenEntryIsFileRejectsDirectoryRequirement()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileSystemPath path = Path(root.WriteFile("file", "kept"));
        VerifiedTreeAccess access = new(new ScriptedWslFileSystem());

        IOException failure = Assert.ThrowsExactly<IOException>(() => access.Children(path));

        Assert.AreEqual("The entry is not a directory.", failure.Message);
        Assert.AreEqual("kept", File.ReadAllText(path.CanonicalText));
    }

    private static VerifiedTreeAccess Access(CancellationToken cancellationToken)
    {
        return new VerifiedTreeAccess(new ScriptedWslFileSystem(), new WindowsDriveBoundary(
            _ => throw new AssertFailedException("Refused verification reached native drive observation.")), cancellationToken);
    }

    private static FileSystemPath Path(string text)
    {
        return Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(text)).Path;
    }
}
