using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves the adapter's injected native boundary keeps exact ownership, flags and argument failures.</summary>
[TestClass]
public sealed class WindowsTransferPathReadArgumentTests
{
    /// <summary>The observed handle and native name mode are forwarded without substitution.</summary>
    [TestMethod]
    [DataRow(0u)]
    [DataRow(1u)]
    public void ReadWhenNativeModeIsSelectedPreservesExactHandleAndFlags(uint expectedFlags)
    {
        using SafeFileHandle handle = new(new IntPtr(1), false);
        WindowsLocalPath path = TransferPathReadProbe.Parse(@"C:\a");
        int calls = 0;

        string observed = WindowsTransferPathObservation.Read(handle, path, expectedFlags, (actual, buffer, capacity, flags) =>
        {
            calls++;
            Assert.AreSame(handle, actual);
            Assert.AreEqual(expectedFlags, flags);
            Assert.AreEqual(buffer.Length, capacity);
            return TransferPathReadProbe.Write(buffer, "path");
        });

        Assert.AreEqual("path", observed);
        Assert.AreEqual(1, calls);
        Assert.IsFalse(handle.IsClosed);
    }

    /// <summary>Absent native dependencies fail before invoking an observation.</summary>
    [TestMethod]
    [DataRow("handle")]
    [DataRow("path")]
    [DataRow("readNative")]
    public void ReadWhenArgumentIsMissingRefusesBeforeNativeCall(string missing)
    {
        using SafeFileHandle handle = new(new IntPtr(1), false);
        WindowsLocalPath path = TransferPathReadProbe.Parse(@"C:\a");
        TransferPathReadProbe probe = new(_ => 0);

        ArgumentNullException error = Assert.ThrowsExactly<ArgumentNullException>(() => WindowsTransferPathObservation.Read(
            missing == "handle" ? null! : handle, missing == "path" ? null! : path, 1, missing == "readNative" ? null! : probe.Read));

        Assert.AreEqual(missing, error.ParamName);
        Assert.AreEqual(0, probe.Calls);
    }

    /// <summary>An unexpected native-boundary defect retains its exact identity and is never retried.</summary>
    [TestMethod]
    public void ReadWhenNativeBoundaryThrowsPropagatesOriginalException()
    {
        using SafeFileHandle handle = new(new IntPtr(1), false);
        InvalidOperationException expected = new("native defect");
        TransferPathReadProbe probe = new(_ => throw expected);

        InvalidOperationException actual = Assert.ThrowsExactly<InvalidOperationException>(() =>
            WindowsTransferPathObservation.Read(handle, TransferPathReadProbe.Parse(@"C:\a"), 1, probe.Read));

        Assert.AreSame(expected, actual);
        Assert.AreEqual(1, probe.Calls);
    }
}
