# Search coalescing pump investigation — December 2, 2026

Issue: #536. Status: standalone design proof complete for the scope below;
ADR-0097 remains proposed and the picker/preview feature remains unfinished.

## Invariant and mechanism

Each lane owns one persistent `AsyncWorkOwner` pump, including its idle wait.
It stores at most one active request and one replaceable latest pending request.
Exact request identity, which carries its captured source, authorizes installation.
Retirement precedes cancellation callbacks. The actual worker, stale payload and
request-token cleanup finish before the next request starts. Stop removes current
and queued authority, cancels the active request once and awaits canonical ownership.
A shared terminal Stop task is reserved before reentrant callbacks.

This is an experimental coordinator, not a production implementation or new approved
mechanism. The actual accepted AsyncWorkOwner is copied without changes from main
`de4f6b849a27153504c5374294a47247eebbb21c`; its SHA-256 is
`EC890712FC23D9D8BB3BC7EDEABD165BFCE37FF5271C30E71FD6E80BB68E8036`.
The original pipeline, cursor and captured-source types are unchanged from experiment87.
The two normal Application/Domain assemblies are the permanently preserved601 inputs.
The ordinary-command/Escape contract is unchanged. No product file is implemented here.

## Results

Attempt01 restores successfully but fails compilation with CS0111: the new diagnostic
Check name collides with the retained baseline. Source/logs/manifest01 remain intact.
Source02 changes only that diagnostic name in three new files. It does not change the
lane, ranking algorithm or canonical owner. Restore/build/run02 exit0; build reports
zero warnings/errors. Eighteen cases pass10,155 assertions (including one case-selection
check);10,000 assertions are the explicitly bounded burst, not independent scenarios.

| Case | Observable result |
| --- | --- |
| 10,000 offers while one worker is held | Exactly two workers eventually start: original and final request; only one active cancellation; all three cleanup stages precede the second start. |
| A/B/A and equal-text source replacement | Old completion cannot install into the new exact request/source. |
| Cancellation callback reentry | The callback's newer request wins; the outer transition cannot overwrite it or cancel twice. |
| Stop inside a work factory | Starting request is cancelled/owned, repeated Stop returns the same task, reopening is refused and drain waits. |
| Payload and request cleanup reentry | Later cleanup input wins; a completing request cannot be recancelled. |
| Stale worker, cancellation, payload and request cleanup faults | Admission closes; the actual work still drains and the original exception is retained. |
| Stop with held active and latest pending; idle Stop | Pending work never starts; idle wait wakes; canonical owner token disposes once. |
| Two independent lanes | Ranking publishes while retired preview is held; both cancellations occur before waiting for either lane. |
| Two independent failures | A rank-cancellation failure cannot skip preview cancellation; both failures are individually retained after both real drains. |
| Actual ranking pipeline | First request cancels, final request completes all100 candidates with exact request/candidate identities and stable order. |
| Expected cancellation and foreign payload | Expected cancellation advances to latest; a foreign result is disposed and refused. |
| Synchronous factory reentry | A scheduling yield between requests prevents one chain from consuming the whole context turn. |

The harness uses one controlled SynchronizationContext and explicit completion barriers.
The20-second watchdog only fails an unfinished diagnostic. There are no sleep-based
correctness decisions. Instrumentation lists intentionally retain test observations
outside the lane; this is not a whole-object-graph or live-memory bound.

## Causal negative controls

Four immutable source copies change one lane site each. Each control restores/builds
with zero warnings/errors and its selected child exits1 at the exact intended assertion.
The parent checks both that exit and the expected diagnostic, not any generic failure.

| Attempt | Deliberate defect | Selected case / required diagnostic |
| --- | --- | --- |
| 03 | Compare query text instead of exact generation | aba-stale-result / Old A must not publish into new A generation |
| 04 | Start an extra unowned worker per input while busy | burst-latest-10000 / Burst must retain exactly one active and latest pending request |
| 05 | Cancel before publishing replacement authority | cancel-reentry / Cancel callback replaces pending without recancelling |
| 06 | Omit canonical owner Stop await | stop-held-latest / Stop neither starts queued request nor abandons actual work |

