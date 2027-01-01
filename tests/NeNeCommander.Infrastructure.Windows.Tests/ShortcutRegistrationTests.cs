using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Execution;
using NeNeCommander.Infrastructure.Windows.Launching;
using NeNeCommander.Infrastructure.Windows.Settings;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Checks the registration boundary and durable changes under an isolated settings root.</summary>
[TestClass]
public sealed class ShortcutRegistrationTests
{
    /// <summary>Never activate a package by its filename alone or guess between two application IDs.</summary>
    [TestMethod]
    public void ResolveWhenPackageIdentityIsMissingOrAmbiguousRejects()
    {
        const string Folder = @"C:\Program Files\WindowsApps\Package_1.0";
        const string Path = Folder + @"\Example.exe";
        InstalledDesktopApp first = new("Example", Folder, Path, "Package!First");
        InstalledDesktopApp second = new("Example", Folder, Path, "Package!Second");
        Assert.IsTrue(WindowsPackageActivation.IsPackagePath(Path));
        Assert.IsFalse(WindowsPackageActivation.IsPackagePath(@"C:\Programs\Example.exe"));
        Assert.AreEqual("Package!First", WindowsPackageActivation.Resolve(Folder + @"\EXAMPLE.exe", [first]));
        Assert.IsNull(WindowsPackageActivation.Resolve(@"C:\Programs\Example.exe", [first]));
        Assert.IsNull(WindowsPackageActivation.Resolve(Path, [first, second]));
        Assert.IsNull(WindowsPackageActivation.Resolve(Path, []));
    }

    /// <summary>Checks create, edit and delete through independent store reads.</summary>
    [TestMethod]
    public async Task WriteAsyncWhenRegistrationChangesReopensEachPublishedListAsync()
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        _ = root.WriteFile("settings.json", "{\"schemaVersion\":1,\"showHiddenItems\":true,\"colorScheme\":\"ubuntu\"}");
        foreach (string? key in new string?[] { "Ctrl+Alt+N", "Ctrl+Alt+B", null })
        {
            WindowsLocalSettingsStore store = CreateStore(root);
            UserSettings before = Assert.IsInstanceOfType<SettingsRead>(await store.ReadAsync(CancellationToken.None)).Settings;
            ShortcutCatalog catalog = key is null ? ShortcutCatalog.Empty : Registration(key);
            _ = Assert.IsInstanceOfType<SettingsWriteSucceeded>(
                await store.WriteAsync(before.WithShortcuts(catalog), CancellationToken.None));
            UserSettings after = Assert.IsInstanceOfType<SettingsRead>(
                await CreateStore(root).ReadAsync(CancellationToken.None)).Settings;
            Assert.AreSame(ColorScheme.Ubuntu, after.Display.ColorScheme);
            Assert.HasCount(catalog.Apps.Count, after.Shortcuts.Apps);
            if (key is not null)
            {
                Assert.AreEqual(catalog.Apps[0], after.Shortcuts.Apps[0]);
            }
        }
    }

    /// <summary>Rejects remote and relative inputs before attempting to read a link.</summary>
    [TestMethod]
    [DataRow(@"\\host\share\tool.lnk")]
    [DataRow(@"\\wsl$\Ubuntu\tool.exe")]
    [DataRow(@"tool.exe")]
    [DataRow(@"C:\folder\..\tool.exe")]
    [DataRow(@"https://example.org/launch.exe")]
    public async Task ResolveAsyncWhenSourceIsNotCanonicalLocalRejectsInputAsync(string input)
    {
        WindowsShellFileLauncher launcher = new(new WindowsLocalIoExecutionBoundary());
        Assert.IsNull(await launcher.Shortcuts.ResolveAsync(input, CancellationToken.None));
    }

    /// <summary>Accepts the quoted form produced by copying a Windows path.</summary>
    [TestMethod]
    public async Task ResolveAsyncWhenPastedPathIsQuotedAdmitsTheExecutableOnlyAsync()
    {
        WindowsShellFileLauncher launcher = new(new WindowsLocalIoExecutionBoundary());
        string? path = await launcher.Shortcuts.ResolveAsync(" \"C:\\Program Files\\App.exe\" ", CancellationToken.None);
        Assert.AreEqual(@"C:\Program Files\App.exe", path);
    }

    private static WindowsLocalSettingsStore CreateStore(TestOwnedTemporaryRoot root)
    {
        WindowsLocalPath path = Assert.IsInstanceOfType<WindowsLocalPath>(
            Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(root.Resolve("settings.json"))).Path);
        return new WindowsLocalSettingsStore(path, new WindowsLocalIoExecutionBoundary(), new DeterministicIdentifierSource());
    }

    private static ShortcutCatalog Registration(string key)
    {
        RegisteredApp? app = RegisteredApp.Create(@"C:\Program Files\WindowsApps\Sample_1.0.0.0_x64__publisher\Sample.exe",
            key, new LaunchOptions(), null);
        Assert.IsNotNull(app);
        ShortcutCatalog? catalog = ShortcutCatalog.Create(null, [app]);
        Assert.IsNotNull(catalog);
        return catalog;
    }
}
