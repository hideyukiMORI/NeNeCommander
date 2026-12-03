using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves native path sizing, bounded retry and fail-closed return validation.</summary>
[TestClass]
public sealed class WindowsTransferPathObservationBufferTests
{
    /// <summary>Expected UTF16 length prepares a GUID-sized buffer without exceeding the original cap.</summary>
    [TestMethod]
    [DataRow(3, 50)]
    [DataRow(4, 51)]
    [DataRow(100, 147)]
    [DataRow(32724, 32771)]
    [DataRow(32725, 32772)]
    [DataRow(32767, 32772)]
    public void ReadWhenPathFitsUsesBoundedExpectedCapacity(int pathLength, int expectedCapacity)
    {
        WindowsLocalPath path = TransferPathReadProbe.Parse(@"C:\" + new string('a', pathLength - 3));
        using SafeFileHandle handle = new(new IntPtr(1), false);
        TransferPathReadProbe probe = new(buffer => TransferPathReadProbe.Write(buffer, "observed"));

        string observed = WindowsTransferPathObservation.Read(handle, path, 1, probe.Read);

        Assert.AreEqual("observed", observed);
        Assert.AreEqual(1, probe.Calls);
        Assert.AreEqual(expectedCapacity, probe.Capacities[0]);
    }

    /// <summary>A genuinely larger required capacity permits exactly one fresh bounded read.</summary>
    [TestMethod]
    [DataRow(52)]
    [DataRow(32772)]
    public void ReadWhenNativePathNeedsMoreCapacityRetriesOnce(int requiredCapacity)
    {
        using SafeFileHandle handle = new(new IntPtr(1), false);
        TransferPathReadProbe probe = new(
            _ => checked((uint)requiredCapacity), buffer => TransferPathReadProbe.Write(buffer, "updated"));

        string observed = WindowsTransferPathObservation.Read(handle, TransferPathReadProbe.Parse(@"C:\a"), 1, probe.Read);

        Assert.AreEqual("updated", observed);
        Assert.AreEqual(2, probe.Calls);
        Assert.AreEqual(51, probe.Capacities[0]);
        Assert.AreEqual(requiredCapacity, probe.Capacities[1]);
        Assert.AreNotSame(probe.Buffers[0], probe.Buffers[1]);
    }

    /// <summary>The last allowed character and its terminator remain observable at the unchanged maximum.</summary>
    [TestMethod]
    public void ReadWhenRetryFillsMaximumCapacityAcceptsLastTerminatedCharacter()
    {
        using SafeFileHandle handle = new(new IntPtr(1), false);
        string expected = new('x', 32771);
        TransferPathReadProbe probe = new(_ => 32772, buffer => TransferPathReadProbe.Write(buffer, expected));

        string observed = WindowsTransferPathObservation.Read(handle, TransferPathReadProbe.Parse(@"C:\a"), 1, probe.Read);

        Assert.AreEqual(expected, observed);
        Assert.AreEqual(2, probe.Calls);
        Assert.AreEqual(32772, probe.Capacities[1]);
    }

    /// <summary>Overflow and an equal-sized malformed return never authorize another allocation.</summary>
    [TestMethod]
    [DataRow(51u)]
    [DataRow(32773u)]
    [DataRow(uint.MaxValue)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void ReadWhenRequiredCapacityIsInvalidRefusesWithoutRetry(uint requiredCapacity)
    {
        using SafeFileHandle handle = new(new IntPtr(1), false);
        TransferPathReadProbe probe = new(_ => requiredCapacity);

        IOException error = Assert.Throws<IOException>(() =>
            WindowsTransferPathObservation.Read(handle, TransferPathReadProbe.Parse(@"C:\a"), 1, probe.Read));

        Assert.AreEqual("The transfer entry path observation exceeds its boundary.", error.Message);
        Assert.IsNull(error.InnerException);
        Assert.AreEqual(1, probe.Calls);
        Assert.AreEqual(51, probe.Capacities[0]);
    }

    /// <summary>A failed native observation retains its exact Win32 error instead of becoming a length failure.</summary>
    [TestMethod]
    [DataRow(5)]
    [DataRow(87)]
    public void ReadWhenFirstNativeCallFailsPreservesWin32Error(int nativeError)
    {
        using SafeFileHandle handle = new(new IntPtr(1), false);
        TransferPathReadProbe probe = new(_ => Fail(nativeError));

        IOException error = Assert.Throws<IOException>(() =>
            WindowsTransferPathObservation.Read(handle, TransferPathReadProbe.Parse(@"C:\a"), 1, probe.Read));

        Assert.AreEqual("The transfer entry path could not be observed.", error.Message);
        Assert.AreEqual(nativeError, Assert.IsInstanceOfType<Win32Exception>(error.InnerException).NativeErrorCode);
        Assert.AreEqual(1, probe.Calls);
    }

    /// <summary>The retry's native error survives after the first call requests a larger buffer.</summary>
    [TestMethod]
    public void ReadWhenRetryFailsPreservesItsWin32Error()
    {
        using SafeFileHandle handle = new(new IntPtr(1), false);
        TransferPathReadProbe probe = new(_ => 80, _ => Fail(32));

        IOException error = Assert.Throws<IOException>(() =>
            WindowsTransferPathObservation.Read(handle, TransferPathReadProbe.Parse(@"C:\a"), 1, probe.Read));

        Assert.AreEqual(32, Assert.IsInstanceOfType<Win32Exception>(error.InnerException).NativeErrorCode);
        Assert.AreEqual(2, probe.Calls);
    }

    /// <summary>A changed or still-unbounded native answer cannot create a third read or truncated success.</summary>
    [TestMethod]
    [DataRow(80u)]
    [DataRow(81u)]
    [DataRow(uint.MaxValue)]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void ReadWhenRetryStillDoesNotFitRefusesWithoutFurtherRead(uint finalLength)
    {
        using SafeFileHandle handle = new(new IntPtr(1), false);
        TransferPathReadProbe probe = new(_ => 80, _ => finalLength);

        _ = Assert.Throws<IOException>(() =>
            WindowsTransferPathObservation.Read(handle, TransferPathReadProbe.Parse(@"C:\a"), 1, probe.Read));

        Assert.AreEqual(2, probe.Calls);
        Assert.AreEqual(80, probe.Capacities[1]);
    }

    /// <summary>A non-null terminator refuses even a small otherwise plausible length.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void ReadWhenFirstNativeTerminatorIsMissingRefusesIt()
    {
        using SafeFileHandle handle = new(new IntPtr(1), false);
        TransferPathReadProbe probe = new(MissingTerminator);

        _ = Assert.Throws<IOException>(() =>
            WindowsTransferPathObservation.Read(handle, TransferPathReadProbe.Parse(@"C:\a"), 1, probe.Read));

        Assert.AreEqual(1, probe.Calls);
    }

    /// <summary>Termination remains mandatory after allocating a replacement buffer.</summary>
    [TestMethod]
    [TestCategory("Adversarial")]
    [TestProperty("ThreatId", "ADV-006")]
    public void ReadWhenRetryTerminatorIsMissingRefusesIt()
    {
        using SafeFileHandle handle = new(new IntPtr(1), false);
        TransferPathReadProbe probe = new(_ => 80, MissingTerminator);

        _ = Assert.Throws<IOException>(() =>
            WindowsTransferPathObservation.Read(handle, TransferPathReadProbe.Parse(@"C:\a"), 1, probe.Read));

        Assert.AreEqual(2, probe.Calls);
    }

    private static uint Fail(int nativeError)
    {
        Marshal.SetLastPInvokeError(nativeError);
        return 0;
    }

    private static uint MissingTerminator(char[] buffer)
    {
        buffer[3] = 'x';
        return 3;
    }
}
