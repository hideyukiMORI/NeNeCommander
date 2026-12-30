namespace NeNeCommander.Application.Panes;

/// <summary>Identifies one Cut by reference inside this process. Never serialize it or derive it from clipboard data.</summary>
public sealed class FileCutOrigin
{
    private FileCutOrigin()
    {
    }

    /// <summary>Creates a fresh identity. Possession alone grants no file authority.</summary>
    public static FileCutOrigin Create()
    {
        return new FileCutOrigin();
    }
}
