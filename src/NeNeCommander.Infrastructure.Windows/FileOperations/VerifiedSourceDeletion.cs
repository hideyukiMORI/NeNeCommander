using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Consumes recorded source entries bottom-up; path reopening retains ADR-0069's residual race.</summary>
internal sealed class VerifiedSourceDeletion
{
    private readonly VerifiedTreeAccess _access;
    private readonly List<VerifiedCopyEntry> _entries = [];
    private readonly List<VerifiedCopyEntry> _removedEntries = [];
    private readonly TransferDirectoryPlan? _plan;
    private readonly HashSet<FileSystemPath> _deleted = new(FileSystemPathIdentityComparer.Instance);
    private readonly Dictionary<FileSystemPath, VerifiedEntrySnapshot> _expectedDirectories = new(FileSystemPathIdentityComparer.Instance);
    private readonly IReadOnlyList<VerifiedEntrySnapshot> _sourceAncestors;
    private readonly IReadOnlyList<VerifiedEntrySnapshot> _targetAncestors;

    private VerifiedSourceDeletion(VerifiedCopyReceipt receipt, VerifiedTreeAccess access)
    {
        _access = access;
        _plan = receipt.Root is VerifiedCopyEntry.VerifiedDirectory { Coverage: VerifiedDirectoryCoverage.PlannedDirectory planned }
            ? planned.Plan : null;
        Append(receipt.Root);
        OrderPlannedEntries();
        _sourceAncestors = receipt.Boundary.SourceAncestors;
        _targetAncestors = receipt.Boundary.TargetAncestors;
    }

    internal static ProviderStepOutcome Execute(FileEntrySnapshot source, VerifiedCopyReceipt receipt, VerifiedTreeAccess access)
    {
        if (!BindingMatches(source, receipt))
        {
            return ProviderStepOutcome.Create(ProviderStepCompletion.Failed(FileOperationFailureKind.Verification), ProviderStepReceipt.Empty);
        }
        try
        {
            return !ValidStructure(receipt.Root, access)
                ? ProviderStepOutcome.Create(ProviderStepCompletion.Failed(FileOperationFailureKind.Verification), ProviderStepReceipt.Empty)
                : new VerifiedSourceDeletion(receipt, access).Run(receipt.Root);
        }
        catch (OperationCanceledException)
        {
            return ProviderStepOutcome.Create(ProviderStepCompletion.Cancelled, ProviderStepReceipt.Empty);
        }
        catch (UnauthorizedAccessException exception)
        {
            return ProviderStepOutcome.Create(ProviderStepCompletion.Failed(WindowsLocalFileOperationAdapter.Normalize(exception.HResult, FileOperationFailureKind.Delete)), ProviderStepReceipt.Empty);
        }
        catch (WindowsDriveBoundaryRejectedException)
        {
            return ProviderStepOutcome.Create(ProviderStepCompletion.Failed(FileOperationFailureKind.ProviderUnavailable), ProviderStepReceipt.Empty);
        }
        catch (IOException exception)
        {
            return ProviderStepOutcome.Create(ProviderStepCompletion.Failed(WindowsLocalFileOperationAdapter.Normalize(exception.HResult, FileOperationFailureKind.Delete)), ProviderStepReceipt.Empty);
        }
    }

    private static bool BindingMatches(FileEntrySnapshot source, VerifiedCopyReceipt receipt)
    {
        return source.Identity == receipt.Source.Identity &&
            FileSystemPathIdentityComparer.Instance.Equals(source.Path, receipt.Source.Path) &&
            source.TransferTarget is FileSystemPath target &&
            FileSystemPathIdentityComparer.Instance.Equals(target, receipt.Root.Target.Path) &&
            TransferRoute.Derive(source.Path, target) is not TransferRoute.Unavailable && MatchesPlan(source, receipt.Root);
    }

    private static bool MatchesPlan(FileEntrySnapshot source, VerifiedCopyEntry root)
    {
        return source.DirectoryWork is null
            ? root is not VerifiedCopyEntry.VerifiedDirectory directory || directory.Coverage is VerifiedDirectoryCoverage.ExactDirectory
            : source.DirectoryWork is TransferDirectoryWork.ResolvedDirectory resolved &&
                root is VerifiedCopyEntry.VerifiedDirectory { Coverage: VerifiedDirectoryCoverage.PlannedDirectory planned } &&
                ReferenceEquals(resolved.Plan, planned.Plan) && ReferenceEquals(planned.Directory, resolved.Plan.Root);
    }

