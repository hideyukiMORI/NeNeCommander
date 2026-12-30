using System;
using System.Collections.Generic;
using System.Linq;

namespace NeNeCommander.Presentation.WinUI.Input;

/// <summary>One file-list Control binding. Only the keyboard mapper resolves these declarations.</summary>
internal sealed record FileClipboardBinding
{
    private FileClipboardBinding(KeyboardKey key)
    {
        Key = key;
    }

    internal static FileClipboardBinding Copy { get; } = new(KeyboardKey.C);

    internal static FileClipboardBinding Cut { get; } = new(KeyboardKey.X);

    internal static FileClipboardBinding Paste { get; } = new(KeyboardKey.V);

    internal static IReadOnlyList<FileClipboardBinding> All { get; } =
        Array.AsReadOnly<FileClipboardBinding>([FileClipboardBinding.Copy, FileClipboardBinding.Cut, FileClipboardBinding.Paste]);

    internal static FileClipboardBinding? For(KeyboardInput input)
    {
        return input.Context == KeyboardContext.FileList && input.Modifier == KeyboardModifier.Control
            ? All.FirstOrDefault(binding => binding.Key == input.Key)
            : null;
    }

    internal KeyboardKey Key { get; }
}
