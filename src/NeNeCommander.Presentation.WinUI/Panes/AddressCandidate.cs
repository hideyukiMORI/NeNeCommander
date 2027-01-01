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
    internal bool IsDistributionRoot => Path is WslPath { LinuxPath.Length: 1 };
    internal StringComparison Comparison => Path is WslPath { LinuxPath.Length: > 1 }
        ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;

    private string WslSuffix(WslPath wsl, string draft)
    {
        if (wsl.LinuxPath.Length == 1 ? !AddressSuggestions.IsDistributionQuery(draft)
            : !FileSystemPathIdentityComparer.Instance.Equals(wsl.Parent, AddressSuggestions.ObservationParent(draft)))
        {
            return string.Empty;
        }
        string query = draft[(draft.LastIndexOf('\\') + 1)..];
        string leaf = wsl.LinuxPath.Length == 1 ? wsl.DistributionName : wsl.LinuxPath[(wsl.LinuxPath.LastIndexOf('/') + 1)..];
        return leaf.StartsWith(query, Comparison) ? leaf[query.Length..] + "\\" : string.Empty;
    }

    internal string Suffix(string draft)
    {
        if (draft.Length == 0)
        {
            return string.Empty;
        }
        if (Path is WslPath wsl && draft.Contains('\\'))
        {
            return WslSuffix(wsl, draft);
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
