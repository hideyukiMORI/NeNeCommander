namespace NeNeCommander.Presentation.WinUI.Input;

/// <summary>
/// Represents one closed, layout-translated key identity consumed by the canonical mapper. Each
/// identity also names the localization resource for its key-cap label so a displayed shortcut
/// hint never assembles that text in code (KBD-005, CS-025).
/// </summary>
public abstract record KeyboardKey
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();

    /// <summary>Gets the dedicated application context-menu key.</summary>
    public static KeyboardKey Apps { get; } = new AppsKey();

    private sealed record AppsKey : KeyboardKey
    {
        public override string LabelResourceKey => "KeyLabelApps";

        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Gets the function key that moves focus to or from application command entry.</summary>
    public static KeyboardKey F10 { get; } = new F10Key();

    private sealed record F10Key : KeyboardKey
    {
        public override string LabelResourceKey => "KeyLabelF10";

        private protected override void RestrictDerivation()
        {
        }
    }

    /// <summary>Gets the produced lower-case g key.</summary>
    public static KeyboardKey LowerG { get; } = new LowerGKey();

    /// <summary>Gets the produced upper-case G key.</summary>
    public static KeyboardKey UpperG { get; } = new UpperGKey();

    /// <summary>Gets the produced h key.</summary>
    public static KeyboardKey H { get; } = new HKey();

    /// <summary>Gets the produced j key.</summary>
    public static KeyboardKey J { get; } = new JKey();

    /// <summary>Gets the produced k key.</summary>
    public static KeyboardKey K { get; } = new KKey();

    /// <summary>Gets the produced l key.</summary>
    public static KeyboardKey L { get; } = new LKey();

    /// <summary>Gets the produced a key.</summary>
    public static KeyboardKey A { get; } = new AKey();

    /// <summary>Gets the produced d key.</summary>
    public static KeyboardKey D { get; } = new DKey();

    /// <summary>Gets the produced e key.</summary>
    public static KeyboardKey E { get; } = new EKey();

    /// <summary>Gets the produced r key.</summary>
    public static KeyboardKey R { get; } = new RKey();

    /// <summary>Gets the produced p key.</summary>
    public static KeyboardKey P { get; } = new PKey();

    /// <summary>Gets the produced n key.</summary>
    public static KeyboardKey N { get; } = new NKey();

    /// <summary>Gets the produced u key.</summary>
    public static KeyboardKey U { get; } = new UKey();

    /// <summary>Gets the produced b key.</summary>
    public static KeyboardKey B { get; } = new BKey();

    /// <summary>Gets the produced m key.</summary>
    public static KeyboardKey M { get; } = new MKey();

    /// <summary>Gets the produced w key.</summary>
    public static KeyboardKey W { get; } = new WKey();

    /// <summary>Gets the produced plus character, whichever physical key produces it.</summary>
    public static KeyboardKey Plus { get; } = new PlusKey();

    /// <summary>Gets the produced minus character, whichever physical key produces it.</summary>
    public static KeyboardKey Minus { get; } = new MinusKey();

    /// <summary>Gets the 1 key.</summary>
    public static KeyboardKey One { get; } = new NumberKey("KeyLabel1");

    /// <summary>Gets the 2 key.</summary>
    public static KeyboardKey Two { get; } = new NumberKey("KeyLabel2");

    /// <summary>Gets the 3 key.</summary>
    public static KeyboardKey Three { get; } = new NumberKey("KeyLabel3");

    /// <summary>Gets the 4 key.</summary>
    public static KeyboardKey Four { get; } = new NumberKey("KeyLabel4");

    /// <summary>Gets the 5 key.</summary>
    public static KeyboardKey Five { get; } = new NumberKey("KeyLabel5");

    /// <summary>Gets the 6 key.</summary>
    public static KeyboardKey Six { get; } = new NumberKey("KeyLabel6");

    /// <summary>Gets the 7 key.</summary>
    public static KeyboardKey Seven { get; } = new NumberKey("KeyLabel7");

    /// <summary>Gets the 8 key.</summary>
    public static KeyboardKey Eight { get; } = new NumberKey("KeyLabel8");

    /// <summary>Gets the 9 key.</summary>
    public static KeyboardKey Nine { get; } = new NumberKey("KeyLabel9");

    /// <summary>Gets the produced comma key.</summary>
    public static KeyboardKey Comma { get; } = new CommaKey();

    /// <summary>Gets the produced slash character, whichever physical key produces it.</summary>
    public static KeyboardKey Slash { get; } = new SlashKey();

    /// <summary>Gets the down-arrow virtual key.</summary>
    public static KeyboardKey Down { get; } = new DownKey();

    /// <summary>Gets the up-arrow virtual key.</summary>
    public static KeyboardKey Up { get; } = new UpKey();

    /// <summary>Gets the left-arrow virtual key.</summary>
    public static KeyboardKey Left { get; } = new LeftKey();

    /// <summary>Gets the right-arrow virtual key.</summary>
    public static KeyboardKey Right { get; } = new RightKey();

    /// <summary>Gets the Backspace virtual key.</summary>
    public static KeyboardKey Backspace { get; } = new BackspaceKey();

    /// <summary>Gets the Enter virtual key.</summary>
    public static KeyboardKey Enter { get; } = new EnterKey();

    /// <summary>Gets the Page Down virtual key.</summary>
    public static KeyboardKey PageDown { get; } = new PageDownKey();

    /// <summary>Gets the Page Up virtual key.</summary>
    public static KeyboardKey PageUp { get; } = new PageUpKey();

    /// <summary>Gets the Tab virtual key.</summary>
    public static KeyboardKey Tab { get; } = new TabKey();

    /// <summary>Gets the Space virtual key.</summary>
    public static KeyboardKey Space { get; } = new SpaceKey();

    /// <summary>Gets the Escape virtual key.</summary>
    public static KeyboardKey Escape { get; } = new EscapeKey();

    /// <summary>Gets the F1 virtual key.</summary>
    public static KeyboardKey F1 { get; } = new F1Key();

    /// <summary>Gets the F2 virtual key.</summary>
    public static KeyboardKey F2 { get; } = new F2Key();

    /// <summary>Gets the F3 virtual key.</summary>
    public static KeyboardKey F3 { get; } = new F3Key();

    /// <summary>Gets the F4 virtual key.</summary>
    public static KeyboardKey F4 { get; } = new F4Key();

    /// <summary>Gets the F5 virtual key.</summary>
    public static KeyboardKey F5 { get; } = new F5Key();

    /// <summary>Gets the F6 virtual key.</summary>
    public static KeyboardKey F6 { get; } = new F6Key();

    /// <summary>Gets the F7 virtual key.</summary>
    public static KeyboardKey F7 { get; } = new F7Key();

    /// <summary>Gets the F8 virtual key.</summary>
    public static KeyboardKey F8 { get; } = new F8Key();

    /// <summary>Gets an input that has no command identity.</summary>
    public static KeyboardKey Other { get; } = new OtherKey();

    private KeyboardKey()
    {
    }

    /// <summary>
    /// Gets the localization resource key that names this key on a displayed shortcut hint.
    /// <see cref="Other"/> names an empty label because no canonical binding declares it.
    /// </summary>
    public abstract string LabelResourceKey { get; }

    private sealed record LowerGKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelLowerG";
    }

    private sealed record UpperGKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelUpperG";
    }

    private sealed record HKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelH";
    }

    private sealed record JKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelJ";
    }

    private sealed record KKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelK";
    }

    private sealed record LKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelL";
    }

    internal static KeyboardKey C { get; } = new CKey();

    private sealed record CKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelC";
    }

    internal static KeyboardKey X { get; } = new XKey();

    private sealed record XKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelX";
    }

    internal static KeyboardKey V { get; } = new VKey();

    private sealed record VKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelV";
    }

    private sealed record AKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelA";
    }

    private sealed record DKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelD";
    }

    private sealed record EKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelE";
    }

    private sealed record RKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelR";
    }

    private sealed record PKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelP";
    }

    private sealed record NKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelN";
    }
    private sealed record UKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelU";
    }

    private sealed record BKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelB";
    }

    private sealed record MKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelM";
    }

    private sealed record WKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelW";
    }

    private sealed record PlusKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelPlus";
    }

    private sealed record MinusKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelMinus";
    }

    private sealed record NumberKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        internal NumberKey(string labelResourceKey)
        {
            LabelResourceKey = labelResourceKey;
        }

        public override string LabelResourceKey { get; }
    }

    private sealed record CommaKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelComma";
    }

    private sealed record SlashKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelSlash";
    }

    private sealed record DownKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelDown";
    }

    private sealed record UpKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelUp";
    }

    private sealed record LeftKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelLeft";
    }

    private sealed record RightKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelRight";
    }

    private sealed record BackspaceKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelBackspace";
    }

    private sealed record EnterKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelEnter";
    }

    private sealed record PageDownKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelPageDown";
    }

    private sealed record PageUpKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelPageUp";
    }

    private sealed record TabKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelTab";
    }

    private sealed record SpaceKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelSpace";
    }

    private sealed record EscapeKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelEscape";
    }

    private sealed record F1Key : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelF1";
    }

    private sealed record F2Key : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelF2";
    }

    private sealed record F3Key : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelF3";
    }

    private sealed record F4Key : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelF4";
    }

    private sealed record F5Key : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelF5";
    }

    private sealed record F6Key : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelF6";
    }

    private sealed record F7Key : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelF7";
    }

    private sealed record F8Key : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelF8";
    }

    private sealed record OtherKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelUnmapped";
    }
    /// <summary>Gets the produced asterisk used for visible selection inversion.</summary>
    public static KeyboardKey Star { get; } = new StarKey();

    private sealed record StarKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelStar";
    }

    /// <summary>Gets the Home navigation key.</summary>
    public static KeyboardKey Home { get; } = new HomeKey();

    private sealed record HomeKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelHome";
    }

    /// <summary>Gets the End navigation key.</summary>
    public static KeyboardKey End { get; } = new EndKey();

    private sealed record EndKey : KeyboardKey
    {
        private protected override void RestrictDerivation()
        {
        }

        public override string LabelResourceKey => "KeyLabelEnd";
    }
}
