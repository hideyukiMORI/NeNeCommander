# Owned terminal failure notification — December 3, 2026

Issue536/proposed ADR0097. Isolated actual App523 now paints terminal rank/content failures
without an extra input or explicit Paint call. No production source, accepted design/API,
new Preview or final search acceptance changes.

## Invariant and mechanism

The existing PumpLane task owns work, retirement and its terminal view notification until
completion. After draining and retaining its original failures, it establishes one terminal
exception fact before awaiting the existing PublishViewAsync callback. SelectionObservation
and worker admission read that fact, falling back to the original owner's Fault otherwise.
The same stored exception is thrown into AsyncWorkOwner after notification. A rendering
failure is aggregated with the original fault; it cannot replace it or trigger recursive
fault notifications. No detached notification task, dispatcher or new work owner is added.

UnifiedHost supplies the existing callback to both ranking and content lane construction.
CommanderWindow still uses its one current-authority painter and deferred-render completion.
Stop during notification waits the existing lane; once stopping, later notification work
cannot paint or reopen the closed view. Application SelectionSession, native content/reader,
actual production AsyncWorkOwner and renderer inputs remain unchanged.

Three experimental implementation files change from522: Checks/PumpLane.cs, UnifiedHost.cs
and SelectionObservation.cs. New PickerTerminalCase and the existing test entry/runtime
bridge provide scoped probes, including a held notification and an injected ranking fault.
They are isolated diagnostics, not proposed public APIs.

## Executed proof and original failures

| Current523 run suffix | Cases | Conditions | Boundary |
| --- | ---: | ---: | --- |
| terminal-content-current | 1 | 10 | Actual post-decode IOException reaches automatic failure display and Stop unchanged. |
| terminal-native-current | 1 | 10 | Native HRESULT fault category is retained; automatic display is distinct from ordinary refusal. |
| terminal-rank-current | 1 | 10 | Ranking work failure automatically clears successful-row projection. |
| terminal-renderfault-current | 1 | 10 | Content original and terminal-paint fault reach Stop exactly once each. |
| terminal-rank-renderfault-current | 1 | 10 | Ranking original and terminal-paint fault reach Stop exactly once each. |
| terminal-stop-current | 1 | 10 | Reentrant Stop uses one terminal task and waits notification before settings. |
| terminal-stop-renderfault-current | 1 | 10 | Original/paint faults survive reentrant Stop together. |
| terminal-held-current | 1 | 10 | Held content notice remains owned; Stop waits it, then skips closed-view painting. |
| state-fault-rank | 1 | 6 | Existing ranking-publication fault and observation/Stop boundary. |
| state-fault-content | 1 | 7 | Existing content-publication fault and separate ranking state. |
| notice-callback-reentry | 1 | 7 | Successful notification may replace the exact query without stale rows. |
| notice-callback-stop-fault | 1 | 4 | Existing publication/Stop/fault behavior. |
| native-chain | 7 | 29 | Actual shared pane/picker actions, stale retirement and both-lane Stop. |

Total13 fresh actual-window processes,19cases/133conditions pass. Every accepted process
has exit0, one final settings write and no unexpected observed fault. Resource assertions
cover observed handles/pixels/wrapper releases, not native/GPU/internal memory bounds.
The held-notification case is content-only; no rank-held or all-reentrancy claim follows.
No new physical keyboard/IME/input, visual layout, localized wording or product fatal-error
recovery policy is proved. The native HRESULT test substitutes a code after a real call;
it does not establish that this synthetic file causes that actual codec error.

Original521 uses the nonexistent fixture member SelectionSourceKind.Pane, giving CS0117
and cascading XAML errors.522 corrects only that fixture name to VisibleItems and builds
with zero warnings/errors. On the original lane,522-terminal-content-original times out
at PickerTerminalCase line44 waiting for the terminal paint callback, with0conditions.
That timeout proves the missing observed callback for this fixture; it does not directly
prove lost fault retention. Prior515's failed automatic-view assertion and516's explicit
WorkerFailed/waiting diagnostics retain their own narrower evidence. All originals remain.

523 builds with zero warnings/errors. The same new test code now passes automatically;
its terminal tests never call explicit Paint. The two existing state-fault tests still
contain their old explicit Paint and are counted only for their stated regression scope.
No unchanged decoder suite, full product gate, mutation score or benchmark was repeated.

## Binding, commands and continuation

Permanent sources/evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Outputs: D:/NeNeCommander/outputs/search-preview-20261203.
Current source: app-terminal-source-523. Original521/522 and earlier516 remain immutable.

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 521 -Source app-terminal-source-521
- The same build command for522 and523 with matching source directories.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 522 -Attempt 522-terminal-content-original
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-terminal-524.ps1
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-terminal-525.ps1

The existing per-run stage records retain exact executable/arguments/start/end/exit and
apphost hashes.525 verifies3507source observations across four complete input inventories,
two clean builds, three exact source-delta edges,24nonself DLL reference/consumer pairs,
14original/current raw process records and1787unchanged accepted product inputs. No owned
executable remains; product diff is0. Original521 is not counted as a clean build.

Independent read-only526 verifies877current hashes, all13successful branches/results and
source/lifetime behavior with no mandatory correction within this scope.525 is root-reviewed.
Successful unchanged reader/native/pure-classifier proof is reused; previous452 timing does
not measure later typed composition. This unit does not settle numerical defaults.

Next reconcile a precise port/outcome/payload ownership proposal against actual layer and
conformance rules, then practical first-release formats and remaining acceptance choices.
Canvas consultation, physical input/IME and final atomic product migration remain open.
Continue until hide Stop; preserve all unfinished536 sources/output and original failures.
ADR0097 stays proposed, and no cleanup or new Preview acceptance is implied.
