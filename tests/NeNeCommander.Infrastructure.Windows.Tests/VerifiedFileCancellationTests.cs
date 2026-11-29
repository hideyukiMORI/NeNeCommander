using System;
using System.IO;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Tests;

/// <summary>Proves bounded content reading reports cancellation before accepting stream evidence.</summary>
[TestClass]
public sealed class VerifiedFileCancellationTests
{
    /// <summary>Even empty streams cannot publish a digest after cancellation was already requested.</summary>
    [TestMethod]
    [DataRow("read", "")]
    [DataRow("read", "content")]
    [DataRow("compare", "")]
    [DataRow("compare", "content")]
    public void InvokeWhenAlreadyCancelledDoesNotPublishHash(string operation, string content)
    {
        using TestOwnedTemporaryRoot root = TestOwnedTemporaryRoot.Create();
        string source = root.WriteFile("source", content);
        string target = root.WriteFile("target", content);
        using CancellationTokenSource cancellation = new();
        cancellation.Cancel();
        Action invoke = operation == "read" ? () => VerifiedFileContent.Read(source, cancellation.Token) :
            () => VerifiedFileContent.Compare(source, target, cancellation.Token);

        OperationCanceledException failure = Assert.ThrowsExactly<OperationCanceledException>(invoke);

        Assert.AreEqual(cancellation.Token, failure.CancellationToken);
        Assert.AreEqual(content, File.ReadAllText(source));
        Assert.AreEqual(content, File.ReadAllText(target));
    }
}
