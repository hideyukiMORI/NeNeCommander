using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using NeNeCommander.Application.FileOperations;

namespace NeNeCommander.Presentation.WinUI.Panes;

/// <summary>Owns localized directory scope for the current merge and the separately disclosed optional all-directory set.</summary>
public sealed record ConflictMergeText
{
    private readonly ImmutableList<ConflictMergeRow> _currentRows;
    private readonly ImmutableList<ConflictMergeRow> _otherRows;

    private ConflictMergeText(ActiveConflictModal active, Func<string, string> localize)
    {
        ActionName = string.Format(CultureInfo.InvariantCulture, CompositeFormat.Parse(localize("ConflictMergeActionName")), active.ExistingTargetText);
        ScopeText = string.Format(CultureInfo.InvariantCulture, CompositeFormat.Parse(localize("ConflictMergeScope")), active.OtherMergeConflicts.Count);
        _currentRows = active.Merge is TransferDirectoryMergeEvidence merge
            ? [.. merge.Directories.Select(directory => new ConflictMergeRow(directory, localize))] : [];
        _otherRows = [.. active.OtherMergeConflicts.SelectMany(conflict =>
            (conflict.Target.MergeEvidence ?? throw new InvalidOperationException("An eligible merge must retain its evidence.")).Directories)
            .Select(directory => new ConflictMergeRow(directory, localize))];
    }

    /// <summary>Gets an accessible action name naming the current destination.</summary>
    public string ActionName { get; }
    /// <summary>Gets the number of other disclosed directory conflicts in the optional merge scope.</summary>
    public string ScopeText { get; }
    /// <summary>Gets the complete current recursive binding, including its root.</summary>
    public IReadOnlyList<ConflictMergeRow> CurrentRows => _currentRows;
    /// <summary>Gets every recursive binding from the other original eligible conflicts.</summary>
    public IReadOnlyList<ConflictMergeRow> OtherRows => _otherRows;

    /// <summary>Snapshots display text without changing operation ownership, decisions or native focus.</summary>
    public static ConflictMergeText Create(ActiveConflictModal active, Func<string, string> localize)
    {
        ArgumentNullException.ThrowIfNull(active);
        ArgumentNullException.ThrowIfNull(localize);
        return new ConflictMergeText(active, localize);
    }
}
