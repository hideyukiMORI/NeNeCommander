# Typed drain consumers — December 7, 2026

Issue: #536 lifecycle design review.
Status: isolated proposal evidence; no product implementation or ADR acceptance.

## Problem and proposed boundary

The current selection lane rethrows Owner.Fault after Stop. The current selection host
collects pane.Fault after its drain. Repeated collection can make an already observed
worker defect become a new defect in an outer owner. This trial carries the proposed
WorkDrainState through the actual selection callers instead. It keeps independent
cancellation/finalization exceptions on the existing cleanup exception path.

This follows the [contract comparison](../design/2026-12-07-async-work-lifetime-contracts.md).
The core is the retained-run / typed-result candidate accepted for comparison in98,
not the full three-class extraction105. The ordinary/Escape admission policy, real
completion barrier and fatal observer semantics are unchanged by this consumer trial.

## Actual sources included

The isolated assembly compiles all201 current Presentation sources, replacing the
owner/shutdown files with98's candidate and adding WorkDrainState. It compiles20 selected
existing test/fixture files, one explicit assertion adapter and one new boundary-test
file. Domain/Application are the normal existing binaries; there is no reference to the
normal Presentation DLL. Repository product/test/dependency inputs remain unchanged.

The five selection callers are copied actual sources, not a rewritten scheduling model:

- SelectionWorkLane returns its owner's terminal state without a post-drain Fault throw.
- SelectionWorkFaults awaits both supplied typed drains, retains independent cleanup
  failures and combines their worker-observation states through WorkDrainState.Combine.
- SelectionWorkLanes uses that existing exception boundary and checks retained cleanup
  failures before returning the combined state.
- SelectionActionCoordinator cancels pending submission or returns before ordinary
  dispatch when a drained worker defect is reported.
- CommanderSelectionHost combines pane/lane results, finalizes once, retains independent
  cleanup failures and returns the terminal state without adding pane.Fault again.

The existing fault collector still owns cleanup causes. No global notification history,
delivery flag, scheduler or second production owner is introduced. This is a deliberate
change to terminal result semantics. It is not compatible merely because Task<T> can be
assigned to Task.

Intentional result discards are restricted to cleanup-only paths: CancelOpenAsync,
CompleteCancellationAsync, and the ordinary movement path that drains unavailable lanes
and immediately returns. None proceeds to dispatch. A future consumer must not upcast
the terminal task and then continue an action without checking its state.

## Selected verification

| Evidence | Result and reuse boundary |
| --- | --- |
| 108 | Original actual sources, selected fixtures and two current App source files retained before editing |
| 109a–c | Exact source/test transformations retained. Existing failure assertions move to actual owner/observer causes while retaining cause identity, notification and disposal checks |
| 110 | Fixed dependencies restore; build0warnings/errors. Four affected existing test classes:28passed,0failed,0skipped. Build15.094s; test process9.929s, runner2.705s |
| 111 | All230 existing source/configuration inputs and the28-case DLL/PDB/TRX retained before new tests |
| 112/113 | Nine additional cases:8passed and1failed. The failing test expected SelectionClosed after explicitly stopping the host, which correctly produces SelectionStopped. Original source/DLL/PDB/TRX retained |
| 114/115 | Only that test's observation order changes: assert SelectionClosed before Stop and SelectionStopped after it. One changed case passes,0skips; build0warnings/errors. Build4.486s, test process2.449s, runner485ms |
| 117/118 | Unmodified canonical CS-013 engine inspects202 candidate Presentation sources:0findings,5unresolved observations. All5 are nameof expressions with no candidates or semantic diagnostics |
| 119/120 | Compile evaluation and portable PDB both match all224 current source inputs. All230 prior source/configuration inputs from111 remain identical. The sole new-test correction matches114 exactly. Both normal dependency pairs and2,024 repository engineering inputs remain unchanged |

There are37 distinct successful cases:28 unchanged successes from110,8 unchanged
successes from113 and1 corrected success from115. These are explicitly labelled reuse,
not a new37-case run or a combined coverage result.

The new cases cover all four combinations of terminal states, two missing-state guards,
ordinary dispatch refusal after a preview worker fails during drain, pending selection
cancellation without launch after the same failure, and independent pane cancellation
plus finalization failures. The action cases prove no new pane fault and exactly one
worker notification; the independent cleanup case retains both exact original causes,
one finalization and actual pane drain.

The adapted existing tests still check multiple worker causes, both ordinary/Escape
causes, resource retirement, reentry, exact generation authority and held work. Their
terminal expectation intentionally changes. Diagnostic source objects are still checked;
the tests do not weaken failure preservation to a state-only assertion.

## Failed preparation and limits

The first116 command construction failed before creating its script/output files. The
corrected script then omitted the helper's required EvidenceOutput property: build failed
with NETSDK1004 and created only four empty directories at C:/obj, C:/obj/Proof,
C:/obj/Proof/release and C:/obj/Proof/release/refint. Exact paths, creation timestamps,
zero files and zero links were verified; they were removed deepest-first without recursive
deletion. The receipt confirms all absent. No cleanup approval hold remains.117 explicitly
sets both output properties on D. The original helper build failure is retained.

119 completed input checks and copied the final snapshot but its JSON serialization
rejected integer dictionary keys.120 uses string keys and verifies every existing119
snapshot file by hash without rewriting it. No behavior test was repeated for recording
or helper-tool corrections.

Actual CommanderWindow / CommanderApplication result migration, full normal App build,
native close behavior, independent implementation Issue, replacement ADR and public-record
closure proof remain. The two copied App files are inspection inputs only. Recording
observers do not prove survival after production fatal notification. Full gate, CI,
coverage, mutation, timing guarantees and global exception deduplication are not claimed.

## Exact commands and retained evidence

Root: D:/NeNeCommander/evidence/search-preview-20261207.
Lab: D:/NeNeCommander/outputs/search-preview-20261207/lifetime-consumers-108.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-consumers-110.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-consumers-113.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-consumers-115.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-consumers-static-117.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-consumers-static-118.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/record-lifetime-consumers-120.ps1
```

Expanded arguments, cwd, timestamps and exits are in the corresponding stages/static JSON.
113 is the retained failed attempt, not a request to repeat it. Binding120 lists every
successful case and its source run. Final source/configuration/lock/DLL/PDB and all three
TRX files are in lifetime-consumers-accepted-119. Original108, successful111, original113,
exact109/114 transformations, helper116 failure and empty-output cleanup receipt remain.

No publication was attempted. The separate publication55 approval hold remains unanswered;
the previously rejected push/PR operation was not retried.
