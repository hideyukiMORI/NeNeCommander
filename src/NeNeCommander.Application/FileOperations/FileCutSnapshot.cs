using System.Collections.Generic;
using System.Collections.Immutable;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Process-local evidence for a single ordered Cut. No identity comes from clipboard bytes.</summary>
internal sealed class FileCutSnapshot
{
    private readonly ImmutableList<VerifiedEntrySnapshot> _entries;

    private FileCutSnapshot(ImmutableList<VerifiedEntrySnapshot> entries)
    {
        _entries = entries;
    }

    internal static FileCutSnapshot Empty { get; } = new([]);
    internal bool IsEmpty => _entries.IsEmpty;

    internal static FileCutSnapshot Create(IReadOnlyList<FileSystemPath> sources, IReadOnlyList<FileEntrySnapshot> observations)
    {
        if (sources.Count != observations.Count)
        {
            return Empty;
        }
        ImmutableList<VerifiedEntrySnapshot>.Builder entries = ImmutableList.CreateBuilder<VerifiedEntrySnapshot>();
        for (int index = 0; index < observations.Count; index++)
        {
            FileEntrySnapshot entry = observations[index];
            if (entry.ObjectIdentity is not FileObjectIdentity stable ||
                !FileSystemPathIdentityComparer.Instance.Equals(sources[index], entry.Path))
            {
                return Empty;
            }
            entries.Add(VerifiedEntrySnapshot.Create(entry.Path, entry.Identity, stable));
        }
        return new FileCutSnapshot(entries.ToImmutable());
    }

    internal bool Covers(IReadOnlyList<FileSystemPath> sources)
    {
        if (IsEmpty || _entries.Count != sources.Count)
        {
            return false;
        }
        for (int index = 0; index < _entries.Count; index++)
        {
            if (!FileSystemPathIdentityComparer.Instance.Equals(_entries[index].Path, sources[index]))
            {
                return false;
            }
        }
        return true;
    }

    internal bool Matches(IReadOnlyList<FileEntrySnapshot> inspected)
    {
        if (IsEmpty || _entries.Count != inspected.Count)
        {
            return false;
        }
        for (int index = 0; index < _entries.Count; index++)
        {
            // MatchesObservation permits providers without stable IDs. Cut requires that evidence on both sides.
            if (inspected[index].ObjectIdentity is null || !inspected[index].MatchesObservation(_entries[index]))
            {
                return false;
            }
        }
        return true;
    }
}
