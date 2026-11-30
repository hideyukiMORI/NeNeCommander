using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Presentation.WinUI.Panes;

/// <summary>Discloses one exact directory binding and its directly observed destination-only entries.</summary>
public sealed record ConflictMergeRow
{
    private readonly ImmutableList<string> _retainedTargets;

    internal ConflictMergeRow(TransferMergeDirectory directory, Func<string, string> localize)
    {
        SourceText = Format(localize("ConflictMergeSource"), directory.Source.Entry.Path.CanonicalText);
        TargetText = Format(localize("ConflictMergeTarget"), directory.Target.Entry.Path.CanonicalText);
        HashSet<FileSystemPath> mapped = new(directory.Source.Children.Select(directory.TargetOf)
            .OfType<PathParseSuccess>().Select(target => target.Path), FileSystemPathIdentityComparer.Instance);
        _retainedTargets = [.. directory.Target.Children.Where(child => !mapped.Contains(child.Entry.Path))
            .Select(child => Format(localize("ConflictMergeRetainedTarget"), child.Entry.Path.CanonicalText))];
    }

    /// <summary>Gets the original source directory path.</summary>
    public string SourceText { get; }
    /// <summary>Gets the original existing destination directory path.</summary>
    public string TargetText { get; }
    /// <summary>Gets complete paths of destination-only direct entries; their descendants are not claimed to have been scanned.</summary>
    public IReadOnlyList<string> RetainedTargets => _retainedTargets;

    private static string Format(string template, string path)
    {
        return string.Format(CultureInfo.InvariantCulture, CompositeFormat.Parse(template), path);
    }
}
