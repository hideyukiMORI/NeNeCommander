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

    /// <summary>A displaced preview cannot qualify a later Cut, even after list focus returns.</summary>
    [TestMethod]
    public async Task MapCharacterWhenFocusLeavesAndReturnsRequiresFreshPreviewAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        await using Probe probe = new(fixture.Session);
        PanePresentation left = PaneListingTestContext.Present(fixture.Session.Current.Panes.Left);
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        KeyboardInput cut = KeyboardInputTranslator.TranslateCharacterData('x', KeyRepeatState.Initial,
            KeyboardContext.FileList, KeyboardModifier.Control);

        probe.Route.ObservePreview(Preview(VirtualKey.X), left);
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(probe.Route.MapCharacter(mapper, cut, null));
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(probe.Route.MapCharacter(mapper, cut, left));
        probe.Route.ObservePreview(Preview(VirtualKey.X), left);
        _ = Assert.IsInstanceOfType<MappedFileClipboardAction>(probe.Route.MapCharacter(mapper, cut, left));
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(probe.Route.MapCharacter(mapper, cut, left));
        Assert.AreEqual(0, probe.PortRequests);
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
        Assert.AreEqual(1, probe.PortRequests);
        Assert.AreEqual(source, probe.Source);
        Assert.AreSame(character == 'c' ? OperationKind.Copy : OperationKind.Move, probe.Preference);
        Assert.AreEqual(character == 'x', probe.Origin is not null);
        Assert.AreEqual(character == 'c' ? "OperationStatusClipboardCopyPublished" : "OperationStatusClipboardCutPublished",
            probe.DisplayedStatus?.ResourceKey);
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
        Assert.AreEqual(1, probe.PortRequests);
        Assert.IsNull(probe.ReportedPublication);
        Assert.AreSame(OperationStatus.PasteRequestRejected, probe.DisplayedStatus);
        Assert.AreEqual(@"C:\pointer", probe.Destination?.CanonicalText);
        Assert.IsNotNull(probe.Rendered);
        DualPanePresentation view = Present(probe.Rendered);
        Assert.AreSame(OperationBarTone.Failure, view.Tone);
        Assert.AreEqual("OperationStatusPasteRequestRejected", view.OperationStatus.ResourceKey);
    }

    /// <summary>Clipboard access failure stays distinct from malformed data in every shipped language.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public async Task TryStartWhenClipboardCannotOpenReportsAccessFailureOnceAsync(string locale)
    {
        await AssertPasteFailureAsync(locale, FilePasteRequest.ClipboardOpenFailed, OperationStatus.ClipboardOpenFailed,
            "OperationStatusClipboardOpenFailed");
    }

    /// <summary>A changed sequence stops Paste with its own localized status and no publication.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public async Task TryStartWhenClipboardChangesReportsChangeOnceAsync(string locale)
    {
        await AssertPasteFailureAsync(locale, FilePasteRequest.ClipboardChanged, OperationStatus.ClipboardChanged,
            "OperationStatusClipboardChanged");
    }

    private static async Task AssertPasteFailureAsync(string locale, FileOperationRequestRejected refusal,
        OperationStatus expected, string resourceKey)
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        await using Probe probe = new(fixture.Session) { Creation = refusal };
        MappedFileClipboardAction action = Map(fixture, probe, 'v', VirtualKey.V);
        Assert.IsTrue(probe.Start(action));
        _ = await probe.Owner.StopAsync();

        Assert.AreEqual(1, probe.Acquisitions);
        Assert.AreEqual(1, probe.Releases);
        Assert.AreEqual(0, probe.Publications);
        Assert.IsNotNull(probe.Rendered);
        DualPanePresentation view = Present(probe.Rendered);
        Assert.AreSame(OperationBarTone.Failure, view.Tone);
        Assert.AreSame(expected, probe.DisplayedStatus);
        Assert.AreEqual(resourceKey, view.OperationStatus.ResourceKey);
        PresentationResourceCatalog catalog = new(locale);
        Assert.AreNotEqual(catalog.Get(OperationStatus.ClipboardOpenFailed.ResourceKey), catalog.Get(OperationStatus.ClipboardChanged.ResourceKey));
        string message = catalog.Get(view.OperationStatus.ResourceKey);
        Assert.IsFalse(string.IsNullOrWhiteSpace(message));
        Assert.AreNotEqual(catalog.Get(OperationStatus.PasteRequestRejected.ResourceKey), message);
        Assert.AreNotEqual(catalog.Get(OperationStatus.ClipboardPending.ResourceKey), message);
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
        Assert.AreEqual(0, probe.PortRequests);
    }

    /// <summary>Only the owner starting the paste can cancel the pending file-list prefix.</summary>
    [TestMethod]
    public async Task TryStartWhenPasteCompetesWithPaneWorkPreservesChordUntilAdmissionAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        await using Probe probe = new(fixture.Session);
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        KeyboardInput prefix = KeyboardMappingTestContext.Input(KeyboardKey.LowerG);
        TaskCompletionSource pending = new(TaskCreationOptions.RunContinuationsAsynchronously);
        Assert.IsTrue(probe.Owner.TryStart(_ => pending.Task));
        _ = Assert.IsInstanceOfType<KeyboardAwaitingChord>(mapper.Map(prefix));

        Assert.IsFalse(probe.Start(MapPaste()));
        Assert.AreEqual(0, probe.Acquisitions);
        KeyboardMappingTestContext.AssertMaps(mapper, prefix, UserIntent.FocusFirst);
        pending.SetResult();
        _ = await probe.Owner.StopAsync();

        await using Probe available = new(fixture.Session);
        _ = Assert.IsInstanceOfType<KeyboardAwaitingChord>(mapper.Map(prefix));
        Assert.IsTrue(available.Start(MapPaste()));
        _ = await available.Owner.StopAsync();
        Assert.AreEqual(1, available.Acquisitions);
        _ = Assert.IsInstanceOfType<KeyboardAwaitingChord>(mapper.Map(prefix));

        MappedFileClipboardAction MapPaste()
        {
            PanePresentation left = PaneListingTestContext.Present(fixture.Session.Current.Panes.Left);
            KeyboardInput paste = KeyboardInputTranslator.TranslateCharacterData('v', KeyRepeatState.Initial,
                KeyboardContext.FileList, KeyboardModifier.Control);
            return Assert.IsInstanceOfType<MappedFileClipboardAction>(mapper.Map(paste, fixture.Session, left));
        }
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
        Assert.IsFalse(probe.Start(action));
        Task drain = probe.Owner.StopAsync();
        Assert.IsTrue(probe.Token.IsCancellationRequested);
        Assert.IsFalse(drain.IsCompleted);
        probe.Publication.SetResult(FileClipboardPublication.Uncertain);
        await drain;
        Assert.AreEqual(1, probe.Publications);
        Assert.AreSame(OperationKind.Copy, probe.Preference);
        Assert.AreEqual("OperationStatusClipboardUncertain", probe.DisplayedStatus?.ResourceKey);
        Assert.AreEqual("OperationStatusClipboardPending", probe.InitialStatus?.ResourceKey);
        Assert.IsNotNull(probe.Rendered);
        Assert.IsTrue(probe.Rendered.Panes.CanInteractWithPanes);
    }

    /// <summary>Escape while confirming a Cut must never tell the user it can be pasted.</summary>
    [TestMethod]
    public async Task TryStartWhenCutConfirmationIsLateReportsLostCutAsync()
    {
        using PanePointerTestContext fixture = new();
        await fixture.LoadAsync();
        await using Probe probe = new(fixture.Session);
        MappedFileClipboardAction action = Map(fixture, probe, 'x', VirtualKey.X);
        _ = QueueSource(fixture);
        Assert.IsTrue(probe.Start(action));
        _ = await fixture.HandleAsync(UserIntent.Escape);
        Assert.IsTrue(probe.Token.IsCancellationRequested);
        probe.Publication.SetResult(FileClipboardPublication.Published);
        _ = await probe.Owner.StopAsync();

        Assert.AreEqual("OperationStatusClipboardCutNotRetained", probe.DisplayedStatus?.ResourceKey);
        Assert.AreEqual(1, probe.Publications);
        Assert.AreEqual(0, probe.Acquisitions);
    }

    /// <summary>Each locale distinguishes confirmation, cancellation, refusal, replacement and uncertainty.</summary>
    [TestMethod]
    [DataRow("en-US")]
    [DataRow("ja-JP")]
    [DataRow("zh-Hans")]
    public void ForPublicationWhenReadingLocaleDistinguishesPublicationOutcomes(string locale)
    {
        PresentationResourceCatalog catalog = new(locale);
        HashSet<string> messages = [];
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
            probe.Route.MapCharacter(KeyboardMappingTestContext.CreateMapper(), input, left));
    }

    private sealed class Probe : IFileClipboardPort, IFilePasteOffer, ICommanderProgressObserver
    {
        private readonly CommanderSession _session;

        internal Probe(CommanderSession session)
        {
            _session = session;
            Route = new FileClipboardInput(session, GetPort, this, result => DisplayedStatus = ReportedPublication = result);
        }

        private Probe GetPort()
        {
            PortRequests++;
            return this;
        }

        internal int PortRequests { get; private set; }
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
        internal OperationStatus? ReportedPublication { get; private set; }
        internal OperationStatus? DisplayedStatus { get; private set; }
        internal OperationStatus? InitialStatus { get; private set; }
        internal CommanderSnapshot? Rendered { get; private set; }
        internal CancellationToken Token { get; private set; }
        public FileOperationRequestCreation Creation { get; init; } = FilePasteRequest.InvalidOffer;
        public FileCutOrigin? CutOrigin => null;

        internal bool Start(MappedFileClipboardAction action)
        {
            return Route.TryStart(action, Owner, RenderAsync);
        }

        private async Task RenderAsync(Task<CommanderSnapshot> work)
        {
            InitialStatus = Present(_session.Current).OperationStatus;
            Rendered = await work;
            DisplayedStatus = Present(Rendered).OperationStatus;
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
