# Independent work-fault retention — December 7, 2026

Issue: [617](https://github.com/hideyukiMORI/NeNeCommander/issues/617).
Status: product integrated and raw evidence retained; closing documentation and clean worktree removal follow.

## Problem and invariant

Search536's controlled ordinary/Escape callback investigation exposed a main defect:
AsyncWorkOwner.RecordFault replaced its previously observed failure when the other
already-admitted run faulted. Both callbacks ran, but the final Fault lost one cause.
The separate main-based reproduction uses unchanged owner c36cd39c from main6606e75.

The existing owner remains the only mechanism. Under its existing lock, keep the
first exact exception and aggregate a later independent run defect with that object.
Per-run observer arguments remain unchanged. A multi-failure task retains its own
aggregate; it is not flattened or mistaken for another independently admitted run.
The first fault still closes admission. A successful/cancelled sibling cannot replace
or wrap the fault. Stop still drains observation and disposal; worker defects remain
in Fault/the observer, while cancellation-callback failures retain their Stop outcome.
No second registry, dispatch route, API shape, recovery policy or dependency is added.

## Selected proof

| Unit | Result |
| --- | --- |
| Original02 | Locked restore and build pass with zero warnings/errors. Four dual-failure cases fail at the intended lost-first-fault assertions, in both completion orders and with single/multiple task failures. Four success/cancellation sibling cases pass. Original bytes/TRX remain. |
| Correction03 | 78 selected cases pass, zero skips: all AsyncWorkOwner cases and direct WindowShutdown/OtherPaneNavigationHost boundaries. Build has zero warnings/errors. Owner96/96 branches; changed RecordFault10/10. |
| Static04/05 | Owner format verification passes. New-test verification rejects only LF line endings; formatter05 changes only LF to CRLF. Canonical CS-013 inspection passes with zero findings in1579sources (2227types/14655members), retaining15216unresolved invocation observations. |
| Binding06 | All1788inputs match, allowing only the proved newline-only test change. Exact tested source03 is retained. Three normal Domain/Application/Presentation consumer DLL pairs match. Changed method6logical lines/cognitive3/nesting1; new tests39/26lines, cognitive9/6, nesting2. |

Explicit barriers, not sleeps or timing assumptions, control both completion orders.
The tests also prove both individual notifications, rejection after the first fault,
Stop waiting for the sibling, exactly two disposals, reference release and repeated
Stop task identity. There is no native input or user-file access.

This is a retained-state correction inside one locked method. Focused failure and
consumer proof establishes its impact. No App/native UI/provider/dependency change,
full/deep CI, all-layer regression or mutation is selected. The original red test
already detects the old assignment; no mutation score is claimed. A complete repository
complexity measurement is tool output, not a full product gate or resolved call graph.
No threshold, exclusion, baseline, waiver or test suppression changes.

## Commands and evidence

Permanent evidence: `D:/NeNeCommander/evidence/concurrent-work-faults-20261207`.
Output: `D:/NeNeCommander/outputs/concurrent-work-faults-20261207`.
Worktree: `D:/NeNeCommander/worktrees/issue-617`.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/concurrent-work-faults-20261207/run-selected.ps1 -Attempt 02-original -ExpectedTestExit 2 -Restore
pwsh -NoProfile -File D:/NeNeCommander/evidence/concurrent-work-faults-20261207/run-coverage-03.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/concurrent-work-faults-20261207/run-static-04.ps1
dotnet format tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj --no-restore --include tests/NeNeCommander.Presentation.WinUI.Tests/AsyncWorkOwnerConcurrentFaultTests.cs
pwsh -NoProfile -File eng/measure-complexity.ps1 -Mode Inspect
pwsh -NoProfile -File D:/NeNeCommander/evidence/concurrent-work-faults-20261207/record-acceptance-06.ps1
```

The test filter is `FullyQualifiedName~AsyncWorkOwner|FullyQualifiedName~WindowShutdown|FullyQualifiedName~OtherPaneNavigationHostTests`.
Original02 and coverage03 stages retain expanded commands, start/end timestamps and
raw logs/TRX; selected test-reported durations are6.537s(original) and5.753s(fixed).
Static04 records its two verification commands and times. Formatter/metric05 lacked
elapsed-time capture; no duration is inferred from file timestamps. Its original
command, complete output and final source hashes remain. Incidental read-only attempts
encountered a sandbox process-query denial and missing Python command; neither affected
product proof or was retried as another process-inspection mechanism.

Initial03 was reused after the verified newline-only change. The subsequent test-data
correction below invalidates only its eight cases; no test is repeated merely for publication. The separate search536 failure evidence
remains and must be rerun only after composing this corrected owner into that experiment.
Search/ADR0097, design consultation, isolated native keyboard/focus/IME and release proof
remain unfinished and are not accepted by this correction.

## Final test-data correction and accepted inputs

Normal commit08 correctly rejects the new test's Boolean mode parameters under CS-002;
no commit or publication occurred. Explicit DynamicData now supplies the real first
UserIntent, original exception arrays and sibling completion action. The same eight
conditions and assertions remain. Build10 and format11 then reject three missing public
argument null guards under CA1062; all three are added without suppressions. Original
sources, failed commands and logs remain. Conformance11 passes112rules.

Final13 builds with0warnings/errors and passes only the eight changed cases,0skips;
RecordFault is10/10branches. The70unchanged cases from03 retain all relevant product/test
inputs and are reused. Earlier03's owner96/96 belongs to its original78-case source and
is retained as such; no synthetic coverage percentage combines03and13. Final14format
and canonical metrics pass:1579sources,2227types,14659members,0findings and15218unresolved
invocation observations. Final binding15 matches all1788inputs; the sole change from06
is this test file. The3normal product consumer DLL pairs match their accepted06hashes.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/concurrent-work-faults-20261207/run-coverage-13.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/concurrent-work-faults-20261207/run-static-14.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/concurrent-work-faults-20261207/record-final-15.ps1
```

13/14stage records retain exact expanded commands and start/end timestamps; final
build reports9.11s, test reports9.952s, format18.516s and metric26.233s. These are engineering
run durations, not product latency or an ETA. The final guard/case correction changes no
product input. Normal-hook save and final exact-diff review still precede publication.

## Integrated product and permanent evidence

Normal save17 passes conformance112/security24/commit-message rules and records05543b3.
The GitHub connector cannot create PRs (403Resource not accessible by integration); the
same authorized payload uses the existing CLI. Draft/readiness/exact-head merge receipts
18-20 confirm [PR618](https://github.com/hideyukiMORI/NeNeCommander/pull/618) integrated as
mainc28fe0ac5b5b9cd5243dc16d503f1199fcea5424 at09:59:14JST, exactly tree-equal to accepted
05543b3. Local main is synchronized clean; Issue617 is closed. Root review20 checks the
published7-file diff and all1788inputs. No successful behavior test was repeated for
publication; no automatic approval rejection or additional CI is involved.

Retention21 preserves all1522raw/generated files/423119807bytes through10checked
same-volume directory renames to
`D:/NeNeCommander/evidence/concurrent-work-faults-20261207/completed-raw-21`.
The original output and9ignored build directories are absent. Preflight records0links,
0active references,0external search build references and no unsaved/untracked work.
Original failures, source snapshots, reports and binaries remain; old-to-new prefixes,
file counts and byte checks are in retention-moves-21/retention-result-21. Historical
commands/paths above are immutable evidence references, not directions to rerun them.

The clean617worktree is used only for these closing documents, then removed after their
normal PR integration and bounded path/content/reference preflight. Keep both source
branches, commits, permanent evidence and unfinished search536/other work. The removal
receipt under this evidence root is the final task-cleanup record. No cleanup hold exists.
The next work is composing the corrected main owner into search536's dependent callback
unit; this product completion does not accept search/ADR0097/design or native input.
