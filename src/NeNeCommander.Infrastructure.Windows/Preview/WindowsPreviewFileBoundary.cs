using System;
using System.ComponentModel;
using System.IO;
using NeNeCommander.Application.FileOperations;
using NeNeCommander.Application.Preview;
using NeNeCommander.Infrastructure.Windows.FileOperations;

namespace NeNeCommander.Infrastructure.Windows.Preview;

internal static class WindowsPreviewFileBoundary
{
    internal static PreviewIoOutcome<T> Observe<T>(Func<T> operation)
        where T : notnull
    {
        try
        {
            return PreviewIoOutcome<T>.Succeeded(operation());
        }
        catch (UnauthorizedAccessException failure)
        {
            return PreviewIoOutcome<T>.Refused(Normalize(failure.HResult));
        }
        catch (IOException failure)
        {
            return PreviewIoOutcome<T>.Refused(Normalize(failure));
        }
    }

    internal static ContentPreviewReadOutcome Normalize(int hresult)
    {
        return ContentPreviewReadOutcome.Failed(WindowsFileFailureNormalizer.Normalize(hresult));
    }

    internal static ContentPreviewReadOutcome Normalize(IOException failure)
    {
        if (failure is WindowsOverwriteRefusalException refusal)
        {
            if (refusal.Reason == TransferOverwriteUnavailableReason.Folder)
            {
                return ContentPreviewReadOutcome.NotApplicable(ContentPreviewTargetReason.Directory);
            }

            if (refusal.Reason == TransferOverwriteUnavailableReason.SpecialAttributes)
            {
                return ContentPreviewReadOutcome.NotApplicable(ContentPreviewTargetReason.ExcludedPath);
            }
        }

        int hresult = failure.InnerException is Win32Exception native ? unchecked((int)(0x80070000u | (uint)native.NativeErrorCode)) : failure.HResult;
        return Normalize(hresult);
    }
}
