using System;
using System.Collections.Generic;
using NeNeCommander.Application.Panes;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Validates a bounded file offer without executing, overwriting or removing any source.</summary>
public static class FilePasteRequest
{
    /// <summary>Gets the largest number of paths admitted in one offer.</summary>
    public const int MaximumItems = 4096;

    /// <summary>Gets the refusal for malformed transport data or ambiguous transfer preferences.</summary>
    public static FileOperationRequestRejected InvalidOffer { get; } = new(FileOperationRequestFailureKind.InvalidOffer);

    /// <summary>Gets the refusal when clipboard access failed before the offer was fully read.</summary>
    public static FileOperationRequestRejected ClipboardOpenFailed { get; } = new(FileOperationRequestFailureKind.ClipboardOpenFailed);

    /// <summary>Gets the refusal for a clipboard sequence change while reading the offer.</summary>
    public static FileOperationRequestRejected ClipboardChanged { get; } = new(FileOperationRequestFailureKind.ClipboardChanged);

    /// <summary>Gets the refusal for a local Cut that could not be confirmed at Paste.</summary>
    public static FileOperationRequestRejected CutNotRetained { get; } = new(FileOperationRequestFailureKind.CutNotRetained);

    /// <summary>Gets the refusal for an external Move that Paste cannot accept.</summary>
    public static FileOperationRequestRejected ExternalMoveUnsupported { get; } = new(FileOperationRequestFailureKind.ExternalMoveUnsupported);

    /// <summary>Parses every offered path once and uses the existing validated transfer factories.</summary>
    /// <param name="names">Complete ordered file names from one bounded offer.</param>
    /// <param name="preference">Only copy or move is permitted.</param>
    /// <param name="destination">Exact location captured before acquisition.</param>
    /// <returns>A frozen request or a whole-offer rejection.</returns>
    public static FileOperationRequestCreation Create(IReadOnlyList<string> names, OperationKind preference, FileSystemPath destination)
    {
        ArgumentNullException.ThrowIfNull(names);
        ArgumentNullException.ThrowIfNull(preference);
        ArgumentNullException.ThrowIfNull(destination);
        int count = names.Count;
        if (count is < 1 or > MaximumItems || (preference != OperationKind.Copy && preference != OperationKind.Move))
        {
            return InvalidOffer;
        }
        List<FileSystemPath> sources = new(count);
        for (int index = 0; index < count; index++)
        {
            if (FileSystemPath.Parse(names[index]) is not PathParseSuccess parsed)
            {
                return InvalidOffer;
            }
            if (parsed.Path.Parent is null)
            {
                return new FileOperationRequestRejected(FileOperationRequestFailureKind.SourceIsRoot);
            }
            sources.Add(parsed.Path);
        }
        return preference == OperationKind.Copy
            ? CopyRequest.Create(sources, destination)
            : MoveRequest.Create(sources, destination);
    }
}
