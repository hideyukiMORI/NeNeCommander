using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Application.Settings;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Lifecycle;
using NeNeCommander.Presentation.WinUI.Panes;
using Windows.System;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Checks the key-to-session handoff with the real pane work owner and no system clipboard.</summary>
[TestClass]
[TestCategory("Adversarial")]
[TestProperty("ThreatId", "ADV-014")]
public sealed class FileClipboardInputTests
{
    /// <summary>A translated character inherits only its own still-focused preview.</summary>
    [TestMethod]
    public async Task TakeFocusWhenPreviewChangesDeniesStaleOrRepeatedInputAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        await using Probe probe = new(fixture.Session);
        PanePresentation left = PaneListingTestContext.Present(fixture.Session.Current.Panes.Left);
        KeyboardInput key = Preview(VirtualKey.C);
        probe.Route.ObservePreview(key, left);
        Assert.AreSame(left, probe.Route.TakeFocus(left));
        Assert.IsNull(probe.Route.TakeFocus(left));
        probe.Route.ObservePreview(key, left);
        Assert.IsNull(probe.Route.TakeFocus(PaneListingTestContext.Present(left.SourceSnapshot)));
        Assert.IsNull(probe.Route.TakeFocus(left));
        probe.Route.ObservePreview(key, left);
        probe.Route.Reset();
        Assert.IsNull(probe.Route.TakeFocus(left));
        probe.Route.ObservePreview(key, null);
        Assert.IsNull(probe.Route.TakeFocus(left));
        foreach (KeyboardInput denied in new[]
        {
            KeyboardInput.Create(key.Key, key.Modifier, key.RepeatState, KeyboardContext.TextEntry),
            KeyboardInput.Create(key.Key, key.Modifier, KeyRepeatState.Repeated, key.Context),
            KeyboardMappingTestContext.Input(KeyboardKey.F5, key.Modifier),
            KeyboardMappingTestContext.Input(key.Key, KeyboardModifier.Other),
        })
        {
            probe.Route.ObservePreview(key, left);
            probe.Route.ObservePreview(denied, left);
            Assert.IsNull(probe.Route.TakeFocus(left));
        }
        _ = await fixture.HandleAsync(UserIntent.FocusAddress);
        probe.Route.ObservePreview(key, left);
        Assert.IsNull(probe.Route.TakeFocus(left));
    }

    /// <summary>Copy and Cut publish the focused source once. Only Cut binds a verified origin.</summary>
    [TestMethod]
    [DataRow('c', VirtualKey.C)]
    [DataRow('x', VirtualKey.X)]
    public async Task TryStartWhenPublicationAdmittedReportsExactResultAsync(char character, VirtualKey key)
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        await using Probe probe = new(fixture.Session);
        MappedFileClipboardAction action = Map(fixture, probe, character, key);
        FileSystemPath source = QueueSource(fixture);
        probe.Publication.SetResult(FileClipboardPublication.Published);
        Assert.IsTrue(probe.Start(action));
        _ = await probe.Owner.StopAsync();
        Assert.AreEqual(1, probe.Publications);
        Assert.AreEqual(0, probe.Acquisitions);
        Assert.AreEqual(source, probe.Source);
        Assert.AreSame(character == 'c' ? OperationKind.Copy : OperationKind.Move, probe.Preference);
        Assert.AreEqual(character == 'x', probe.Origin is not null);
        Assert.AreSame(FileClipboardPublication.Published, probe.ReportedPublication);
        Assert.IsNotNull(probe.Rendered);
        Assert.IsTrue(probe.Rendered.Panes.CanInteractWithPanes);
    }

    /// <summary>An invalid offer is released exactly once and never presented as a rename error.</summary>
    [TestMethod]
    public async Task TryStartWhenPasteRefusedReportsPasteOnActivePaneAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        await using Probe probe = new(fixture.Session);
        MappedFileClipboardAction action = Map(fixture, probe, 'v', VirtualKey.V);
        probe.Publication.SetResult(FileClipboardPublication.Refused);
        Assert.IsTrue(probe.Start(action));
        _ = await probe.Owner.StopAsync();
        Assert.AreEqual(1, probe.Acquisitions);
        Assert.AreEqual(0, probe.Publications);
        Assert.AreEqual(1, probe.Releases);
        Assert.IsNull(probe.ReportedPublication);
        Assert.AreEqual(@"C:\pointer", probe.Destination?.CanonicalText);
        Assert.IsNotNull(probe.Rendered);
        DualPanePresentation view = Present(probe.Rendered);
        Assert.AreSame(OperationBarTone.Failure, view.Tone);
        Assert.AreEqual("OperationStatusPasteRequestRejected", view.OperationStatus.ResourceKey);
    }

    /// <summary>Changing owners between mapping and dispatch, busy work and stop all deny admission.</summary>
    [TestMethod]
    public async Task TryStartWhenOwnerUnavailableDoesNotTouchPortAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        await using Probe probe = new(fixture.Session);
        MappedFileClipboardAction action = Map(fixture, probe, 'v', VirtualKey.V);
        _ = await fixture.HandleAsync(UserIntent.ActivateOtherPane);
        Assert.IsFalse(probe.Start(action));
        _ = await fixture.HandleAsync(UserIntent.ActivateOtherPane);
        TaskCompletionSource pending = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(probe.Owner.TryStart(_ => pending.Task));
        Assert.IsFalse(probe.Start(action));
        pending.SetResult();
        _ = await probe.Owner.StopAsync();
        Assert.IsFalse(probe.Start(action));
        Assert.AreEqual(0, probe.Acquisitions);
        Assert.AreEqual(0, probe.Publications);
        Assert.IsNull(probe.Rendered);
    }

    /// <summary>A late publication holds the window drain and preserves an uncertain outcome.</summary>
    [TestMethod]
    public async Task TryStartWhenClosingDrainsPublicationBeforeReportingAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        await using Probe probe = new(fixture.Session);
        MappedFileClipboardAction action = Map(fixture, probe, 'c', VirtualKey.C);
        _ = QueueSource(fixture);
        Assert.IsTrue(probe.Start(action));
        string pending = Present(fixture.Session.Current).OperationStatus.ResourceKey;
        Assert.IsFalse(probe.Start(action));
        Task drain = probe.Owner.StopAsync();
        Assert.IsTrue(probe.Token.IsCancellationRequested);
        Assert.IsFalse(drain.IsCompleted);
        probe.Publication.SetResult(FileClipboardPublication.Uncertain);
        await drain;
        Assert.AreEqual(1, probe.Publications);
        Assert.AreSame(OperationKind.Copy, probe.Preference);
        Assert.AreSame(FileClipboardPublication.Uncertain, probe.ReportedPublication);
        Assert.AreEqual("OperationStatusClipboardPending", pending);
    }

    private static FileSystemPath QueueSource(PanePointerTestContext fixture)
    {
        FileSystemPath source = DualPaneTestContext.ParsePath(@"C:\pointer\a");
        FileIdentity identity = Assert.IsInstanceOfType<FileIdentityAccepted>(FileIdentity.Parse("original")).Identity;
        fixture.Operations.EnqueueInspection(FileInspectionOutcome.Succeeded(FileEntrySnapshot.Create(
            source, identity, DeletionCapability.NotRequested, FileObjectIdentity.Create("original"))));
        return source;
    }

    private static DualPanePresentation Present(CommanderSnapshot snapshot)
    {
        return DualPanePresenter.Present(snapshot.Panes, TestMetadataFormats.Utc, KeyHintVisibility.Shown);
    }

    private static KeyboardInput Preview(VirtualKey key)
    {
        return KeyboardInputTranslator.TranslateKeyData((int)key, KeyRepeatState.Initial, KeyboardContext.FileList, KeyboardModifier.Control);
    }

    private static MappedFileClipboardAction Map(PanePointerTestContext fixture, Probe probe, char character, VirtualKey key)
    {
        PanePresentation left = PaneListingTestContext.Present(fixture.Session.Current.Panes.Left);
        probe.Route.ObservePreview(Preview(key), left);
        KeyboardInput input = KeyboardInputTranslator.TranslateCharacterData(character, KeyRepeatState.Initial, KeyboardContext.FileList, KeyboardModifier.Control);
        return Assert.IsInstanceOfType<MappedFileClipboardAction>(
            KeyboardMappingTestContext.CreateMapper().Map(input, fixture.Session, probe.Route.TakeFocus(left)));
    }

    private sealed class Probe : IFileClipboardPort, IFilePasteOffer, ICommanderProgressObserver
    {
        internal Probe(CommanderSession session)
        {
            Route = new FileClipboardInput(session, this, this, result => ReportedPublication = result);
        }

        internal FileClipboardInput Route { get; }
        internal AsyncWorkOwner Owner { get; } = new(_ => Assert.Fail("Unexpected clipboard failure."));
        internal TaskCompletionSource<FileClipboardPublication> Publication { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal int Acquisitions { get; private set; }
        internal int Publications { get; private set; }
        internal int Releases { get; private set; }
        internal FileSystemPath? Source { get; private set; }
        internal FileSystemPath? Destination { get; private set; }
        internal OperationKind? Preference { get; private set; }
        internal FileCutOrigin? Origin { get; private set; }
        internal FileClipboardPublication? ReportedPublication { get; private set; }
        internal CommanderSnapshot? Rendered { get; private set; }
        internal CancellationToken Token { get; private set; }
        public FileOperationRequestCreation Creation => FilePasteRequest.InvalidOffer;
        public FileCutOrigin? CutOrigin => null;

        internal bool Start(MappedFileClipboardAction action)
        {
            return Route.TryStart(action, Owner, RenderAsync);
        }

        private async Task RenderAsync(Task<CommanderSnapshot> work)
        {
            Rendered = await CommanderRenderWork.AwaitAsync(work, static () => { });
        }

        public Task<FileClipboardPublication> PublishAsync(IReadOnlyList<FileSystemPath> sources, OperationKind preference,
            CancellationToken cancellationToken, FileCutOrigin? cutOrigin = null)
        {
            Publications++;
            Assert.HasCount(1, sources);
            Source = sources[0];
            Preference = preference;
            Origin = cutOrigin;
            Token = cancellationToken;
            return Publication.Task;
        }

        public Task<IFilePasteOffer> AcquireAsync(FileSystemPath destination, CancellationToken cancellationToken)
        {
            Acquisitions++;
            Destination = destination;
            return Task.FromResult<IFilePasteOffer>(this);
        }

        public Task<PasteNotification> NotifyAsync(CancellationToken cancellationToken)
        {
            throw new AssertFailedException("A rejected offer cannot be notified.");
        }

        public ValueTask DisposeAsync()
        {
            Releases++;
            return ValueTask.CompletedTask;
        }

        public void OperationProgressed(DualPaneSnapshot snapshot)
        {
        }

        public void SettingsProgressed(SettingsSnapshot snapshot)
        {
        }
    }
}
