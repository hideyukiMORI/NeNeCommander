using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Records one exactly compared file or directory and its immutable descendant evidence.</summary>
public abstract record VerifiedCopyEntry
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    private protected VerifiedCopyEntry(VerifiedEntrySnapshot source, VerifiedEntrySnapshot target)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(target);
        Source = source;
        Target = target;
    }

    /// <summary>Gets the observed source entry.</summary>
    public VerifiedEntrySnapshot Source { get; }
    /// <summary>Gets the observed matching target entry.</summary>
    public VerifiedEntrySnapshot Target { get; }

    /// <summary>Creates file evidence after exact streamed comparison.</summary>
    public static VerifiedCopyEntry File(VerifiedEntrySnapshot source, VerifiedEntrySnapshot target,
        FileContentHash content, FileVerificationRequirements requirements)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(requirements);
        return new VerifiedFile(source, target, content, requirements);
    }

    /// <summary>Creates directory evidence with an owned immutable child list.</summary>
    public static VerifiedCopyEntry Directory(VerifiedEntrySnapshot source, VerifiedEntrySnapshot target,
        IReadOnlyList<VerifiedCopyEntry> children, VerifiedDirectoryCoverage? coverage = null)
    {
        ArgumentNullException.ThrowIfNull(children);
        ImmutableList<VerifiedCopyEntry> snapshot = [.. children];
        foreach (VerifiedCopyEntry child in snapshot)
        {
            ArgumentNullException.ThrowIfNull(child);
        }
        VerifiedDirectoryCoverage selected = coverage ?? VerifiedDirectoryCoverage.ExactCopy;
        if (selected is VerifiedDirectoryCoverage.PlannedDirectory planned)
        {
            VerifiedDirectoryPlanValidation.Validate(source, target, snapshot, planned);
        }
        else if (snapshot.OfType<VerifiedDirectory>().Any(child => child.Coverage is not VerifiedDirectoryCoverage.ExactDirectory))
        {
            throw new ArgumentException("An ordinary exact-copy directory cannot contain qualified subset coverage.", nameof(children));
        }
        return new VerifiedDirectory(source, target, snapshot, selected);
    }

    /// <summary>Represents a file and its SHA-256 evidence.</summary>
    public sealed record VerifiedFile : VerifiedCopyEntry
    {
        private protected override void RestrictDerivation()
        {
        }

        internal VerifiedFile(VerifiedEntrySnapshot source, VerifiedEntrySnapshot target,
            FileContentHash content, FileVerificationRequirements requirements)
            : base(source, target)
        {
            Content = content;
            Requirements = requirements;
        }

        /// <summary>Gets the content evidence agreed by both streams.</summary>
        public FileContentHash Content { get; }

        /// <summary>Gets the required observations carried through verification and source deletion.</summary>
        public FileVerificationRequirements Requirements { get; }
    }

    /// <summary>Represents a directory's complete directly verified entry set.</summary>
    public sealed record VerifiedDirectory : VerifiedCopyEntry
    {
        private protected override void RestrictDerivation()
        {
        }

        internal VerifiedDirectory(VerifiedEntrySnapshot source, VerifiedEntrySnapshot target,
            ImmutableList<VerifiedCopyEntry> children, VerifiedDirectoryCoverage coverage)
            : base(source, target)
        {
            Children = children;
            Coverage = coverage;
        }

        /// <summary>Gets the exact verified children.</summary>
        public IReadOnlyList<VerifiedCopyEntry> Children { get; }

        /// <summary>Gets exact-copy coverage or the complete admitted mapping and explicitly retained memberships.</summary>
        public VerifiedDirectoryCoverage Coverage { get; }
    }
}
