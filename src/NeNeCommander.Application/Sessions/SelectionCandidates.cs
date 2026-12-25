using System.Collections;
using System.Collections.Generic;
namespace NeNeCommander.Application.Sessions;
// Exposes only immutable candidate references; no ICollection.SyncRoot or writable backing array.
/// <summary>An owned snapshot of candidate references; no writable array or collection synchronization alias escapes.</summary>
public sealed class SelectionCandidates : IReadOnlyList<SelectionCandidate>
{
    private readonly SelectionCandidate[] _rows;
    private SelectionCandidates(List<SelectionCandidate> captured)
    {
        _rows = [.. captured];
    }
    internal static SelectionCandidates Capture(IEnumerable<SelectionCandidate> candidates)
    {
        // Only this sealed snapshot owns its backing array. Recapture every other enumerable.
        return candidates as SelectionCandidates ?? new SelectionCandidates([.. candidates]);
    }

    internal static SelectionCandidates? CaptureWithin(IReadOnlyList<SelectionCandidate> candidates, int maximum)
    {
        if (candidates is SelectionCandidates or SelectionCandidate[])
        {
            return candidates.Count <= maximum ? Capture(candidates) : null;
        }

        // Caller counts and collection copy methods cannot establish a bound on actual rows.
        List<SelectionCandidate> captured = [];
        foreach (SelectionCandidate row in candidates)
        {
            if (captured.Count == maximum)
            {
                return null;
            }
            captured.Add(row);
        }
        return new SelectionCandidates(captured);
    }

    /// <summary>Gets the number of captured references.</summary>
    public int Count => _rows.Length;
    /// <summary>Gets the captured reference at the specified position.</summary>
    public SelectionCandidate this[int index] => _rows[index];
    /// <summary>Enumerates captured references without exposing the private array.</summary>
    public IEnumerator<SelectionCandidate> GetEnumerator()
    {
        for (int index = 0; index < _rows.Length; index++)
        {
            yield return _rows[index];
        }
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
