# Common search host and shutdown investigation — December 2, 2026

Issue536, proposed ADR0097. Standalone controlled-context proof; no feature activation.
The complete failure-preservation prerequisite still depends on separate Issue604.

## Invariant and scope

One common phase closes selection, query, preview, ordinary admission and reopening
before any cancellation or cleanup callback. The existing pane AsyncWorkOwner owns
submission through both persistent pump drains, final exact-context qualification and
one action admission. No await or external callback separates that final qualification
from admission. Escape remains the sole owned interrupt. Window Stop invalidates pending
selection, starts all three stops before awaiting any, retains individual outcomes and
runs settings finalization after actual cleanup. Successful final close requires all outcomes.

This combines the existing accepted owner and pump-source02 with a new synthetic host.
Candidate/source identity, availability and action/settings callbacks are controlled
fixtures, not CommanderSession or production validators/persistence. All entry and
continuations run through one controlled SynchronizationContext. Native UI/provider,
arbitrary concurrent public calls, bytes/latency and actual source/action integration
remain unproved. Diagnostic observations are retained outside the host; no memory bound
is inferred. Actual owner bytes initially match main de4f6b8 and prior601 evidence.

## Original results and independent review

Host-source12 passes15 cases/118 assertions. Source13 adds3 cases/32 assertions while
retaining identical host/pump code. Five single-site controls14–18 fail at the exact
intended assertions: callback admission, omitted drain, lost independent errors,
preview resume with held interrupt and omitted final context validation. These are
focused causal controls, not a Stryker score or a product acceptance gate.

Read-only independent review identifies four real gaps despite those successes:

| Gap | Original reproduction and observed result |
| --- | --- |
| Only the last Pane.Fault is returned | Source19/run19 and20 complete both ordinary and interrupt faults in opposite orders. The observer holds both; the returned Stop loses the first. |
| Empty AggregateException disappears | Run22 dispatches an action after a worker fault with zero retained errors; run23 permits close after the settings callback throws. |
| Payload cleanup OperationCanceledException is swallowed | Run24 dispatches after stale payload disposal throws while the request token is cancelled. The worker-cancellation catch also covered cleanup. |
| Canonical Stop overwrites one cancellation exception | Run21 invokes both throwing ordinary/Escape callbacks and completes both actual runs/disposals, but returns only the interrupt exception. |

Every original source/result is retained. Each reproduction child exits1 at its exact
specified assertion after zero-warning/error compilation; failures are not labelled as
passing product behavior. The earlier source02 pump success and12/13 host successes do
not establish these newly exposed boundaries.

## Corrected experimental host and pump

Immutable source25 makes three scoped corrections:

- Expected worker cancellation is caught only around the worker await. Payload cleanup
  exceptions, including OperationCanceledException, enter the existing lane fault path.
- Empty aggregates are retained as exceptions; nonempty aggregates preserve their leaves.
- After pane drain, Stop consumes the full existing observer record as well as Stop and
  final fault outcomes. Fault remains the existing last-fault latch, not a history API.

Run25 passes41 cases/10,320 assertions:23 host cases and18 directly affected pump cases.
Ten thousand checks belong to the single bounded burst scenario. The selected rerun is
needed because shared pump/host fault handling changed; unrelated ranking suites and
product suites are not rerun. Build has zero warnings/errors. Read-only follow-up review
requires no additional correction within this scope.

The canonical dual-cancellation reproduction21 is deliberately outside run25's passing
scope and remains a required correction. It is neither waived nor replaced by a weaker
threshold. Issue604 now owns the product fix; do not claim completed host shutdown until
its corrected owner is accepted and composed into this experiment with fresh input proof.

## Execution and evidence

