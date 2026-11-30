# Directory merge handoff — November 29, 2026

Superseded on November 30 by hide's resumption instruction; see [the current handoff](2026-11-30-directory-merge-handoff.md). The stopped record below remains historical evidence.

Status: STOPPED at hide's 23:45 JST request. The in-flight eight-case verification
129 and closing static check 130 completed. No verification remains running. Do not
resume implementation, testing, mutation, publication or cleanup automatically.
Resume only on hide's instruction. This supersedes all earlier running statements.

## Checkout and authority

- Task: `D:/NeNeCommander/worktrees/issue-560-directory-merge`.
- Branch: `feat/560-directory-merge`; pre-closing HEAD 10688dc.
- Read `closing-save-135.json` / local HEAD for the normal-hook closing commit.
- Main: `C:/Users/info/WORKS/NeNeCommander`, 75d22c9, remains separate.
- Evidence root: `D:/NeNeCommander/evidence/directory-merge-20261129`.
- Output root: `D:/NeNeCommander/outputs/directory-merge-20261129`.
- Keep the corresponding November 28 evidence/output roots as well.

Issue #560 and accepted ADR-0096 cover the local directory-merge continuation.
hide chose selective Move: delete only verified selected entries; retain skipped
entries and required source directories. Proposals 26 and 34 received separate
explicit approval after automatic application refusals. Their exact scope is not
standing approval for publication. No additional Preview is authorized.

Public push/draft PR was automatically rejected earlier because publication authority
and remote ownership/privacy were unestablished. No public PR exists for this task
and no workaround was used. Finish concrete local acceptance before resolving that
hold. Do not reuse permission from unrelated release or overwrite work.

## Invariant and implementation

One FileOperationGateway/TransferExecution, original continuation/directory plan,
Windows local I/O boundary, native tree-copy route, verifier and nonrecursive
VerifiedSourceDeletion remain canonical. Complete batch reservations prevent artifact
candidates from aliasing another selected source/target/member. Original full/stable
source facts never refresh after disclosure; exact overwrite/Skip choices remain
fixed. Undecided targets can be freshly disclosed through the existing continuation.
Uncertain or retained source entries cannot be deleted. Completed child effects,
uncertain creations and owned artifacts survive later refusal or cancellation.

UI/result projection, recursive/retained wording, three locales and normative
reconciliation are implemented. Exclusive File.Copy retains existing stream/metadata
behavior, with explicit uncertainty before the call. Overwrite uses the existing
awaited held-handle preparation/recovery route. Independent review's earlier source
identity, ADS-loss and omitted-root-receipt issues were corrected; final feature
acceptance is still pending.

## Last completed proof

- Application 63: 559 successes, 938/938 branches (100%). Application 68: Complete
  mutation 95.65% at the unchanged 95% threshold; normal restoration/input match.
  Five later test newline fixes have exact syntax-preserving mapping 97.
- Presentation 75/76: 43 tests, 73/76 branches, result-facts mutation 94.03% at 90%.
  Reuse ledger 80 maps the other six unchanged owners from 29/24; no combined score.
- Native coverage 64: 1,076 successes/seven opt-in live-WSL skips; 1,192/1,306 branches
  (91.2711%). Later native test changes require final scoped reconciliation.
- Native 45: FAILED 76.7582049564635%, 1,146/1,493, 90% required; about 94m48s.
  Product inputs have not changed since that run. All original failures remain.
- Diagnostics 104/111/121 are restricted failures, never final 29-owner proof.
  Latest 121 takes 1,281.397287s, reports 32.29%, restores normal consumers and matches
  all fixed inputs. Exact ledger 125 matches all 347 original residual tuples:
  152 detected, 134 survived, 61 uncovered. Do not create a synthetic whole score.
- Test-only corrections since 98: 117 new cases/18 new files and 35 strengthened
  existing cases/ten files. 126 passes 32 cases after ten new/22 strengthened cases.
- Closing 129: zero-warning/error native build, eight affected test rows pass without
  skips. Two structural test extractions preserve all assertions and product inputs.
- Closing 130: format passes; the two new complexity findings from 127 are resolved.
  Complexity Inspect exits 1 only for the original Help nesting 4/3 finding. Keep
  that separate, not waived. Original 127 remains preserved.
- CodeQL 67/73: canonical buildless 164 rules/zero findings, 1,530 exact C# archive
  hashes, 1,739 fixed inputs. Six dependency-restore failures/eight unresolved types
  remain in the log; seven references supplied/hashed. Newer tests are not covered
  by that archive. No compiler-traced/remote/full-deep success is claimed.
- UI 20/21: 43 isolated WinUI checks per locale, actual preflight cancellation and
  display fixtures. No physical keyboard/IME or completed real native-host merge.
- Record-closure 30: 176 abstract/159 closed visible roots/zero failures for its exact
  earlier assemblies. No fresh final-assembly scan is claimed.

Normal consumers are restored. `closing-state-134.json` records final hashes,
process read-back and exact source changes since native 45/CodeQL 67. Preserve the
fixed manifest `closing-inputs-134.json`; workflow stage/new commit alone does not
invalidate unchanged evidence. A later build may change informational-version bytes,
so compare relevant inputs and actual normal consumers rather than stale DLL hashes.

