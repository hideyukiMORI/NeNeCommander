using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Presentation.WinUI.Panes;

/// <summary>Projects exact child creation, removal and skip observations without duplicating overwrite facts.</summary>
internal sealed class TransferDirectoryResultFacts
{
    private readonly TransferResultDetail _detail;
    private readonly Func<string, string> _localize;
    private readonly HashSet<FileSystemPath> _sourceRows;
    private readonly HashSet<FileSystemPath> _createdTargets = new(FileSystemPathIdentityComparer.Instance);
    private readonly HashSet<FileSystemPath> _uncertainTargets = new(FileSystemPathIdentityComparer.Instance);
    private readonly List<string> _rows = [];

    private TransferDirectoryResultFacts(TransferResultDetail detail, IEnumerable<FileSystemPath> displayedSources, Func<string, string> localize)
    {
        _detail = detail;
        _localize = localize;
        _sourceRows = new HashSet<FileSystemPath>(displayedSources, FileSystemPathIdentityComparer.Instance);
    }

    internal static IReadOnlyList<string> Compose(TransferResultDetail detail, IEnumerable<FileSystemPath> displayedSources, Func<string, string> localize)
    {
        TransferDirectoryResultFacts projection = new(detail, displayedSources, localize);
        foreach (OperationProviderStep step in detail.ProviderSteps)
        {
            foreach (ProviderChildReceipt child in step.Receipt.Children)
            {
                projection.AddChild(child);
            }
        }
        foreach (FileSystemPath skipped in detail.Outcome.NotTransferred)
        {
            projection._rows.Add(projection.Format("TransferSkippedEntry", skipped));
        }
        ImmutableList<string> result = [.. projection._rows];
        return result;
    }

    private void AddChild(ProviderChildReceipt child)
    {
        IReadOnlyList<ProviderStepEffectKind> effects = child.Outcome.Receipt.Effects;
        if (effects.Contains(ProviderStepEffectKind.CopyTargetCreationUncertain) && _uncertainTargets.Add(child.Target))
        {
            _rows.Add(Format("TransferChildCreationUncertain", child.Target));
        }
        if (effects.Contains(ProviderStepEffectKind.CopyTargetCreated) && _createdTargets.Add(child.Target))
        {
            _rows.Add(Format(_detail.HasVerifiedEntry(child.Source) ? "TransferChildVerified" : "TransferChildCreated", child.Target));
        }
        if ((effects.Contains(ProviderStepEffectKind.CopyTargetCreationUncertain) || effects.Contains(ProviderStepEffectKind.CopyTargetCreated) ||
            effects.Contains(ProviderStepEffectKind.SourceEntryRemoved)) && _sourceRows.Add(child.Source))
        {
            _rows.Add(Format(TransferResultFacts.SourceKey(_detail, child.Source), child.Source));
        }
    }

    private string Format(string key, FileSystemPath path)
    {
        return string.Format(CultureInfo.InvariantCulture, CompositeFormat.Parse(_localize(key)), path.CanonicalText);
    }
}
