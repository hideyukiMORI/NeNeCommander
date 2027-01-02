using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace NeNeCommander.Infrastructure.Windows.Launching;

/// <summary>Only the application activation entry of IApplicationActivationManager.</summary>
[GeneratedComInterface(StringMarshalling = StringMarshalling.Utf16, Options = ComInterfaceOptions.ComObjectWrapper)]
[Guid("2E941141-7F97-4756-BA1D-9DECDE894A3D")]
internal partial interface INativeAppActivation
{
    [PreserveSig]
    public int ActivateApplication(string applicationId, nint arguments, uint options, out uint processId);
}