Read-only reviews found no required correction in the earlier new boundary tests,
the reservation test (23:14:57), and prepared 122's ten cases (23:28:35). The scope
review (23:24:51) could not justify excluding old native owners as immutable successful
reuse units. Keep the final 29-owner scope; changed reservation/receipt consumers
cannot be dropped based only on unchanged method bodies. Later assertion/structure
changes and the completed final set need integrated review after resumption.

## Resume in this order

1. Read AGENTS.md, current PROJECT_STATE, ADR-0096, this handoff and the quality record;
   verify HEAD/status and no unrelated edits. Check the closing manifest and normal
   consumer state. No runner is still active; do not restart any old numbered run.
2. Inspect `original-residual-comparison-125.json` and original mutation reports.
   The ten cases/22 assertions added in 126 and structural extraction 129 have normal
   proof but no new mutation assessment. Diagnose only unresolved original locations
   and include all direct consumers, preserving exact prior tuples. Do not repeat
   successful unaffected proof or rerun all 29 owners after every test addition.
3. Add meaningful behavior/boundary evidence or justify simpler invariant-preserving
   code. The following candidates were investigated but NOT implemented at the stop:
   - WindowsDirectoryCopy direct CopyAsync outcomes: pre-cancelled, removable-drive
     refusal, denied source listing, changed source; an initially changed nested
     descendant must refuse with zero child receipts before root creation.
   - WindowsDirectoryCopyAdmission direct invalid inputs: drive-root target with no
     parent, nonlocal target, and foreign original directory absent from the plan.
     Public factories plus a fail-if-probed drive boundary can prove no native I/O.
   - WindowsLocalTreeCopy: directory/overwrite refusal, target-kind mismatch,
     source metadata changed during target observation, missing/extra membership.
   - VerifiedFileContent pre-cancelled held read/compare allocation: warm up and
     measure synchronous allocation before await, retaining token/exception proof.
     Do not add flaky timing probes or weaken duplicate safety checks for a score.
4. After focused defects are resolved, perform final selected 29-owner acceptance at
   the original 90% threshold, Complete level and unchanged canonical tool settings.
   Preserve old failures and input hashes. Restore and verify normal consumers before
   normal execution. Current runner has no reliable intermediate completed count;
   report measured elapsed time and known scope, never invented progress/ETA.
5. Reconcile latest native coverage, source/test/tool/dependency reuse and CodeQL;
   update final normal App composition. `run-final-composition-82.ps1` is prepared but
   unexecuted and guards on failed result 45. Prepare a new runner tied to the final
   successful native unit; do not bypass its guard or relabel 45. Reconcile public
   record closure/architecture/host proof only where changed inputs require it.
6. Complete final read-only independent review and exact evidence mapping, then save
   via normal local hooks. Publication/main integration remains a separate unresolved
   authorization step after the concrete accepted result. No new release is requested.

Testing cadence: hide objected to blanket repeated proof on November 28. Run changed
behavior/direct boundaries once and reuse unchanged successes. Three adversarial
repetitions are not a per-stage rule. No threshold lowering, exclusion, failed-result
suppression or combined partial mutation score is permitted.

## Exact closing commands and evidence

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261129/run-native-boundary-129.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261129/run-native-static-130.ps1
```

Both completed; do not rerun merely to resume or commit. Exact expanded dotnet commands,
times and results are in `native-stages-129.json`, `native-format-130.json` and
`native-complexity-stage-130.json`. The closing local commit uses normal Commit-mode
conformance/security checks; its exact command/result are in `closing-save-135.json`
and log. No product tests are started by the closing documentation save.

Preserve all original build, fixture, static, CodeQL and mutation failures. The
[quality record](../quality/2026-11-28-directory-merge.md) and
[daily report](../reports/2026-11-29-directory-merge-daily-report.md) index them.
Pre-closing report/handoff snapshots are `before-closing-131-*.md` under the evidence
root. Current source groups and all changed/untracked paths are in closing 134/135.

## Retention and cleanup

Keep the unfinished task worktree, both dated evidence/output roots, branches and
commits. Also retain the empty erroneous-script directory
`D:/NeNeCommander/outputs/directory-merge-20261199/static-119/temp` until final cleanup
inspection; 119 failed before formatting and that path is not product proof.

No cleanup is due and no rejected cleanup action awaits hide. After future acceptance,
main integration and permanent evidence retention, inspect absolute paths, ignored/
untracked files, unique artifacts, links and running references before cleanup.
Do not move or delete unrelated worktrees or the ordinary main/preview environment.

Closing save attempt 133 stopped at `git diff --cached --check` before any commit
or hook because one added test file had an extra blank EOF line. Its original log
and result remain. `closing-newline-134.json` records removal of exactly one CRLF
suffix from WindowsDirectoryCopyAdmissionBoundaryTests.cs; all preceding bytes and
syntax are unchanged. No behavior test is repeated. Final manifests/read-back use
134 and the normal closing save uses 135. This is closing whitespace hygiene only;
the stop and all unfinished technical acceptance remain in force.