    private ProviderStepOutcome Run(VerifiedCopyEntry root)
    {
        try
        {
            return !ValidAncestors(root.Source.Path, _sourceAncestors) ||
                !ValidAncestors(root.Target.Path, _targetAncestors) || !VerifiedTreeEvidence.Matches(root, _access)
                ? Failure(FileOperationFailureKind.Verification) : RemoveSelectedEntries();
        }
        catch (OperationCanceledException)
        {
            return Complete(ProviderStepCompletion.Cancelled);
        }
        catch (UnauthorizedAccessException exception)
        {
            return Failure(WindowsLocalFileOperationAdapter.Normalize(exception.HResult, FileOperationFailureKind.Delete));
        }
        catch (WindowsDriveBoundaryRejectedException)
        {
            return Failure(FileOperationFailureKind.ProviderUnavailable);
        }
        catch (IOException exception)
        {
            return Failure(WindowsLocalFileOperationAdapter.Normalize(exception.HResult, FileOperationFailureKind.Delete));
        }
    }

    private ProviderStepOutcome RemoveSelectedEntries()
    {
        foreach (VerifiedCopyEntry entry in _entries)
        {
            _access.CancellationToken.ThrowIfCancellationRequested();
            if (_plan is not null && _plan.RetainsSource(_plan.Find(entry.Source.Path)!))
            {
                continue;
            }
            if (!Admit(entry))
            {
                return Failure(FileOperationFailureKind.IdentityChanged);
            }
            _access.Delete(entry.Source.Path);
            _ = _deleted.Add(entry.Source.Path);
            _removedEntries.Add(entry);
            if (!ReanchorParent(entry))
            {
                return Failure(FileOperationFailureKind.IdentityChanged);
            }
        }
        return Complete(ProviderStepCompletion.Succeeded);
    }

    private bool Admit(VerifiedCopyEntry entry)
    {
        return _access.MatchesAncestors(_sourceAncestors) && _access.MatchesAncestors(_targetAncestors) &&
            _entries.Where(candidate => !_deleted.Contains(candidate.Source.Path) &&
                candidate is VerifiedCopyEntry.VerifiedDirectory).All(AdmitDirectory) &&
            (entry is VerifiedCopyEntry.VerifiedFile file
                ? _access.Capture(file.Source.Path) == file.Source &&
                    _access.Capture(file.Target.Path) == file.Target &&
                    VerifiedTreeEvidence.MatchesFile(file, _access) &&
                    _access.Capture(file.Source.Path) == file.Source &&
                    _access.Capture(file.Target.Path) == file.Target && _access.MatchesRequirements(file)
                : AdmitDirectory(entry));
    }

    private bool AdmitDirectory(VerifiedCopyEntry entry)
    {
        return entry is VerifiedCopyEntry.VerifiedDirectory directory &&
            VerifiedTreeEvidence.CaptureDirectory(directory.Source.Path, directory.Coverage, _access) == _expectedDirectories[directory.Source.Path] &&
            VerifiedTreeEvidence.Membership(directory.Source.Path,
                VerifiedTreeEvidence.SourceMembers(directory).Where(path => !_deleted.Contains(path)), _access) &&
            directory.Coverage.RetainedSources.All(_access.MatchesRetained) && VerifiedTreeEvidence.TargetMatches(directory, _access) &&
            VerifiedTreeEvidence.CaptureDirectory(directory.Source.Path, directory.Coverage, _access) == _expectedDirectories[directory.Source.Path];
    }

    private bool ReanchorParent(VerifiedCopyEntry deleted)
    {
        VerifiedCopyEntry.VerifiedDirectory? parent = _entries.OfType<VerifiedCopyEntry.VerifiedDirectory>()
            .FirstOrDefault(directory => FileSystemPathIdentityComparer.Instance.Equals(directory.Source.Path, deleted.Source.Path.Parent));
        if (parent is null)
        {
            return true;
        }
        VerifiedEntrySnapshot before = VerifiedTreeEvidence.CaptureDirectory(parent.Source.Path, parent.Coverage, _access);
        if (before.ObjectIdentity != parent.Source.ObjectIdentity ||
            !VerifiedTreeEvidence.Membership(parent.Source.Path,
                VerifiedTreeEvidence.SourceMembers(parent).Where(path => !_deleted.Contains(path)), _access) ||
            !parent.Coverage.RetainedSources.All(_access.MatchesRetained) ||
            VerifiedTreeEvidence.CaptureDirectory(parent.Source.Path, parent.Coverage, _access) != before)
        {
            return false;
        }
        _expectedDirectories[parent.Source.Path] = before;
        return true;
    }