Permanent root: D:/NeNeCommander/evidence/search-design-20261202.
Generated output: D:/NeNeCommander/outputs/search-design-20261202.
The retained run-pump-02.ps1 takes Attempt, Source, SelectedCase and ExpectedExit.
Exact expanded commands, timestamps, exits and stdout/stderr are in stages12–25 and
matching logs. Representative invocations:

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump-02.ps1 -Attempt 12 -Source D:/NeNeCommander/evidence/search-design-20261202/host-source-12
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump-02.ps1 -Attempt 13 -Source D:/NeNeCommander/evidence/search-design-20261202/host-source-13 -SelectedCase 'host-guard-recorded,host-dispatch-recorded,host-cleanup-reentry'
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump-02.ps1 -Attempt 21 -Source D:/NeNeCommander/evidence/search-design-20261202/host-reproduction-19 -SelectedCase owner-two-cancel-faults -ExpectedExit 1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump-02.ps1 -Attempt 25 -Source D:/NeNeCommander/evidence/search-design-20261202/host-source-25
```

Control metadata14–18 and reproduction metadata19–24 state each exact case/expected
message. host-readback27 verifies all14 input sets (17–19 inputs each), unchanged
baseline/pipeline/project dependencies and actual owner bytes. independent-host-review26
records both read-only reviews. No process from these finite experiments remains.

Automatic review initially refused the new remote defect Issue for lack of explicit
approval of its exact public body/destination. publication-hold26 and proposed-issue26
retain that payload. hide subsequently explicitly approved and instructed continuation.
The connector then returned403; the same approved body was created using the existing
GitHub CLI as [Issue604](https://github.com/hideyukiMORI/NeNeCommander/issues/604).
The old publication hold is resolved, not a pending cleanup or approval request.
Product evidence lives separately under stop-faults-20261202; no product fix is claimed
by this design report. The search branch remains documentation-only and unpublished.

## Remaining work

After the canonical owner correction, reconcile the common host with its exact inputs.
Then connect real source/action validators and qualified dispatch; resolve32767-unit
history versus4096 helper labels, complete text/preparation/work/retained bounds, shared
preview encoding/format/native lifetime/allocation, and input/focus/design handoff.
Keep ADR0097 proposed and536 open. Preserve all unfinished work and unique raw evidence.

##21:42JST local corrected-owner composition

Issue604 technical proof is complete and saved locally as3ae2a0f. Its owner bytes are
permanently bound to stop-faults-20261202/source-11; publication/main integration remains
pending a separate explicit approval after automatic review rejected code/document push.
Issue-body approval is resolved; publication-hold18 records this distinct new refusal.
No alternate publication attempt was made. The corrected local source can be tested
without claiming accepted-main integration.

Source30 replaces only ActualAsyncWorkOwner and reinstates the exact original21 dual
cancellation case in the fixture. Host/pump behavior is unchanged from source25. Run30
passes42 cases/10,324 assertions, build zero warnings/errors. Run-pump30 binds the owner
to permanent verified source11 rather than a changing working main. Existing pure
ranking proof is not repeated outside the directly consuming host/pump selection.

Source31 adds one common-shutdown case with no host/pump/owner behavior change. It holds
ordinary, Escape, ranking and preview work; all four cancellation callbacks fail and
attempt reopening/admission/Stop reentry. Settings waits for every actual drain, then
fails independently. Run31 passes the new case with34 case assertions plus one runner
selection guard. Exactly nine original exception objects survive once: two pane
cancellations, two pane worker faults, two ranking faults, two preview faults and one
settings fault. Failed close remains closed to admission and cannot succeed or reopen.
The held Escape is deliberately injected through the canonical owner; this is not
proof of production Escape/input mapping.

Control32 differs from source31 only by restoring the old main owner. It builds clean,
then fails at the exact nine-error assertion: only eight objects remain and the missing
object is the ordinary cancellation failure. This is retained original-defect detection,
not a passing product outcome or a mutation percentage. Readback33 verifies all three
input sets and source deltas. Source30's42 cases plus the new source31 case are distinct
units whose unchanged behavior dependencies justify reuse; no whole-suite rerun.

Exact new commands:

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump-30.ps1 -Attempt 30 -Source D:/NeNeCommander/evidence/search-design-20261202/host-source-30
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump-02.ps1 -Attempt 32 -Source D:/NeNeCommander/evidence/search-design-20261202/host-control-32 -SelectedCase host-nine-independent-failures -ExpectedExit 1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261202/run-pump-30.ps1 -Attempt 31 -Source D:/NeNeCommander/evidence/search-design-20261202/host-source-31 -SelectedCase host-nine-independent-failures
```

These extend controlled local composition only. Actual source/action validators,
CommanderSession/settings, native preview, bounded allocations and design/input still
remain. ADR0097 is proposed and536 stays open. No new independent review was needed
for this test-only extension of the already reviewed implementation.

##21:54JST accepted owner and cleanup reconciliation

Explicit approval resolved604 push hold18. PR605 and completion PR606 are merged;
main9ba16ec includes the exact product owner and the continuing publication authorization.
Completion-cleanup27 in stop-faults evidence confirms original604 worktree/output absent,
all6,176unique raw/generatedfiles permanently retained, branches/commits preserved and no
cleanup pending. New source30/31 owner bytes exactly match accepted main and permanent
source11; no implementation/runtime dependency changed, so successful local cases are reused.

Readback35 maps older manifests' main-owner path to the exact preserved source25 owner
bytes after main moved. Original manifests/results are unchanged. Control32 retains its
old owner and expected failure; its original dependency is likewise preserved by that map.
Product source/test/tooling in the search branch now equals main; remaining search delta
is documents only. This resolves the canonical-owner prerequisite, while actual selection/
action/native/input/numerical/visual integration remains unproved.
