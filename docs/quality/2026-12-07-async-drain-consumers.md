# Typed drain consumers — December 7, 2026

Issue: #536 lifecycle design review.
Status: normal Draft consumer migration verified under accepted ADR-0098; search remains unfinished.

The earlier sections retain the isolated proposal at its original time. The final section
records normal-project adoption after main Issue #620; it supersedes the earlier pending
core-implementation/ADR statements without promoting the search feature to acceptance.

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

## Normal Draft adoption after main Issue620 — December 7, 17:10 JST

Issue620 is complete through PR621/622, mainf63f2fc, with retained evidence and its completed
worktree removed. Accepted [ADR-0098](../adr/0098-terminal-drain-state-and-run-ownership.md)
is imported exactly. Main reconciliation183 preserves both PROJECT_STATE histories; its
only other conflict was the proposed versus accepted ADR0098. All main product/test changes
merge together. The three core lifecycle sources are byte-identical to accepted main.

Migration184 adopts the same five selection product files and seven test/helper files from
the verified consumer candidate. Six generic state-combination/null cases are omitted from
the new SelectionDrainStateTests because accepted main WorkDrainCombinationTests owns them.
The three remaining selection-specific method bodies are unchanged. Existing failure tests
now inspect the typed result and original observed causes, preserving identity, notification,
held work and finalization assertions. No defect is silently converted into successful action.

The invariant is one owned lifetime through actual completion and one terminal control result.
SelectionWorkFaults preserves independent cleanup exceptions; WorkDrainState.Combine remains
the only state combination rule. Submit and nonmovement Ordinary check the result before
continuing. CompleteCancellationAsync, CancelOpenAsync and the unavailable-lane movement path
discard the result only while terminating cleanup. Remaining Fault reads are live admission
or diagnostics, with no post-drain reconstruction. App still uses the existing pane owner;
this migration does not connect or activate the search host in the normal window.

The normal assembly boundary changed from the isolated combined product/test prototype,
so31selected cases run once against the actual Presentation producer and owning test assembly:
28existing consumer cases plus3selection-specific cases. They all pass,0failed/0skipped.
This is a31-case normal run, not a reclassification of the37-case isolated evidence above.

| Unit | Result |
| --- | --- |
| 185conformance | Existing Commit mode passes112rules;28.509s |
| 185App | Locked restore2.653s, actual Release build40.242s;0warnings/errors |
| 185owning tests | Locked restore2.208s, Release build7.003s;0warnings/errors |
| 185behavior |31passed/0failed/0skipped;5.799s process,1.917s runner |
| 186format | Relative project arguments with Release configuration load actual workspaces;5product/7test sources; both exit0,11.553s and19.507s; no source changes |
| 187binding |2,027current engineering inputs,1,176handwritten Compile/PDB sources,7normal producer/consumer pairs and all31TRX outcomes match |
| 187metric reuse | Five changed product files are byte-identical to118; all canonical engine hashes match. Reuse that selected source result only, without a new whole-assembly claim |

Binding187 retains17source files, six normal DLL/PDB pairs and the TRX in
D:/NeNeCommander/evidence/search-preview-20261207/selection-drain-accepted-187.
There are no source substitutions. Generated PDB entries are retained but not all checked
against generated files. Actual App/build correspondence does not imply native execution.
Main's core behavioral/branch/mutation evidence remains separately accepted in Issue620;
no successful test is repeated merely for merge, format, recording or local save.

Exact commands:

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-selection-drain-normal-185.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-selection-drain-format-186.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/bind-selection-drain-187.ps1
```

All exit0. Expanded commands, cwd, start/end/duration and source hashes are in185–187.
Original isolated failures remain retained. The final root review188 records the result-use
inventory, accepted-core correspondence and merge review. Normal local save189 uses existing
commit/message hooks; its receipt is authoritative for the resulting commit and hook result.

hide approved the fixed new-Issue174 payload; Issue620 publication/integration is complete.
Earlier research publication139 remains separately held for exact11d3397/body139 and does
not include this later HEAD. No held Draft push/body update is attempted. Search/design/
ADR0097, actual window activation, native input and final feature/security adoption remain
unfinished. Keep all search work/output. No completed-task cleanup or cleanup hold is due.

## Host-dependent presentation completion — December 7, 17:53 JST

Final consumer review finds fourteen additional existing presentation cases that instantiate
and use the changed host/terminal contract: six query-caption cases, six command-projection
cases and two live observation cases.185's31cases and209's3render-owner cases did not cover
these presentation consumers.212 selects only those fourteen; unchanged pure caption/source/
observation transformations are excluded. The normal185 test DLL and three consumer hashes
match187 before execution.212 passes13 and fails1, with0skips; the raw failure is retained.

The failed ObserveWhenContentWorkerFailsProjectsDefectWithoutExceptionAsync still expects
Stop to rethrow AggregateException. That expectation belongs to the superseded contract.
The one-line correction invokes existing SelectionDrainAssertions.ObserveHostAsync: it verifies
TaskDefectObserved and actual owner notification before returning those observed exceptions.
The original identity assertion and post-stop hidden-preview assertion remain unchanged.
No production code, decoder, UI, dependency or new helper is introduced.

213 checks the changed file in the actual Release test workspace, builds only the owning tests
with unchanged project references, and reruns only that one corrected case. Format22.483s,
build10.932s and test2.452s all exit0; build has0warnings/errors,1case passes/0skips, runner421ms.
The current fourteen therefore comprise13unchanged212successes plus1corrected213success.
No old exception assertion is weakened into an unobserved success or used as current proof.

```powershell
dotnet D:/NeNeCommander/worktrees/issue-536-search-design/tests/NeNeCommander.Presentation.WinUI.Tests/bin/Release/net10.0-windows10.0.26100.0/NeNeCommander.Presentation.WinUI.Tests.dll --filter 'FullyQualifiedName~SelectionQueryPresenterTests.PresentWhenQueryChanges|FullyQualifiedName~SelectionQueryPresenterTests.PresentWhenWholeQueryRefused|FullyQualifiedName~SelectionCommandProjectionTests|FullyQualifiedName~SelectionObservationTests.ObserveWhen' --report-trx --report-trx-filename selection-presentation-212.trx --results-directory D:/NeNeCommander/outputs/search-preview-20261207/selection-presentation-212
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-selection-presentation-213.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/bind-selection-presentation-214.ps1
```

212's original nonzero test result and exact arguments remain in its plan/stage/raw logs.
213/214exit0.214 compares2,027engineering inputs with187: only that one test line changes.
All173handwritten test PDB sources match, five normal production DLL/PDB pairs remain identical,
and all7normal consumer pairs match. Original/final TRX, final test/source/DLL/PDB are retained
in D:/NeNeCommander/evidence/search-preview-20261207/selection-presentation-accepted-214;
original212test source and failure logs remain beside it. Successful185/209/203and unchanged
pure-projection evidence is reused. No product rebuild, full suite, CI or new native run.

This closes the identified missing presentation dependency proof for the accepted drain
migration; it does not accept ADR0097, activate search or remove the separate publication hold.