    private bool ValidAncestors(FileSystemPath path, IReadOnlyList<VerifiedEntrySnapshot> ancestors)
    {
        IReadOnlyList<VerifiedEntrySnapshot> current = _access.Ancestors(path);
        return current.Count == ancestors.Count && current.Select(entry => entry.Path)
            .SequenceEqual(ancestors.Select(entry => entry.Path), FileSystemPathIdentityComparer.Instance) &&
            _access.MatchesAncestors(ancestors);
    }

    private static bool ValidStructure(VerifiedCopyEntry entry, VerifiedTreeAccess access)
    {
        if (entry is not VerifiedCopyEntry.VerifiedDirectory directory)
        {
            return entry is VerifiedCopyEntry.VerifiedFile;
        }
        if (directory.Coverage is VerifiedDirectoryCoverage.PlannedDirectory)
        {
            return true;
        }
        HashSet<FileSystemPath> sources = new(FileSystemPathIdentityComparer.Instance);
        HashSet<FileSystemPath> targets = new(FileSystemPathIdentityComparer.Instance);
        return directory.Children.All(child => sources.Add(child.Source.Path) && targets.Add(child.Target.Path) &&
            FileSystemPathIdentityComparer.Instance.Equals(child.Source.Path.Parent, directory.Source.Path) &&
            FileSystemPathIdentityComparer.Instance.Equals(child.Target.Path.Parent, directory.Target.Path) &&
            FileSystemPathIdentityComparer.Instance.Equals(child.Target.Path,
                WindowsLocalTreeCopy.DeriveChild(directory.Target.Path, access.Find(child.Source.Path).Name)) &&
            ValidStructure(child, access));
    }

    private void Append(VerifiedCopyEntry root)
    {
        Stack<VerifiedCopyEntry> pending = new([root]);
        Stack<VerifiedCopyEntry> ordered = new();
        while (pending.TryPop(out VerifiedCopyEntry? entry))
        {
            ordered.Push(entry);
            if (entry is VerifiedCopyEntry.VerifiedDirectory directory)
            {
                _expectedDirectories.Add(directory.Source.Path, directory.Source);
                foreach (VerifiedCopyEntry child in directory.Children)
                {
                    pending.Push(child);
                }
            }
        }
        _entries.AddRange(ordered);
    }

    private void OrderPlannedEntries()
    {
        if (_plan is null)
        {
            return;
        }
        Dictionary<FileSystemPath, VerifiedCopyEntry> indexed = _entries.ToDictionary(entry => entry.Source.Path, FileSystemPathIdentityComparer.Instance);
        _entries.Clear();
        for (int index = _plan.Entries.Count - 1; index >= 0; index--)
        {
            if (indexed.TryGetValue(_plan.Entries[index].Source.Entry.Path, out VerifiedCopyEntry? entry))
            {
                _entries.Add(entry);
            }
        }
    }

    private ProviderStepOutcome Failure(FileOperationFailureKind failure)
    {
        return Complete(ProviderStepCompletion.Failed(failure));
    }

    private ProviderStepOutcome Complete(ProviderStepCompletion completion)
    {
        IReadOnlyList<ProviderStepEffectKind> effects = _deleted.Count != 0 &&
            (completion != ProviderStepCompletion.Succeeded || (_plan is not null && _plan.RetainsSource(_plan.Root)))
            ? [ProviderStepEffectKind.SourcePartiallyDeleted] : [];
        List<ProviderChildReceipt> children = [];
        if (_plan is not null)
        {
            foreach (VerifiedCopyEntry entry in _removedEntries)
            {
                children.Add(ProviderChildReceipt.Create(_plan.Find(entry.Source.Path)!, ProviderStepOutcome.Create(ProviderStepCompletion.Succeeded,
                    ProviderStepReceipt.Create([ProviderStepEffectKind.SourceEntryRemoved], null, []))));
            }
        }
        return ProviderStepOutcome.Create(completion, ProviderStepReceipt.Create(effects, null, [], children));
    }
}
