using System.Collections.Generic;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Checks transfer facts only. The caller must associate the exact offer and observe cancellation before notification.</summary>
internal static class FilePasteCompletion
{
    internal static bool IsComplete(FileOperationRequest request, FileOperationOutcome outcome)
    {
        if (outcome.Completion != FileOperationCompletionKind.Succeeded || outcome.NotTransferred.Count != 0)
        {
            return false;
        }

        // A fully merged copy may have no root effects. Only move needs proof of source removal.
        return request switch
        {
            CopyRequest => HasCompleteEffects(outcome.Effects, null),
            MoveRequest => HasCompleteEffects(outcome.Effects, new(request.Sources, FileSystemPathIdentityComparer.Instance)),
            _ => false,
        };
    }

    private static bool HasCompleteEffects(IReadOnlyList<FileOperationEffect> effects, HashSet<FileSystemPath>? remaining)
    {
        foreach (FileOperationEffect effect in effects)
        {
            if (effect.Kind == FileOperationEffectKind.Copied || effect.Kind == FileOperationEffectKind.Verified)
            {
                continue;
            }
            if (!IsMoveTerminal(effect.Kind) || remaining is null || !remaining.Remove(effect.Source))
            {
                return false;
            }
        }
        return remaining is null || remaining.Count == 0;
    }

    private static bool IsMoveTerminal(FileOperationEffectKind kind)
    {
        return kind == FileOperationEffectKind.AtomicallyMoved || kind == FileOperationEffectKind.SourceDeleted;
    }
}
