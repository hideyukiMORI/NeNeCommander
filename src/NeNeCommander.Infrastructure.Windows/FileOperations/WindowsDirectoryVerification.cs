using System.Collections.Generic;
using System.IO;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Builds the existing verified tree from every exact original planned mapping without recursive traversal or subset tolerance.</summary>
internal sealed class WindowsDirectoryVerification
{
    private readonly TransferDirectoryPlan _plan;
    private readonly VerifiedTreeAccess _access;
    private readonly Dictionary<FileSystemPath, VerifiedCopyEntry> _verified = new(FileSystemPathIdentityComparer.Instance);

    private WindowsDirectoryVerification(TransferDirectoryPlan plan, VerifiedTreeAccess access)
    {
        _plan = plan;
        _access = access;
    }

    internal static VerifiedCopyEntry Execute(TransferDirectoryPlan plan, VerifiedTreeAccess access)
    {
        access.RequireOriginalTree(plan.Source);
        return new WindowsDirectoryVerification(plan, access).Verify();
    }

    private VerifiedCopyEntry Verify()
    {
        for (int index = _plan.Entries.Count - 1; index >= 0; index--)
        {
            _access.CancellationToken.ThrowIfCancellationRequested();
            TransferDirectoryPlanEntry node = _plan.Entries[index];
            if (node is TransferDirectoryPlanEntry.RetainedEntry)
            {
                continue;
            }
            VerifiedCopyEntry entry = node.Source.Kind == DirectoryEntryKind.Directory ? VerifyDirectory(node)
                : WindowsLocalTreeCopy.VerifyEntry(node.Source.Entry.Path, node.Target, _access,
                    node is TransferDirectoryPlanEntry.OverwriteEntry ? FileVerificationRequirements.OverwriteContents : FileVerificationRequirements.DefaultStream);
            WindowsTransferDirectoryObservation.RequireEntry(node.Source.Entry, entry.Source);
            _verified.Add(node.Source.Entry.Path, entry);
        }
        _access.RequireOriginalTree(_plan.Source);
        return _verified[_plan.Root.Source.Entry.Path];
    }

    private VerifiedCopyEntry VerifyDirectory(TransferDirectoryPlanEntry node)
    {
        TransferDirectorySnapshot original = _plan.Source.FindDirectory(node.Source.Entry.Path) ?? throw new IOException("The original directory is absent.");
        TransferDirectorySnapshot source = _access.CaptureDirectory(node.Source.Entry.Path);
        WindowsTransferDirectoryObservation.RequireMatch(original, source);
        TransferDirectorySnapshot target = _access.CaptureDirectory(node.Target);
        if (node is TransferDirectoryPlanEntry.MergedEntry merged && target.Entry.ObjectIdentity != merged.Binding.Target.Entry.ObjectIdentity)
        {
            throw new IOException("The admitted merge target directory was replaced.");
        }
        List<VerifiedCopyEntry> children = [];
        foreach (TransferDirectoryEntry child in source.Children)
        {
            if (_verified.TryGetValue(child.Entry.Path, out VerifiedCopyEntry? selected))
            {
                children.Add(selected);
            }
        }
        VerifiedDirectoryCoverage coverage = VerifiedDirectoryCoverage.FromPlan(_plan, node);
        RequireTargetMembership(target, children, coverage.PreservedTargets);
        VerifiedCopyEntry result = VerifiedCopyEntry.Directory(source.Entry, target.Entry, children, coverage);
        WindowsTransferDirectoryObservation.RequireMatch(source, _access.CaptureDirectory(source.Entry.Path));
        WindowsTransferDirectoryObservation.RequireMatch(target, _access.CaptureDirectory(target.Entry.Path));
        return result;
    }

    private static void RequireTargetMembership(TransferDirectorySnapshot actual,
        IReadOnlyList<VerifiedCopyEntry> selected, IReadOnlyList<TransferDirectoryEntry> preserved)
    {
        List<TransferDirectoryEntry> expected = [.. preserved];
        foreach (VerifiedCopyEntry child in selected)
        {
            expected.Add(TransferDirectoryEntry.Create(child.Target,
                child is VerifiedCopyEntry.VerifiedFile ? DirectoryEntryKind.File : DirectoryEntryKind.Directory));
        }
        WindowsTransferDirectoryObservation.RequireMatch(TransferDirectorySnapshot.Create(actual.Entry, expected), actual);
    }
}
