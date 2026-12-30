using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Domain.Paths;
using NeNeCommander.Infrastructure.Windows.Preview;

namespace NeNeCommander.Infrastructure.Windows.Tests;

internal static class PreviewTestPolicy
{
    internal static ContentPreviewPolicy Create(int input = 1048576, int characters = 65536, int lines = 4096)
    {
        TextPreviewLimits text = Assert.IsInstanceOfType<TextPreviewLimitsAccepted>(TextPreviewLimits.Create(characters, lines)).Limits;
        ImagePreviewLimits image = Assert.IsInstanceOfType<ImagePreviewLimitsAccepted>(ImagePreviewLimits.Create(4096, 262144, 512)).Limits;
        return Assert.IsInstanceOfType<ContentPreviewPolicyAccepted>(ContentPreviewPolicy.Create(input, text, image)).Policy;
    }

    internal static ContentPreviewReadRequest Request(FileSystemPath path)
    {
        return ContentPreviewReadRequest.Create(path, Create());
    }

    internal static ContentPreviewContent Decode(byte[] bytes, ContentPreviewReadEnd end, ContentPreviewPolicy policy)
    {
        return Assert.IsInstanceOfType<PreviewDecodeCompleted>(PreviewTextDecoder.Decode(bytes, end, policy, CancellationToken.None)).Content;
    }

    internal static void AssertPng(byte[] bytes, ContentPreviewContent expected)
    {
        PreviewPngRefused<PreviewPngShape> outcome = Assert.IsInstanceOfType<PreviewPngRefused<PreviewPngShape>>(PreviewPngValidator.Inspect(bytes, Create(), CancellationToken.None));
        Assert.AreSame(expected, outcome.Content);
    }
}
