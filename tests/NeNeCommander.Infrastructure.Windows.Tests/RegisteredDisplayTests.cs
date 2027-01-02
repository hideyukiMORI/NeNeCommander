using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Infrastructure.Windows.Launching;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Checks the direction shown for a successful foreground switch.</summary>
[TestClass]
public sealed class RegisteredDisplayTests
{
    /// <summary>Uses the dominant screen axis and avoids inventing a direction for coincident centers.</summary>
    [TestMethod]
    public void DirectionWhenDisplaysAreOffsetDescribesTheTargetRelativeToCommander()
    {
        Assert.AreEqual("AppActivatedRight", RegisteredDisplay.Direction(4400, -1200));
        Assert.AreEqual("AppActivatedLeft", RegisteredDisplay.Direction(-4400, 1200));
        Assert.AreEqual("AppActivatedAbove", RegisteredDisplay.Direction(500, -2000));
        Assert.AreEqual("AppActivatedBelow", RegisteredDisplay.Direction(-500, 2000));
        Assert.AreEqual("AppActivated", RegisteredDisplay.Direction(0, 0));
    }
}