These are four focused diagnostic controls, not Stryker coverage or a mutation score.
The deliberately faulty child processes terminate at failure; they access no UI,
provider, user file or native payload. No previous successful suite was rerun.

## Exact execution and retained evidence

Permanent root: `D:/NeNeCommander/evidence/search-design-20261202`.
Generated root: `D:/NeNeCommander/outputs/search-design-20261202`.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump-02.ps1 -Attempt 02 -Source D:/NeNeCommander/evidence/search-design-20261202/pump-source-02
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump-02.ps1 -Attempt 03 -Source D:/NeNeCommander/evidence/search-design-20261202/pump-control-03 -SelectedCase aba-stale-result -ExpectedExit 1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump-02.ps1 -Attempt 04 -Source D:/NeNeCommander/evidence/search-design-20261202/pump-control-04 -SelectedCase burst-latest-10000 -ExpectedExit 1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump-02.ps1 -Attempt 05 -Source D:/NeNeCommander/evidence/search-design-20261202/pump-control-05 -SelectedCase cancel-reentry -ExpectedExit 1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump-02.ps1 -Attempt 06 -Source D:/NeNeCommander/evidence/search-design-20261202/pump-control-06 -SelectedCase stop-held-latest -ExpectedExit 1
```

Each stages-NN.json has exact expanded dotnet arguments, start/end timestamps and exits;
restore/build/run stdout and stderr are preserved. inputs-NN.json binds15 inputs per
attempt. readback08 matches all90 entries, including the unchanged owner and both DLLs,
and records the current runner hash. Source01/02 and all four control sources remain.
Runner02 adds DOTNET_GENERATE_ASPNET_CERTIFICATE=false after the initial dedicated CLI
home emitted a first-run development-certificate installation notice; no trust command
ran. This is an environment side effect of first-run dotnet, not product behavior.

The first multi-file save was not executed because automatic approval timed out. Its
response permitted one retry; the narrowed save succeeded. Initial plain git rejected
ownership, so reads/writes use command-local safe.directory without global changes.
rg is absent in this shell; bounded PowerShell reads were used. An unprivileged process
inventory was denied; a later authorized name/path read found no search/product runner.

## Main reconciliation and remaining limits

The design branch imports accepted main de4f6b8 using an ordinary merge. Only
PROJECT_STATE conflicts: both chronological histories are retained. The staged product,
test, tooling and workflow inputs match accepted main; search-specific changes remain
documentation only. PR603/main de4f6b8 and completion-main-cleanup-53 supersede the old
601 publication hold: its documentation worktree is already removed and no cleanup
request remains. The imported source needs no repeated product suite merely for this
merge. Current document/link/diff and normal-hook evidence is recorded separately.

This proves controlled serialized entry and continuation behavior over real Task/CTS
and the accepted owner. It does not prove arbitrary concurrent host calls, a live WinUI
Dispatcher, common host stopping/selection phase, real action validators or atomic
handoff, provider/native payload lifetime, real-time latency, peak bytes, or numerical
product defaults. Two lane calls in the fixture do not establish the common host phase
against reentrant cross-lane admission; that remains a required integration case.
No independent agent review is claimed for this increment; source inspection and the
four explicit negative controls are the review evidence. The earlier independent
reviews keep their original scope only.

Next: connect the persistent pumps to the proposed common selection/quiescence owner,
prove cross-lane callback refusal and actual source/action qualification, then resolve
label bounds (4096 helper versus32767 canonical history), encoding/format/native limits,
and the design/input/focus handoff. Do not accept ADR0097 or close536 from this experiment.
No product build/test, full/deep CI, public push, PR, new Preview or task cleanup runs.
The unfinished search worktree and all unique experiment artifacts remain retained.

## Later common-host correction

[Host shutdown evidence](2026-12-02-search-host-shutdown.md) supersedes the original
source02 success for payload-cleanup cancellation faults. Independent review reproduces
that gap in24; source25 separates worker cancellation from cleanup and passes the18
impacted pump cases with23host cases. All original results above remain unchanged.
Canonical dual-cancellation exception loss is tracked separately by Issue604 and is
not included in source25's success. Search remains unfinished/proposed.
