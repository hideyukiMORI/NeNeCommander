using System;

namespace NeNeCommander.Application.Sessions;

/// <summary>Carries the sole transient scope owners through explicit composition.</summary>
public sealed record TransientScopeOwners
{
    private readonly PaneScopeOwners _panes;

    /// <summary>Receives pane scopes and each complete application-scope owner.</summary>
    public TransientScopeOwners(
        PaneScopeOwners panes,
        SelectionSession selection,
        WindowAdjustmentSession windowAdjustment,
        KeyboardHelpSession keyboardHelp)
    {
        ArgumentNullException.ThrowIfNull(panes);
        ArgumentNullException.ThrowIfNull(selection);
        ArgumentNullException.ThrowIfNull(windowAdjustment);
        ArgumentNullException.ThrowIfNull(keyboardHelp);
        _panes = panes;
        Selection = selection;
        WindowAdjustment = windowAdjustment;
        KeyboardHelp = keyboardHelp;
    }

    internal bool OwnsInput =>
        AddressEditor.Current is not AddressEditorClosed ||
        Selection.Current is not SelectionClosed ||
        WindowAdjustment.Current is WindowAdjustmentOpen ||
        KeyboardHelp.Current is KeyboardHelpOpen ||
        Locations.Current is not LocationsClosed ||
        NameFilter.Current is not PaneFilterClosed;

    /// <summary>Captures exactly one current state from each composed owner.</summary>
    internal TransientScopeSnapshot Capture()
    {
        return new TransientScopeSnapshot(_panes.Capture(), Selection.Current,
            WindowAdjustment.Current, KeyboardHelp.Current);
    }

    /// <summary>Gets the sole AddressEditor scope owner.</summary>
    public AddressEditorSession AddressEditor => _panes.AddressEditor;

    /// <summary>Gets the sole Selection scope owner.</summary>
    public SelectionSession Selection { get; }

    /// <summary>Gets the sole WindowAdjustment scope owner.</summary>
    public WindowAdjustmentSession WindowAdjustment { get; }

    /// <summary>Gets the sole Locations scope owner.</summary>
    public LocationsSession Locations => _panes.Locations;

    /// <summary>Gets the sole KeyboardHelp scope owner.</summary>
    public KeyboardHelpSession KeyboardHelp { get; }

    /// <summary>Gets the sole NameFilter scope owner.</summary>
    public PaneFilterSession NameFilter => _panes.NameFilter;
}
