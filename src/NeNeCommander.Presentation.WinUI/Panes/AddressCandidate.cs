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

    internal string Suffix(string draft)
    {
        if (draft.Length == 0)
        {
            return string.Empty;
        }
        StringComparison comparison = Path is WslPath ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        string preview = draft.Contains('\\') || draft.Contains(':') ? Completion : Path.CanonicalText.Split('\\')[^1] + "\\";
        return preview.StartsWith(draft, comparison) ? preview[draft.Length..] : string.Empty;
    }
}
