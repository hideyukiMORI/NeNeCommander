using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Microsoft.Win32.SafeHandles;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Runs exact ordered native responses while recording the caller-owned buffers.</summary>
internal sealed class TransferPathReadProbe
{
    private readonly Func<char[], uint>[] _responses;
    private readonly List<int> _capacities = [];
    private readonly List<char[]> _buffers = [];

    internal TransferPathReadProbe(params Func<char[], uint>[] responses)
    {
        _responses = responses;
    }

    internal int Calls => _capacities.Count;
    internal IReadOnlyList<int> Capacities => _capacities;
    internal IReadOnlyList<char[]> Buffers => _buffers;

    internal uint Read(SafeFileHandle handle, char[] buffer, int capacity, uint flags)
    {
        Assert.IsFalse(handle.IsClosed);
        Assert.AreEqual(1u, flags);
        Assert.AreEqual(buffer.Length, capacity);
        Assert.IsLessThan(_responses.Length, Calls);
        _capacities.Add(capacity);
        _buffers.Add(buffer);
        return _responses[Calls - 1](buffer);
    }

    internal static uint Write(char[] buffer, string value)
    {
        Assert.IsGreaterThan(value.Length, buffer.Length);
        value.CopyTo(0, buffer, 0, value.Length);
        buffer[value.Length] = '\0';
        return checked((uint)value.Length);
    }

    internal static WindowsLocalPath Parse(string text)
    {
        return Assert.IsInstanceOfType<WindowsLocalPath>(
            Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(text)).Path);
    }
}
