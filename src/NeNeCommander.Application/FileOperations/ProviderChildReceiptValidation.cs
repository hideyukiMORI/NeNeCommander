using System;
using System.Collections.Generic;

namespace NeNeCommander.Application.FileOperations;

/// <summary>Preserves returned child facts; execution authority is checked after journal retention.</summary>
internal static class ProviderChildReceiptValidation
{
    internal static void Validate(IReadOnlyList<ProviderChildReceipt> children, ProviderTargetObservation? target)
    {
        if (children.Count != 0 && target is not null)
        {
            throw new ArgumentException("A file overwrite receipt cannot also own directory child receipts.", nameof(children));
        }
        foreach (ProviderChildReceipt child in children)
        {
            ArgumentNullException.ThrowIfNull(child);
        }
    }
}
