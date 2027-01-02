using System;
using System.Collections.Generic;
using System.Linq;
using NeNeCommander.Application.Sessions;
using NeNeCommander.Presentation.WinUI.Locations;

namespace NeNeCommander.Presentation.WinUI.Panes;

/// <summary>Uses the Locations picker's ordered rows, initial focus and section diagnostics.</summary>
internal sealed class AddressRoots
{
    internal AddressRoots(LocationsOpen open, Func<string, string> localize)
    {
        LocationsPresentation picker = LocationsPresenter.Present(open, localize);
        Rows = picker.Rows.Select(row => new AddressCandidate(row.Item.Location, row.NameText)
        {
            Detail = row.DetailText,
        }).ToArray();
        Selected = Array.IndexOf<LocationRow?>([.. picker.Rows], picker.FocusRow);
        Notice = string.Join("  ", new[] { picker.Texts.Drives, picker.Texts.WslRoots }
            .Where(text => text.Length > 0));
    }

    internal IReadOnlyList<AddressCandidate> Rows { get; }
    internal int Selected { get; }
    internal string Notice { get; }
}
