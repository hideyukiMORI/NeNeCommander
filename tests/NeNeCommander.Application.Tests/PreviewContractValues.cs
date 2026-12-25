using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NeNeCommander.Application.Preview;
using NeNeCommander.Domain.Paths;

namespace NeNeCommander.Application.Tests;

internal static class PreviewContractValues
{
    internal static ContentPreviewPolicy Policy(int bytes = 16, int characters = 8, int lines = 2, ImagePreviewLimits? image = null)
    {
        TextPreviewLimits text = Assert.IsInstanceOfType<TextPreviewLimitsAccepted>(TextPreviewLimits.Create(characters, lines)).Limits;
        return Assert.IsInstanceOfType<ContentPreviewPolicyAccepted>(ContentPreviewPolicy.Create(bytes, text, image ?? ImageLimits(4, 16))).Policy;
    }

    internal static ImagePreviewLimits ImageLimits(int dimension, int pixels)
    {
        return Assert.IsInstanceOfType<ImagePreviewLimitsAccepted>(ImagePreviewLimits.Create(dimension, pixels, 16)).Limits;
    }

    internal static ContentPreviewReadRequest Request(ContentPreviewPolicy policy)
    {
        FileSystemPath path = Assert.IsInstanceOfType<PathParseSuccess>(FileSystemPath.Parse(@"C:\preview-contract\sample")).Path;
        return ContentPreviewReadRequest.Create(path, policy);
    }

    internal static ContentPreviewObservation Observation(ContentPreviewPolicy policy, int payload, ContentPreviewReadEnd end)
    {
        return Assert.IsInstanceOfType<ContentPreviewObservationAccepted>(ContentPreviewObservation.Create(
            Request(policy), payload, end is ContentPreviewReadByteCap ? payload + 1 : payload, end)).Observation;
    }

    internal static ContentPreviewObservation TextRead(int payload, ContentPreviewReadEnd end, int characters = 8, int lines = 2)
    {
        return Observation(Policy(Math.Max(1, payload), characters, lines), payload, end);
    }

    internal static ContentPreviewReadObserved Observe(string text, TextPreviewEncoding encoding,
        TextPreviewDisplayEnd display, ContentPreviewObservation observation)
    {
        ContentPreviewContent content = ContentPreviewContent.Text(text, encoding, display);
        return Assert.IsInstanceOfType<ContentPreviewReadObserved>(ContentPreviewReadOutcome.Observed(observation, content));
    }
}
