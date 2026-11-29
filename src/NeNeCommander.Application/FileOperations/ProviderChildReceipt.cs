using System;
using System.Linq;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Retains one planned descendant's exact source/target mapping and independent provider outcome.</summary>
public sealed record ProviderChildReceipt
{
    private ProviderChildReceipt(TransferDirectoryPlanEntry entry, ProviderStepOutcome outcome)
    {
        Entry = entry;
        Outcome = outcome;
    }

    /// <summary>Gets the exact original plan entry, including explicit retention or qualified overwrite consent.</summary>
    public TransferDirectoryPlanEntry Entry { get; }
    /// <summary>Gets the original descendant source path.</summary>
    public FileSystemPath Source => Entry.Source.Entry.Path;
    /// <summary>Gets the exact descendant target mapping.</summary>
    public FileSystemPath Target => Entry.Target;
    /// <summary>Gets the independent completion, uncertainty and preparation records.</summary>
    public ProviderStepOutcome Outcome { get; }

    /// <summary>Binds one flat descendant outcome without replacing its target or granting effects to a skipped entry.</summary>
    public static ProviderChildReceipt Create(TransferDirectoryPlanEntry entry, ProviderStepOutcome outcome)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(outcome);
        ProviderStepReceipt receipt = outcome.Receipt;
        return receipt.Children.Count != 0 || !MatchesTarget(entry, receipt.Target) ||
            !MatchesRetention(entry, outcome) || !MatchesCreation(entry, receipt)
            ? throw new ArgumentException("A child receipt must retain its one exact planned action and flat outcome.", nameof(outcome))
            : new ProviderChildReceipt(entry, outcome);
    }

    private static bool MatchesRetention(TransferDirectoryPlanEntry entry, ProviderStepOutcome outcome)
    {
        return entry is not TransferDirectoryPlanEntry.RetainedEntry ||
            (outcome.Completion == ProviderStepCompletion.Succeeded && !outcome.Receipt.HasReportedEffects && outcome.Receipt.Target is null);
    }

    private static bool MatchesCreation(TransferDirectoryPlanEntry entry, ProviderStepReceipt receipt)
    {
        return entry is TransferDirectoryPlanEntry.NewEntry ||
            (!receipt.Effects.Contains(ProviderStepEffectKind.CopyTargetCreated) && !receipt.Effects.Contains(ProviderStepEffectKind.CopyTargetCreationUncertain));
    }

    private static bool MatchesTarget(TransferDirectoryPlanEntry entry, ProviderTargetObservation? target)
    {
        return target is null || (entry is TransferDirectoryPlanEntry.OverwriteEntry overwrite &&
            overwrite.Choice.Target.OverwriteEvidence is TransferOverwriteEvidence original &&
            FileSystemPathIdentityComparer.Instance.Equals(entry.Target, target.Target.Entry.Path) &&
            target.Target.Entry.ObjectIdentity == original.Target.Observation.Entry.ObjectIdentity);
    }
}
