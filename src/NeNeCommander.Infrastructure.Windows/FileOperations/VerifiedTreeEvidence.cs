using System.Collections.Generic;
using System.IO;
using System.Linq;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Revalidates complete immutable verification evidence without recursion or replacing any original baseline.</summary>
internal static class VerifiedTreeEvidence
{
    internal static bool Matches(VerifiedCopyEntry root, VerifiedTreeAccess access)
    {
        List<VerifiedCopyEntry> entries = [root];
        for (int index = 0; index < entries.Count; index++)
        {
            VerifiedCopyEntry entry = entries[index];
            if (!MatchesIdentity(entry, access))
            {
                return false;
            }
            if (entry is VerifiedCopyEntry.VerifiedDirectory directory)
            {
                entries.AddRange(directory.Children);
            }
        }
        for (int index = entries.Count - 1; index >= 0; index--)
        {
            if (!MatchesContents(entries[index], access) || !MatchesIdentity(entries[index], access))
            {
                return false;
            }
        }
        return true;
    }

    private static bool MatchesIdentity(VerifiedCopyEntry entry, VerifiedTreeAccess access)
    {
        return entry is VerifiedCopyEntry.VerifiedDirectory { Coverage: VerifiedDirectoryCoverage.PlannedDirectory }
            ? access.CaptureDirectory(entry.Source.Path).Entry == entry.Source && access.CaptureDirectory(entry.Target.Path).Entry == entry.Target
            : access.Capture(entry.Source.Path) == entry.Source && access.Capture(entry.Target.Path) == entry.Target;
    }

    private static bool MatchesContents(VerifiedCopyEntry entry, VerifiedTreeAccess access)
    {
        return entry switch
        {
            VerifiedCopyEntry.VerifiedFile file => MatchesFile(file, access),
            VerifiedCopyEntry.VerifiedDirectory directory => Membership(directory.Source.Path, SourceMembers(directory), access) &&
                Membership(directory.Target.Path, TargetMembers(directory), access) &&
                directory.Coverage.RetainedSources.All(access.MatchesRetained) && directory.Coverage.PreservedTargets.All(access.MatchesRetained),
            _ => false,
        };
    }

    internal static bool MatchesFile(VerifiedCopyEntry.VerifiedFile file, VerifiedTreeAccess access)
    {
        return access.Find(file.Source.Path) is FileInfo && access.Find(file.Target.Path) is FileInfo &&
            VerifiedFileContent.Read(access.Resolve(file.Source.Path), access.CancellationToken) == file.Content &&
            VerifiedFileContent.Read(access.Resolve(file.Target.Path), access.CancellationToken) == file.Content && access.MatchesRequirements(file);
    }

    internal static IEnumerable<FileSystemPath> SourceMembers(VerifiedCopyEntry.VerifiedDirectory directory)
    {
        return directory.Children.Select(child => child.Source.Path).Concat(directory.Coverage.RetainedSources.Select(child => child.Entry.Path));
    }

    private static IEnumerable<FileSystemPath> TargetMembers(VerifiedCopyEntry.VerifiedDirectory directory)
    {
        return directory.Children.Select(child => child.Target.Path).Concat(directory.Coverage.PreservedTargets.Select(child => child.Entry.Path));
    }

    internal static bool Membership(FileSystemPath path, IEnumerable<FileSystemPath> expected, VerifiedTreeAccess access)
    {
        HashSet<FileSystemPath> names = new(expected, FileSystemPathIdentityComparer.Instance);
        return names.SetEquals(access.Children(path));
    }

    internal static bool TargetMatches(VerifiedCopyEntry.VerifiedDirectory directory, VerifiedTreeAccess access)
    {
        return CaptureDirectory(directory.Target.Path, directory.Coverage, access) == directory.Target &&
            Membership(directory.Target.Path, TargetMembers(directory), access) &&
            directory.Coverage.PreservedTargets.All(access.MatchesRetained) &&
            CaptureDirectory(directory.Target.Path, directory.Coverage, access) == directory.Target;
    }

    internal static VerifiedEntrySnapshot CaptureDirectory(FileSystemPath path, VerifiedDirectoryCoverage coverage, VerifiedTreeAccess access)
    {
        return coverage is VerifiedDirectoryCoverage.PlannedDirectory ? access.CaptureDirectory(path).Entry : access.Capture(path);
    }
}
