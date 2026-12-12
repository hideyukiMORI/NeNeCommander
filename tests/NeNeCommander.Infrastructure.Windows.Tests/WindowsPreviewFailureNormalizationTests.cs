using System;
using System.ComponentModel;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves expected OS failures are normalized at the preview boundary without absorbing callback defects.</summary>
[TestClass]
public sealed class WindowsPreviewFailureNormalizationTests
{
    /// <summary>An access denial is an explicit refusal without a fabricated value.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public void ObserveWhenAccessDeniedReturnsTypedFailure()
    {
        PreviewIoRefused<int> refused = Assert.IsInstanceOfType<PreviewIoRefused<int>>(WindowsPreviewFileBoundary.Observe<int>(() => throw new UnauthorizedAccessException("Denied.")));

        Assert.AreSame(FileOperationFailureKind.AccessDenied, Assert.IsInstanceOfType<ContentPreviewReadFailed>(refused.Outcome).Failure);
    }

    /// <summary>The underlying Win32 reason survives an outer IOException with an unrelated general HRESULT.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public void ObserveWhenIoWrapsNativeFailureRetainsNativeClassification()
    {
        IOException failure = new("Read failed.", new Win32Exception(2));
        PreviewIoRefused<int> refused = Assert.IsInstanceOfType<PreviewIoRefused<int>>(WindowsPreviewFileBoundary.Observe<int>(() => throw failure));

        Assert.AreSame(FileOperationFailureKind.NotFound, Assert.IsInstanceOfType<ContentPreviewReadFailed>(refused.Outcome).Failure);
    }

    /// <summary>An unexpected cancellation exception is a callback defect, not a successful owned cancellation.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-026")]
    public void ObserveWhenCallbackThrowsCancellationRetainsOriginalDefect()
    {
        OperationCanceledException original = new("Unexpected cancellation.");

        OperationCanceledException observed = Assert.ThrowsExactly<OperationCanceledException>(() => WindowsPreviewFileBoundary.Observe<int>(() => throw original));

        Assert.AreSame(original, observed);
    }
}
