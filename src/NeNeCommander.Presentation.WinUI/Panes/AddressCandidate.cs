using System;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Presentation.WinUI.Panes;

/// <summary>One real folder from a listing or a saved destination.</summary>
internal sealed record AddressCandidate
{
    internal AddressCandidate(FileSystemPath path, string name)
    {
        Path = path;
        Name = name;
        string text = path.CanonicalText;
        Completion = text.EndsWith('\\') ? text : text + "\\";
    }

    internal FileSystemPath Path { get; }
    internal string Name { get; }
    internal string Completion { get; }
    internal string? Detail { get; init; }
    internal StringComparison Comparison => Path is WslPath { LinuxPath.Length: > 1 }
        ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

    internal string Suffix(string draft)
    {
        if (draft.Length == 0)
        {
            return string.Empty;
        }
        if (Detail is not null && !draft.Contains('\\'))
        {
            string root = Name + "\\";
            return root.StartsWith(draft, Comparison) ? root[draft.Length..] : string.Empty;
        }
        string preview = draft.Contains('\\') || draft.Contains(':') ? Completion : Path.CanonicalText.Split('\\')[^1] + "\\";
        return preview.StartsWith(draft, Comparison) ? preview[draft.Length..] : string.Empty;
    }
}
