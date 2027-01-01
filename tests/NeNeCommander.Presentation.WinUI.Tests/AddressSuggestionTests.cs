using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Presentation.WinUI.Input;
using NeNeCommander.Presentation.WinUI.Panes;

namespace NeNeCommander.Presentation.WinUI.Tests;

/// <summary>Proves suggestions and command ownership without starting any provider.</summary>
[TestClass]
public sealed class AddressSuggestionTests
{
    /// <summary>Excludes remote, relative and malformed parents from speculative reads.</summary>
    [TestMethod]
    [DataRow(@"\\server\share\doc")]
    [DataRow(@"\\wsl.localhost\Ubuntu")]
    [DataRow(@"D:folder\doc")]
    [DataRow(@"D:\..\test")]
    [DataRow(@"..\test")]
    [DataRow(@"C:\bad*\test")]
    public void ObservationParentWhenParentIsNotAdmittedReturnsNothing(string draft)
    {
        Assert.IsNull(AddressSuggestions.ObservationParent(draft));
    }

    /// <summary>Enter fills selected distributions. A filled path or selected child still supports navigation.</summary>
    [TestMethod]
    public void EnterHintDistinguishesADistributionFromItsChildren()
    {
        AddressCandidate root = Candidate(@"\\wsl$\Ubuntu");
        AddressCandidate home = Candidate(@"\\wsl.localhost\Ubuntu\home");
        Assert.IsTrue(root.IsDistributionRoot);
        Assert.IsFalse(home.IsDistributionRoot);
        Assert.AreEqual("AddressComplete", KeyHintPresenter.AddressHints(2, root)[3].IntentLabelResourceKey);
        Assert.AreEqual("AddressGoDraft", KeyHintPresenter.AddressHints(-1, root)[3].IntentLabelResourceKey);
        Assert.AreEqual("AddressGoPicked", KeyHintPresenter.AddressHints(0, home)[3].IntentLabelResourceKey);
        Assert.AreEqual("AddressGoPicked", KeyHintPresenter.AddressHints(0, Candidate(@"C:\"))[3].IntentLabelResourceKey);
    }

    /// <summary>Matches WSL aliases without folding case in Linux path segments.</summary>
    [TestMethod]
    public void WslCandidatesMatchAliasesAndDistributionCaseButRespectLinuxCase()
    {
        AddressCandidate home = Candidate(@"\\wsl.localhost\Ubuntu\home");
        AddressCandidate nested = Candidate(@"\\wsl.localhost\Ubuntu\home\src");
        AddressCandidate other = Candidate(@"\\wsl.localhost\Debian\home");
        string draft = @"\\wsl$\ubuntu\h";
        Assert.AreEqual(@"\\wsl.localhost\ubuntu\", AddressSuggestions.ObservationParent(draft)?.CanonicalText);
        IReadOnlyList<AddressCandidate> rows = AddressSuggestions.Rank(draft, [nested, other, home]);
        Assert.HasCount(1, rows);
        Assert.AreSame(home, rows[0]);
        Assert.AreEqual(@"ome\", home.Suffix(draft));
        Assert.IsEmpty(AddressSuggestions.Rank(@"\\wsl.localhost\Ubuntu\Home\", [nested]));
        Assert.AreSame(nested, AddressSuggestions.Rank(@"\\wsl.localhost\Ubuntu\home\", [nested])[0]);
        Assert.IsTrue(AddressSuggestions.IsDistributionQuery(@"\\wsl$\ubu"));
    }

    /// <summary>Reads a local absolute parent without parsing a partial final name.</summary>
    [TestMethod]
    public void ObservationParentWhenAbsoluteReturnsOnlyTypedParent()
    {
        Assert.AreEqual(@"D:\", AddressSuggestions.ObservationParent(@"D:\W")?.CanonicalText);
        Assert.AreEqual(@"D:\Work", AddressSuggestions.ObservationParent(@"D:\Work\")?.CanonicalText);
        Assert.AreEqual(@"D:\Work", AddressSuggestions.ObservationParent(@"D:\Work\doc")?.CanonicalText);
    }

    /// <summary>Fuzzy results remain below literal matches and shorter gaps win.</summary>
    [TestMethod]
    public void RankWhenLettersAreOmittedPrefersTheClosestNameWithoutGhost()
    {
        AddressCandidate projects = Candidate(@"D:\Projects");
        AddressCandidate notes = Candidate(@"D:\Project notes");
        IReadOnlyList<AddressCandidate> rows = AddressSuggestions.Rank(@"D:\Prjts", [notes, projects, projects, Candidate(@"E:\Projects")]);
        Assert.HasCount(2, rows);
        Assert.AreSame(projects, rows[0]);
        Assert.IsEmpty(AddressSuggestions.Rank(@"D:\", [Candidate(@"D:\Projects\Article")]));
        Assert.AreEqual(string.Empty, projects.Suffix(@"D:\Prjts"));
        Assert.AreEqual(@"jects\", projects.Suffix(@"d:\Pro"));
        Assert.AreEqual(@"jects\", projects.Suffix("Pro"));
        Assert.AreEqual(string.Empty, projects.Suffix(string.Empty));
        Assert.AreSame(projects, AddressSuggestions.Rank("Pro", [Candidate(@"D:\My Projects"), projects])[0]);
    }

    /// <summary>Completion keeps Unicode and never crosses a WSL case boundary.</summary>
    [TestMethod]
    public void SuffixWhenProviderIsCaseSensitiveKeepsExactCasing()
    {
        Assert.AreEqual(@"本語\", Candidate(@"C:\日本語").Suffix(@"C:\日"));
        AddressCandidate home = Candidate(@"\\wsl.localhost\Ubuntu\home");
        Assert.AreEqual(string.Empty, home.Suffix(@"\\wsl.localhost\Ubuntu\H"));
        Assert.AreEqual(@"ome\", home.Suffix(@"\\wsl.localhost\Ubuntu\h"));
    }

    /// <summary>Limits rows even when many folders match.</summary>
    [TestMethod]
    public void RankWhenManyCandidatesMatchBoundsRows()
    {
        Assert.HasCount(32, AddressSuggestions.Rank(@"C:\", Enumerable.Range(1, 90).Select(i => Candidate(@"C:\Folder" + i))));
    }

    /// <summary>Tab accepts once, arrows repeat, and navigation never leaks into the pane.</summary>
    [TestMethod]
    public void MapWhenAddressIsActivePreservesNativeTextAndConsumesCompletionRepeats()
    {
        KeyboardIntentMapper mapper = KeyboardMappingTestContext.CreateMapper();
        KeyboardMappingOutcome Press(KeyboardKey key, KeyRepeatState repeat)
        {
            return mapper.Map(KeyboardInput.Create(key, KeyboardModifier.None, repeat, KeyboardContext.AddressEntry));
        }
        Assert.AreSame(MappedAddressAction.Complete, Press(KeyboardKey.Tab, KeyRepeatState.Initial));
        _ = Assert.IsInstanceOfType<KeyboardConsumed>(Press(KeyboardKey.Tab, KeyRepeatState.Repeated));
        Assert.AreSame(MappedAddressAction.Next, Press(KeyboardKey.Down, KeyRepeatState.Repeated));
        Assert.AreSame(MappedAddressAction.Previous, Press(KeyboardKey.Up, KeyRepeatState.Initial));
        _ = Assert.IsInstanceOfType<KeyboardPassThrough>(Press(KeyboardKey.J, KeyRepeatState.Initial));
        _ = Assert.IsInstanceOfType<MappedKeyboardIntent>(Press(KeyboardKey.Enter, KeyRepeatState.Initial));
        _ = Assert.IsInstanceOfType<KeyboardConsumed>(mapper.Map(KeyboardInput.Create(
            KeyboardKey.Enter, KeyboardModifier.None, KeyRepeatState.Repeated, KeyboardContext.FileList)));
        Assert.AreEqual("AddressGoDraft", KeyHintPresenter.AddressHints(-1)[3].IntentLabelResourceKey);
        Assert.AreEqual("AddressGoPicked", KeyHintPresenter.AddressHints(0)[3].IntentLabelResourceKey);
    }

    private static AddressCandidate Candidate(string text)
    {
        return new AddressCandidate(Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(text)).Path, text);
    }
}
