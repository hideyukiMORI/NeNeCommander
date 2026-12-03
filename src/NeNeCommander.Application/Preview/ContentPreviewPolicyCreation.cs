namespace NeNeCommander.Application.Preview;

/// <summary>Represents validated policy or structural rejection.</summary>
public abstract record ContentPreviewPolicyCreation
{
    /// <summary>Restricts concrete cases to this assembly and its trusted friends.</summary>
    private protected abstract void RestrictDerivation();
    private protected ContentPreviewPolicyCreation()
    {
    }
}
