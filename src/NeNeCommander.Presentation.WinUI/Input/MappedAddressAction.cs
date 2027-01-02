using System.Collections.Generic;
using System.Linq;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.Presentation.WinUI.Input;

/// <summary>Mode-local candidate operations. They never leave the native editor.</summary>
internal sealed record MappedAddressAction : KeyboardMappingOutcome
{
    private protected override void RestrictDerivation() { }

    internal static MappedAddressAction Next { get; } = new(KeyboardKey.Down, "AddressNext");
    internal static MappedAddressAction Previous { get; } = new(KeyboardKey.Up, "AddressPrevious");
    internal static MappedAddressAction Complete { get; } = new(KeyboardKey.Tab, "AddressComplete");

    private static readonly MappedAddressAction[] Actions = [Previous, Next, Complete];

    private MappedAddressAction(KeyboardKey key, string label)
    {
        Key = key;
        Hint = new KeyHint(key.LabelResourceKey, label, string.Empty);
    }

    private KeyboardKey Key { get; }
    private KeyHint Hint { get; }

    internal static IEnumerable<KeyHint> Hints => Actions.Select(action => action.Hint);

    internal static KeyboardMappingOutcome Map(KeyboardInput input, KeyboardMappingOutcome fallback)
    {
        if (input.Modifier != KeyboardModifier.None)
        {
            return fallback;
        }
        MappedAddressAction? action = Actions.FirstOrDefault(item => item.Key == input.Key);
        return input.RepeatState == KeyRepeatState.Repeated && (action == Complete || input.Key == KeyboardKey.Enter)
            ? new KeyboardConsumed() : action ?? fallback;
    }
}
