# Visible-pane source and canonical action proof — December2,2026

Issue536, proposed ADR0097. Status: local engineering evidence; no product activation.

## Invariant and canonical route

Capture the actual active PaneSnapshot and its existing VisibleEntries, in their current
order. Retain exact DirectoryEntry objects, the original listed content/completeness/
omitted-count facts and the terminal activity for retained listings. Neither query text,
a label, a path string nor an ordinal grants action authority. Final admission requires
the same captured left/right snapshots and active side, admitted pane state and exact
source-owned candidate. Consume once, then synchronously call the existing
UserIntent.InteractWithPaneEntry Open route through CommanderSession. That route alone
uses PaneReducer selection/focus and the existing navigation or IFileLauncher boundary.
No await or caller callback intervenes between final qualification and that call.

The executable references the actual accepted Application/Domain DLLs, not a copy of
application behavior. Nine unmodified existing test helpers supply scripted ports and
observation. Paths such as C:\fixture are typed synthetic values; no filesystem, Shell,
native UI or actual user selection is touched. There are no new package dependencies.

## Results and corrected gaps

| Evidence unit | Result and scope |
| --- | --- |
| Source36/run36 |14cases/58assertions pass, zero-warning/error build. This initial result does not cover candidate-container escape. |
| Source37/run37 | Adds a hostile public-collection probe. The original IReadOnlyList exposes its array through IList<T>; replacement is wrongly admitted. Exact assertion fails with exit1 after a clean build. |
| Source38/run38 | Wraps fresh storage in Array.AsReadOnly;15cases/62assertions pass. This closes the generic setter path only. |
| Controls39/40 | Single-site omission of exact candidate identity or passive-pane qualification fails the intended assertion. These do not prove immutable storage. |
| Independent read-only review | Finds a second writable escape through non-generic ICollection.SyncRoot. Also identifies missing right-active proof and explicit current-source/concurrency limits. |
| Source42/run42 | Original38 behavior plus the SyncRoot probe reproduces exact candidate replacement and fails its intended assertion after a clean build. |
| Source43/run43 | Fresh array is confined behind a sealed IReadOnlyList-only snapshot; no ICollection/SyncRoot is exposed. Adds the right-active route.17cases/71assertions pass, zero warnings/errors. |
| Final controls44/45 | Repeat only the two causal guard omissions against final43; both build clean and fail at their exact expected assertions. |
| Readback41/46 and follow-up review | All nine17-input sets reconcile; actual DLL hashes/source trees and unchanged helper bytes bind to accepted604 proof. Read-only follow-up finds no further required correction in the final delta and does not claim test execution. |

The final cases cover absent content/another owner, source order, hidden exclusion,
current literal AND name filter, bounded/omitted facts, retained failed-read content,
cancellation without state effects, both mutable-container attacks, forged candidates,
changed own/passive pane, changed active side, same-name refreshed entries, pending-wait
revalidation, operation freeze, exact file handoff/singleton selection, duplicate refusal,
directory navigation and the right-active route. Scripted mutation/settings counters
remain zero; only predeclared listing/navigation reads occur. The held launch ends before
the fixture is disposed.71 includes one nonempty-selection runner guard, not71 scenarios.

## Evidence binding and commands

Permanent root: D:/NeNeCommander/evidence/search-design-20261202.
Generated output: D:/NeNeCommander/outputs/search-design-20261202/visible-NN.
Run-visible36 records each input hash, expanded command arguments, start/end, exit and
expected exit. Every source is retained separately; no original was overwritten.

Application and Domain come from stop-faults-20261202/completed-raw-24/worktree-ignored.
Readback41 maps them to App14's accepted normal hashes through raw-relocation24 and
verifies unchanged source trees between product3ae2a0f and main9ba16ec. The source
assembly implementation is unchanged; no product build or broad suite is repeated.
Readback46 extends the binding through final43/controls44–45. The source storage change
invalidated the directly consuming visible-source unit, which was rerun in full; the
unchanged ranking/host/product units were not rerun.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-visible-36.ps1 -Attempt 36 -Source D:/NeNeCommander/evidence/search-design-20261202/visible-source-36
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-visible-36.ps1 -Attempt 37 -Source D:/NeNeCommander/evidence/search-design-20261202/visible-source-37 -SelectedCase visible-owned-container -ExpectedExit 1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-visible-36.ps1 -Attempt 38 -Source D:/NeNeCommander/evidence/search-design-20261202/visible-source-38
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-visible-36.ps1 -Attempt 42 -Source D:/NeNeCommander/evidence/search-design-20261202/visible-source-42 -SelectedCase visible-syncroot-container -ExpectedExit 1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-visible-36.ps1 -Attempt 43 -Source D:/NeNeCommander/evidence/search-design-20261202/visible-source-43
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-visible-36.ps1 -Attempt 44 -Source D:/NeNeCommander/evidence/search-design-20261202/visible-control-44 -SelectedCase visible-forged-candidate -ExpectedExit 1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-visible-36.ps1 -Attempt 45 -Source D:/NeNeCommander/evidence/search-design-20261202/visible-control-45 -SelectedCase visible-other-pane-stale -ExpectedExit 1
```

Commands are historical evidence references, not instructions to overwrite attempts.
Earlier controls39/40 have the same selections and retain their exact stage arguments.

## Explicit remaining boundaries

This source/action unit does not implement the proposed SelectionSession migration or
connect the two-pump common host. InteractionOwnership is supplied by the controlled
fixture; the actual coordinator's derivation and precedence remain unproved here.
Creating another capture on identical pane snapshots does not retire the old capture
itself. Only cross-capture candidate rejection and pane-change invalidation are proved;
current source/surface replacement and close/reopen retirement need the sole owner.
The final qualification is synchronous, but arbitrary concurrent public calls are not
supported or proved. Settings/scope changes must participate in the actual ownership
composition rather than being inferred from these fixture-supplied ownership values.

No ranking, allocation/latency, native provider/capability, actual Shell/input/focus or
visual handoff acceptance follows. Full command/bookmark/history sources and shared
preview remain open. Keep0097 proposed,536 open and the unfinished evidence/worktree.
