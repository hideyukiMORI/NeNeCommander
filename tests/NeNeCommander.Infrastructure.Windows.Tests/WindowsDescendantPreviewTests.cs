using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Preview;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Directories;
using NeNeCommander.Infrastructure.Windows.Drives;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Tests search-to-preview identity using a real held NTFS chain.</summary>
[TestClass]
public sealed class WindowsDescendantPreviewTests
{
    /// <summary>Only the selected file from the walk can supply the shared bounded text preview.</summary>
    [TestMethod]
    public async Task ReadAsyncWhenNestedFileIsCurrentUsesCapturedFileAndPolicyAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.CreateDirectory("nested");
        _ = root.WriteFile(@"nested\item.txt", "verified");
        DescendantListing listing = await CaptureAsync(root.Path);
        DescendantEntry folder = Find(listing, "nested");
        DescendantEntry file = Find(listing, "item.txt");
        ContentPreviewPolicy policy = PreviewTestPolicy.Create();
        ContentPreviewReadRequest request = ContentPreviewReadRequest.ForDescendant(file, policy);

        ContentPreviewReadOutcome outcome = await new WindowsContentPreviewPort().ReadAsync(request, CancellationToken.None);

        Assert.IsFalse(folder.IsFile);
        Assert.IsTrue(file.IsFile);
        _ = Assert.ThrowsExactly<ArgumentException>(() => ContentPreviewReadRequest.ForDescendant(folder, policy));
        Assert.AreSame(file, request.Descendant);
        Assert.AreSame(file.Path, request.Location);
        Assert.AreSame(policy, request.Policy);
        ContentPreviewReadObserved observed = Assert.IsInstanceOfType<ContentPreviewReadObserved>(outcome);
        Assert.AreEqual("verified", Assert.IsInstanceOfType<ContentPreviewText>(observed.Content).Text);
    }

    /// <summary>A new root with the same file, a junction to the same parent or a new file must not disclose content.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    [DataRow("root")]
    [DataRow("file")]
    [DataRow("junction")]
    [DataRow("removable")]
    [DataRow("denied")]
    public async Task ReadAsyncWhenEvidenceChangesRefusesBeforeFirstByteAsync(string scenario)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string scope = root.CreateDirectory("scope");
        _ = root.CreateDirectory(@"scope\nested");
        string file = root.WriteFile(@"scope\nested\item.txt", "original");
        WindowsLocalPath start = Assert.IsInstanceOfType<WindowsLocalPath>(
            Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(scope)).Path);
        DescendantEntry entry = Find(await CaptureAsync(start), "item.txt");
        ContentPreviewReadRequest request = ContentPreviewReadRequest.ForDescendant(entry, PreviewTestPolicy.Create());
        ChangeTarget(root, scenario, file, scope);
        using FileStream? exclusive = scenario == "denied" ? File.Open(file, FileMode.Open, FileAccess.ReadWrite, FileShare.None) : null;
        WindowsDriveBoundary drive = new(_ => scenario == "removable" ? DriveType.Removable : DriveType.Fixed);
        WindowsPreviewReadIo io = new((_, _, _, _) => throw new InvalidOperationException("Unexpected payload read."));
        WindowsContentPreviewPort port = new(drive, new WindowsLocalIoExecutionBoundary(), io, WindowsPreviewNativeApi.Native);

        ContentPreviewReadOutcome outcome = await port.ReadAsync(request, CancellationToken.None);

        Assert.IsFalse(outcome is ContentPreviewReadObserved);
        if (scenario is "root" or "file")
        {
            Assert.AreSame(FileOperationFailureKind.IdentityChanged, Assert.IsInstanceOfType<ContentPreviewReadFailed>(outcome).Failure);
        }
    }

    private static void ChangeTarget(TestOwnedTemporaryRoot root, string scenario, string file, string scope)
    {
        string folder = root.Resolve(@"scope\nested");
        switch (scenario)
        {
            case "removable":
            case "denied":
                break;
            default:
                throw new InvalidOperationException("Unknown scenario.");
            case "file":
                File.Move(file, root.Resolve("old.txt"));
                File.WriteAllText(file, "replacement");
                break;
            case "root":
                Directory.Move(scope, root.Resolve("old"));
                _ = root.CreateDirectory("scope");
                Directory.Move(root.Resolve(@"old\nested"), folder);
                break;
            case "junction":
                Directory.Move(folder, root.Resolve("actual"));
                _ = root.CreateJunction(@"scope\nested", "actual");
                break;
        }
    }

    private static DescendantEntry Find(DescendantListing listing, string name)
    {
        return listing.Candidates.Cast<DescendantSelectionCandidate>().Single(row => row.Entry.Name == name).Entry;
    }

    private static Task<DescendantListing> CaptureAsync(WindowsLocalPath root)
    {
        WindowsDescendantSearchPort port = new(new WindowsLocalIoExecutionBoundary());
        return port.CaptureAsync(root, HiddenItemVisibility.Hidden, static _ => Assert.Fail("Unexpected batch."), CancellationToken.None);
    }
}
