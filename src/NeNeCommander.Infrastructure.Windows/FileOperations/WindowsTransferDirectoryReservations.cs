using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Threading;
using NeNeCommander.Application.Directories;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.FileOperations;

/// <summary>Reserves all original ordinary targets before selecting deterministic same-parent alternates.</summary>
internal sealed class WindowsTransferDirectoryReservations
{
    private readonly HashSet<FileSystemPath> _paths = new(FileSystemPathIdentityComparer.Instance);

    internal void ReserveChildren(TransferDirectorySnapshot source, TransferDirectoryPlanEntry parent)
    {
        foreach (TransferDirectoryEntry child in source.Children)
        {
            _ = _paths.Add(TargetOf(parent, child));
        }
        if (parent is TransferDirectoryPlanEntry.MergedEntry merged)
        {
            foreach (TransferDirectoryEntry child in merged.Binding.Target.Children)
            {
                _ = _paths.Add(child.Entry.Path);
            }
        }
    }

    internal bool ReserveAlternate(FileSystemPath candidate)
    {
        return !WindowsLocalTransferDestination.Exists(candidate.CanonicalText) && _paths.Add(candidate);
    }

    internal FileSystemPath Allocate(TransferDirectoryEntry source, FileSystemPath target, CancellationToken cancellationToken)
    {
        string name = System.IO.Path.GetFileName(target.CanonicalText);
        string extension = source.Kind == DirectoryEntryKind.File ? System.IO.Path.GetExtension(name) : string.Empty;
        string stem = name[..(name.Length - extension.Length)];
        FileSystemPath parent = target.Parent ?? throw new IOException("A conflict candidate requires its exact parent.");
        for (BigInteger suffix = 2; ; suffix++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string candidateName = stem + " (" + suffix.ToString(CultureInfo.InvariantCulture) + ")" + extension;
            FileSystemPath candidate = candidateName.Length <= 255 && parent.Child(candidateName) is PathParseSuccess parsed
                ? parsed.Path : throw new IOException("The conflict candidate cannot be represented.");
            if (ReserveAlternate(candidate))
            {
                return candidate;
            }
        }
    }

    internal static FileSystemPath TargetOf(TransferDirectoryPlanEntry parent, TransferDirectoryEntry child)
    {
        string name = child.Entry.Path.CanonicalText[(parent.Source.Entry.Path.CanonicalText.Length + 1)..];
        return parent.Target.Child(name) is PathParseSuccess parsed
            ? parsed.Path : throw new IOException("A transfer child target cannot be represented.");
    }
}
