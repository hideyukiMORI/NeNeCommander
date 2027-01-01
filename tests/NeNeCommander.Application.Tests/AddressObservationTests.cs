using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Panes;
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
        AddressEditorSession session = new(reader);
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
        AddressEditorSession session = new(reader);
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

    private static AddressEditorState Open(AddressEditorSession session, WindowsLocalPath parent)
    {
        return session.Open(new AddressEditAdmitted(new AddressEditing(PaneSide.Left, parent)));
    }

    private static WindowsLocalPath Parent()
    {
        return (WindowsLocalPath)Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"D:\Studio")).Path;
    }

    private static DirectoryListing Listing(WindowsLocalPath parent)
    {
        return Assert.IsInstanceOfType<DirectoryListingAccepted>(
            DirectoryListing.Create(parent, [], DirectoryListingCompleteness.Complete, 0)).Listing;
    }
}
