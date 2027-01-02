using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Checks native drag volume evidence with owned local paths.</summary>
[TestClass]
public sealed class WindowsDragStorageTests
{
    /// <summary>The local worker can observe a file and directory on the same volume.</summary>
    [TestMethod]
    public async Task ObserveAsyncWhenSourcesShareDestinationVolumeReturnsTrueAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileSystemPath file = Parse(root.CreateFile("sample.txt"));
        FileSystemPath directory = Parse(root.CreateDirectory("sample"));

        bool? observed = await WindowsDragStorage.ObserveAsync([file, directory], root.Path, CancellationToken.None);

        Assert.AreEqual(true, observed);
    }

    /// <summary>Loss of any source or cancellation invalidates the entire observation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-004")]
    public async Task ObserveAsyncWhenVolumeIsUncertainRefusesImplicitActionAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        FileSystemPath file = Parse(root.CreateFile("sample.txt"));
        FileSystemPath missing = Parse(root.Resolve("missing.txt"));

        Assert.IsNull(await WindowsDragStorage.ObserveAsync([file, missing], root.Path, CancellationToken.None));
        Assert.IsNull(await WindowsDragStorage.ObserveAsync([file], root.Path, new CancellationToken(true)));
        Assert.IsNull(await WindowsDragStorage.ObserveAsync([], root.Path, CancellationToken.None));
    }

    private static FileSystemPath Parse(string path)
    {
        return Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(path)).Path;
    }
}
