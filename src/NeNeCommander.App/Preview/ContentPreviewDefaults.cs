using System;
using NeNeCommander.Application.Preview;

namespace NeNeCommander.App.Preview;

// Candidate composition values remain the explicit policy proposed in ADR-0097.
internal static class ContentPreviewDefaults
{
    internal static ContentPreviewPolicy Create()
    {
        return TextPreviewLimits.Create(65536, 4096) is TextPreviewLimitsAccepted text &&
            ImagePreviewLimits.Create(4096, 4194304, 512) is ImagePreviewLimitsAccepted image &&
            ContentPreviewPolicy.Create(8388608, text.Limits, image.Limits) is ContentPreviewPolicyAccepted policy
                ? policy.Policy
                : throw new InvalidOperationException("The declared content preview policy is invalid.");
    }
}
