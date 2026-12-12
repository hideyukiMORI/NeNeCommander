using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.App.Views;
using NeNeCommander.Presentation.WinUI.Lifecycle;

namespace NeNeCommander.Architecture.Tests;

/// <summary>Protects the single framework-task ownership mechanism adopted by ADR-0030.</summary>
[TestClass]
public sealed class AsyncLifecycleOwnershipTests
{
    /// <summary>Proves App framework types retain owners instead of unobserved raw tasks.</summary>
    [TestMethod]
    public void FrameworkBoundariesOwnAsyncWorkWithoutRawTaskFields()
    {
        FieldInfo[] applicationFields = FieldsOf(typeof(CommanderApplication));
        FieldInfo[] windowFields = FieldsOf(typeof(CommanderWindow));
        FieldInfo[] shutdownFields = FieldsOf(typeof(WindowShutdownOwner));
        Type compositionType = typeof(CommanderWindow).Assembly.GetType("NeNeCommander.App.Views.CommanderSelectionComposition") ??
            throw new AssertFailedException("The selection composition was not found.");
        FieldInfo[] compositionFields = FieldsOf(compositionType);

        Assert.IsFalse(applicationFields.Any(field => typeof(Task).IsAssignableFrom(field.FieldType)));
        Assert.IsFalse(windowFields.Any(field => typeof(Task).IsAssignableFrom(field.FieldType)));
        Assert.IsFalse(shutdownFields.Any(field => typeof(Task).IsAssignableFrom(field.FieldType)));
        Assert.IsFalse(compositionFields.Any(field => typeof(Task).IsAssignableFrom(field.FieldType)));
        Assert.AreEqual(1, applicationFields.Count(field => field.FieldType == typeof(AsyncWorkOwner)));
        Assert.AreEqual(1, applicationFields.Count(field => field.FieldType == typeof(WindowShutdownOwner)));
        Assert.AreEqual(0, windowFields.Count(field => field.FieldType == typeof(AsyncWorkOwner)));
        Assert.AreEqual(1, windowFields.Count(field => field.FieldType == compositionType));
        Assert.AreEqual(1, compositionFields.Count(field => field.FieldType == typeof(AsyncWorkOwner)));
        Assert.AreEqual(1, shutdownFields.Count(field => field.FieldType == typeof(AsyncWorkOwner)));
    }

    private static FieldInfo[] FieldsOf(Type type)
    {
        return type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic);
    }
}
