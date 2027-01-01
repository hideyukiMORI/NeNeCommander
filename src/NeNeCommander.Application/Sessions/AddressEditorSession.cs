using System;
using System.Threading;
using System.Threading.Tasks;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.Drives;
using NeNeCommander.Application.Input;
using NeNeCommander.Application.Panes;
using NeNeCommander.Application.Wsl;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Sessions;

/// <summary>
/// Owns the address editor transient scope: its closed state under one lock, its admission rule,
/// and the expected-state validation of one submission. It knows no other owner, holds no freeze
/// predicate, performs no pane effect, and navigates nothing.
/// </summary>
public sealed class AddressEditorSession
{
    private readonly Lock _sync = new();
    private readonly IDirectoryReadPort? _reader;
    private readonly IDriveCatalog? _drives;
    private readonly IWslDistributionCatalog? _distributions;

    internal IWslDistributionCatalog? Running { get; }

    /// <summary>Creates an editor for hosts with only snapshot suggestions.</summary>
    public AddressEditorSession()
    {
    }

    /// <summary>Uses separate snapshots for registered and currently running distributions.</summary>
    public AddressEditorSession(IDirectoryReadPort reader, IDriveCatalog drives,
        IWslDistributionCatalog distributions, IWslDistributionCatalog running)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(drives);
        ArgumentNullException.ThrowIfNull(distributions);
        ArgumentNullException.ThrowIfNull(running);
        _reader = reader;
        _drives = drives;
        Running = running;
        _distributions = distributions;
    }

    internal async Task<LocationsState> RootsAsync(AddressEditorState expected, CancellationToken token)
    {
        if (_drives is null || _distributions is null || expected is AddressEditorClosed ||
            !ReferenceEquals(Current, expected) || token.IsCancellationRequested)
        {
            return LocationsState.Closed;
        }
        LocationsState roots = await LocationsSession.DiscoverAsync(
            CapturedSide(expected), _drives, _distributions, token).ConfigureAwait(false);
        return ReferenceEquals(Current, expected) && !token.IsCancellationRequested ? roots : LocationsState.Closed;
    }

    internal static PaneSide? RequestedSide(UserIntent intent, PaneSide active)
    {
        return intent == UserIntent.FocusAddress ? active : (intent as AddressFocusSubmission)?.Side;
    }

    internal async Task<DirectoryListing?> ObserveAsync(AddressEditorState expected, FileSystemPath parent, CancellationToken token)
    {
        ArgumentNullException.ThrowIfNull(expected);
        ArgumentNullException.ThrowIfNull(parent);
        if (parent is not (WindowsLocalPath or WslPath) || _reader is null || expected is AddressEditorClosed || !ReferenceEquals(expected, Current) || token.IsCancellationRequested)
        {
            return null;
        }
        DirectoryReadOutcome result = await _reader.ReadAsync(new AddressDirectoryRequest(parent), token).ConfigureAwait(false);
        return result is DirectoryReadSucceeded success && !token.IsCancellationRequested &&
            ReferenceEquals(expected, Current) && FileSystemPathIdentityComparer.Instance.Equals(parent, success.Listing.Location)
                ? success.Listing : null;
    }

    private AddressEditorState _state = AddressEditorState.Closed;

    /// <summary>Gets the current immutable address editor state.</summary>
    public AddressEditorState Current
    {
        get
        {
            lock (_sync)
            {
                return _state;
            }
        }
    }

    /// <summary>Decides whether one requested pane may begin editing, without changing state.</summary>
    /// <param name="panes">Pane snapshot read before any activation effect.</param>
    /// <param name="side">Pane side whose address was requested.</param>
    /// <param name="ownership">Input ownership the session derived for this scope.</param>
    /// <returns>The captured editor to open after activation, or a refusal.</returns>
    public AddressEditAdmission Admit(DualPaneSnapshot panes, PaneSide side, InteractionOwnership ownership)
    {
        ArgumentNullException.ThrowIfNull(panes);
        ArgumentNullException.ThrowIfNull(side);
        ArgumentNullException.ThrowIfNull(ownership);
        lock (_sync)
        {
            return EditingSide(_state) == side || ownership == InteractionOwnership.AnotherScopeOwnsInput
                ? AddressEditAdmission.Refused
                : Capture(panes, side);
        }
    }

    private static AddressEditAdmission Capture(DualPaneSnapshot panes, PaneSide side)
    {
        return panes.Of(side).Content is PaneContentListed listed
            ? new AddressEditAdmitted(new AddressEditing(side, listed.Listing.Location))
            : AddressEditAdmission.Refused;
    }

    /// <summary>Opens the admitted editor, which the session captured before activating its pane.</summary>
    /// <param name="admitted">Admission returned by this owner for the requested side.</param>
    /// <returns>The state current after this scope opened.</returns>
    public AddressEditorState Open(AddressEditAdmitted admitted)
    {
        ArgumentNullException.ThrowIfNull(admitted);
        lock (_sync)
        {
            _state = admitted.Editor;
            return _state;
        }
    }

    /// <summary>Validates one expected-state-qualified address intent against the current state.</summary>
    /// <param name="intent">Intent offered while this scope owns precedence.</param>
    /// <param name="ownership">Input ownership the session derived for this scope.</param>
    /// <returns>The parsed target the session must navigate, or nothing to navigate.</returns>
    public AddressEditorValidation Validate(UserIntent intent, InteractionOwnership ownership)
    {
        ArgumentNullException.ThrowIfNull(intent);
        ArgumentNullException.ThrowIfNull(ownership);
        lock (_sync)
        {
            if (_state is AddressEditorClosed)
            {
                return AddressEditorValidation.NothingToNavigate;
            }
            if (intent == UserIntent.Escape)
            {
                _state = AddressEditorState.CloseFocusing(CapturedSide(_state));
                return AddressEditorValidation.NothingToNavigate;
            }
            if (intent is AddressCancellation cancellation)
            {
                Cancel(cancellation.ExpectedState);
                return AddressEditorValidation.NothingToNavigate;
            }
            return intent is AddressSubmission submission
                ? Submit(submission, ownership)
                : AddressEditorValidation.NothingToNavigate;
        }
    }

    private void Cancel(AddressEditorState expected)
    {
        if (ReferenceEquals(_state, expected))
        {
            _state = AddressEditorState.CloseFocusing(CapturedSide(_state));
        }
    }

    private AddressEditorValidation Submit(AddressSubmission submission, InteractionOwnership ownership)
    {
        if (!ReferenceEquals(_state, submission.ExpectedState) ||
            ownership == InteractionOwnership.AnotherScopeOwnsInput)
        {
            return AddressEditorValidation.NothingToNavigate;
        }
        PaneSide side = CapturedSide(_state);
        FileSystemPath original = CapturedLocation(_state);
        PathParseOutcome outcome = FileSystemPath.Parse(submission.RawText);
        if (outcome is PathParseFailure failure)
        {
            _state = new AddressInputRejected(side, original, submission.RawText, failure.Kind);
            return AddressEditorValidation.NothingToNavigate;
        }
        _state = AddressEditorState.CloseFocusing(side);
        return new AddressTargetAccepted(side, ((PathParseSuccess)outcome).Path);
    }

    private static PaneSide? EditingSide(AddressEditorState state)
    {
        return state switch
        {
            AddressEditing editing => editing.Side,
            AddressInputRejected rejected => rejected.Side,
            _ => null,
        };
    }

    private static PaneSide CapturedSide(AddressEditorState state)
    {
        return state is AddressEditing editing ? editing.Side : ((AddressInputRejected)state).Side;
    }

    private static FileSystemPath CapturedLocation(AddressEditorState state)
    {
        return state is AddressEditing editing
            ? editing.OriginalLocation
            : ((AddressInputRejected)state).OriginalLocation;
    }
}
