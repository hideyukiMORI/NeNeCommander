using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Drives;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Wsl;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

/// <summary>Verifies read-only observation qualification across editor replacement.</summary>
[TestClass]
public sealed class AddressObservationTests
{
    /// <summary>A late result must never become a new editor's suggestion.</summary>
    [TestMethod]
    public async Task ObserveAsyncWhenEditorChangesDiscardsOutstandingListing()
    {
        ScriptedDirectoryReadPort reader = ScriptedDirectoryReadPort.Create();
        AddressEditorSession session = new(reader, new ScriptedDriveCatalog(), new ScriptedWslDistributionCatalog(), new ScriptedWslDistributionCatalog());
        WindowsLocalPath parent = Parent();
        AddressEditorState first = Open(session, parent);
        TaskCompletionSource<DirectoryReadOutcome> pending = reader.EnqueuePending();
        Task<DirectoryListing?> result = session.ObserveAsync(first, parent, CancellationToken.None);
        AddressEditorState next = Open(session, parent);
        pending.SetResult(DirectoryReadOutcome.Succeeded(Listing(parent), null));
        Assert.IsNull(await result);
        Assert.IsNull(await session.ObserveAsync(first, parent, CancellationToken.None));
        Assert.AreSame(next, session.Current);
        Assert.HasCount(1, reader.Requests);
        _ = Assert.IsInstanceOfType<AddressDirectoryRequest>(reader.Requests[0]);
        Assert.AreEqual(DirectoryListing.EntryBoundaryLimit, reader.Requests[0].EntryBoundary);
    }

    /// <summary>Admits only a successful matching listing under the current owner.</summary>
    [TestMethod]
    public async Task ObserveAsyncWhenParentIsCurrentNeverChangesEditor()
    {
        ScriptedDirectoryReadPort reader = ScriptedDirectoryReadPort.Create();
        AddressEditorSession session = new(reader, new ScriptedDriveCatalog(), new ScriptedWslDistributionCatalog(), new ScriptedWslDistributionCatalog());
        WindowsLocalPath parent = Parent();
        Assert.IsNull(await session.ObserveAsync(session.Current, parent, CancellationToken.None));
        AddressEditorState first = Open(session, parent);
        Assert.IsNull(await session.ObserveAsync(first, parent, new CancellationToken(true)));
        DirectoryListing listing = Listing(parent);
        reader.Enqueue(DirectoryReadOutcome.Succeeded(listing, null));
        Assert.AreSame(listing, await session.ObserveAsync(first, parent, CancellationToken.None));
        reader.Enqueue(DirectoryReadOutcome.Cancelled());
        Assert.IsNull(await session.ObserveAsync(first, parent, CancellationToken.None));
        Assert.AreSame(first, session.Current);
        Assert.HasCount(2, reader.Requests);
    }

    /// <summary>Only a live address owner can obtain roots, without asking for a directory.</summary>
    [TestMethod]
    public async Task RootsAsyncWhenDraftClosesIgnoresLateDriveResults()
    {
        ScriptedDirectoryReadPort reader = ScriptedDirectoryReadPort.Create();
        ScriptedDriveCatalog drives = new();
        WslPath ubuntu = (WslPath)Assert.IsInstanceOfType<PathParseSuccess>(
            FileSystemPath.Parse(@"\\wsl.localhost\Ubuntu")).Path;
        ScriptedWslDistributionCatalog wsl = ScriptedWslDistributionCatalog.Completed(WslDistributionCatalogOutcome.Succeeded([ubuntu]));
        AddressEditorSession session = new(reader, drives, wsl, new ScriptedWslDistributionCatalog());
        _ = Assert.IsInstanceOfType<LocationsClosed>(await session.RootsAsync(session.Current, CancellationToken.None));
        AddressEditorState first = Open(session, Parent());
        Task<LocationsState> pending = session.RootsAsync(first, CancellationToken.None);
        AddressEditorState next = Open(session, Parent());
        DriveCatalogOutcome result = DriveCatalogOutcome.Succeeded([], 0);
        drives.Complete(result);
        _ = Assert.IsInstanceOfType<LocationsClosed>(await pending);
        LocationsOpen listed = Assert.IsInstanceOfType<LocationsOpen>(await session.RootsAsync(next, CancellationToken.None));
        Assert.AreSame(ubuntu, listed.Items[0].Location);
        Assert.AreEqual(2, wsl.CallCount);
        Assert.AreEqual(2, drives.CallCount);
        Assert.IsEmpty(reader.Requests);
        Assert.AreSame(next, session.Current);
    }

    /// <summary>The same read port receives only local or typed WSL requests, never an ordinary share.</summary>
    [TestMethod]
    public async Task ObserveAsyncAdmitsWslAndRefusesNetworkShares()
    {
        ScriptedDirectoryReadPort reader = ScriptedDirectoryReadPort.Create();
        AddressEditorSession session = new(reader, new ScriptedDriveCatalog(),
            new ScriptedWslDistributionCatalog(), new ScriptedWslDistributionCatalog());
        AddressEditorState current = Open(session, Parent());
        FileSystemPath remote = Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"\\server\share")).Path;
        Assert.IsNull(await session.ObserveAsync(current, remote, CancellationToken.None));
        Assert.IsEmpty(reader.Requests);
        FileSystemPath home = Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"\\wsl$\Ubuntu\home")).Path;
        DirectoryListing listing = Listing(home);
        reader.Enqueue(DirectoryReadOutcome.Succeeded(listing, null));
        Assert.AreSame(listing, await session.ObserveAsync(current, home, CancellationToken.None));
        Assert.HasCount(1, reader.Requests);
        Assert.AreSame(home, reader.Requests[0].Location);
        Assert.AreSame(current, session.Current);
    }

    private static AddressEditorState Open(AddressEditorSession session, WindowsLocalPath parent)
    {
        return session.Open(new AddressEditAdmitted(new AddressEditing(PaneSide.Left, parent)));
    }

    private static WindowsLocalPath Parent()
    {
        return (WindowsLocalPath)Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"D:\Studio")).Path;
    }

    private static DirectoryListing Listing(FileSystemPath parent)
    {
        return Assert.IsInstanceOfType<DirectoryListingAccepted>(
            DirectoryListing.Create(parent, [], DirectoryListingCompleteness.Complete, 0)).Listing;
    }
}
