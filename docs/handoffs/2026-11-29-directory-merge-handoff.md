# Directory merge handoff — November 29, 2026

## Active resumption — November 29, 18:39 JST

hide resumed this task by asking to continue from the daily report and handoff. This
active section supersedes the old stop below. Work continues in the same D-side checkout
from257d07e. The [quality update](../quality/2026-11-28-directory-merge.md#resumed-batch-reservations-and-original-object-identity--november-29-1839-jst)
records complete-batch reservations, source object identity and verification/deletion
admission corrections, original failures and selected proof09/11/13. The two old native
complexity findings and the new test-length finding are resolved; only the original Help
nesting finding remains. Narrow review of the last correction finds no additional required change; normal local save follows.

UI/result projection, three locales and normative reconciliation are now implemented.
Selected UI/result proof15-19 and isolated native host20/21 pass with the limits in the
quality record. Next: final affected-owner coverage/mutation/CodeQL and integrated
independent review; technical acceptance remains pending.
Use unchanged successful units without repetition. Do not infer final feature acceptance
from the focused results. The earlier publication hold remains; no new release is requested.
Keep the unfinished worktree and both dated output/evidence roots. No cleanup is due.

## Historical closing checkpoint

Status: stopped at hide's00:04JST request to stop at a good boundary and write the daily
report/handoff. Resume only on hide's instruction. The current focused test ended and
the closing static inspection completed; no ongoing product test or feature work is
intended. Do not continue automatically or start publication/cleanup from this handoff.

## Checkout and authority

- Repository:C:/Users/info/WORKS/NeNeCommander remains main75d22c9, with beta.6 published.
- Task:D:/NeNeCommander/worktrees/issue-560-directory-merge, branchfeat/560-directory-merge.
- Last completed implementation checkpoint before the closing batch is506bcfe. The
  normal-hook closing commit follows it; inspect local HEAD for its exact identifier.
- Issue#560 and accepted ADR-0096 authorize the local directory merge continuation.
  hide selected selective Move: delete only verified selected entries, leaving skipped
  entries and their required source directories. No further Preview is authorized.
- Publication hold: automatic approval rejected the earlier push/draft PR before any
  publication because authority and remote ownership/privacy were unestablished. No
  workaround occurred and no PR exists. Finish the concrete local result before resolving
  this hold; do not reuse earlier unrelated release/publication permission.

## Invariant and current implementation

One FileOperationGateway/TransferExecution, one original continuation and directory plan,
one local I/O boundary, one WindowsLocalTreeCopy route, one verifier and the existing
nonrecursive VerifiedSourceDeletion remain canonical. No uncertain/retained source is
deleted; original source facts never refresh after disclosure; exact overwrite consent
and completed child receipts survive every later failure.

Implemented and separately tested: immutable complete source trees, original merge
bindings, selected descendant mappings, owned child effects/artifacts, complete versus
planned directory coverage, native verification and selective nonrecursive deletion.
Native copy uses exclusive File.Copy for new files, preserving its existing ADS/metadata
behavior. It records uncertain creation before that call; only success or exact native
already-exists errors settle the creation fact. Cancellation is observed between native
exclusive calls. Overwrite uses its existing awaited held-handle preparation/recovery
route. Independent review's initial ADS-loss and omitted-root-creation findings were
corrected; there is no final review of the latest batch integration yet.

506bcfe adds TransferConflictTarget.ObservedTarget, exact derived target snapshots and
WindowsDirectoryTargetContinuation. Original container full identity, membership/kinds,
retained target-only members and approved overwrite/Skip choices remain fixed. Undecided
or redisclosed KeepBoth leaves may obtain a fresh displayed observation. The same issued
choice supplies copy-time and retained-target verification baselines; no original source
or approved container is refreshed.

The closing batch change adds ConflictSet.SourceTrees and TransferConflictSourceTrees,
migrates FrozenTransfer and conflict admission, and connects WindowsTransferBatchObservation
and WindowsTransferBatchIdentity through WindowsLocalTransferPreflight. All initially
observed selected directory roots survive the first question, including unconflicted
ones. All ordinary root names reserve before alternate names. Complete native batches
check source-tree/root containment, current native source objects and target aliases;
planning/scan/alternate allocation observes cancellation through the existing adapter.

The local preflight now advertises and can execute MergeContents in gateway tests. The
branch is still WIP, NOT technically accepted or ready to publish/use as a new Preview.
The conflict/result host and three shipped locales have not yet been updated for this
feature, and complete batch effect admission is unfinished as described below.

## Exact completed evidence

Root:D:/NeNeCommander/evidence/directory-merge-20261128.
Output:D:/NeNeCommander/outputs/directory-merge-20261128.
Run command prefix for each entry:`pwsh -NoProfile -File` with its absolute script path.

- run-target-continuation-74.ps1: Infrastructure39/Application83 pass;0skips and both
  builds0warnings/errors. Original73 IDE0046 failure is retained.
- run-target-continuation-static-75.ps1: format/conformance112 pass; original Help
  nesting finding only. This describes that checkpoint, not the later batch changes.
- run-batch-source-trees-76.ps1: Application34 pass/0skips/build0warnings/errors.
- run-native-batch-77.ps1: three analyzer style failures, corrected normally and retained.
- run-native-batch-78.ps1: build0warnings/errors;18 existing direct-consumer cases pass;
 8 new cases fail before product execution due to absent fixture parent directories.
- run-native-batch-79.ps1: only those fixture setups corrected; only the8 formerly failed
  cases rerun, all pass/0skips/build0warnings/errors. Reuse the18 unchanged successes.
- run-closing-batch-static-80.ps1: changed-file whitespace formatting succeeds; complexity
  Inspect exits1. NEW cognitive11/10 findings:WindowsLocalTransferPreflight.PlanTarget,
  WindowsTransferBatchObservation.RequireSelectedTargets. Existing Help nesting4/3 is
  separate. These new findings remain unresolved because this is the requested stop.

No new product test is started after79. The closing normal commit hook supplies
conformance/security checks; static80 deliberately does not duplicate them. Retain every
original failure/log/stage JSON/TRX. There is no coverage/mutation/CodeQL/full/deep/final
feature or native-host acceptance claim. Existing units are reused only after matching
the relevant production/test/tool/dependency inputs.

## Resume in this order

1. Read AGENTS.md, current PROJECT_STATE, ADR-0096 and this handoff; verify HEAD/status and
   no unrelated edits. Fix the two new complexity findings by responsibility, without
   weakening checks. Run only directly affected behavior if that refactor changes it.
2. Finish complete-batch effect reservations. Current WindowsTransferArtifactReservations
   is directory-plan-local; ordinary top-level overwrite retains its existing empty
   external reservation scope. A preparation candidate must also be barred from another
   selected root's planned future target/source/member. Carry the complete admitted batch
   reservations through the existing snapshot/plan path and retain artifact facts before
   rejecting any invalid receipt. Do not create a second execution/journal mechanism.
3. Complete adversarial preflight/effect review: cross-root path/object aliases, reserved
   alternates and artifact candidates, late target changes, multiple original trees,
   source substitutions during modal answers and cancellation boundaries. Reconcile any
   remaining strict-original versus freshly disclosed target observations. Do not infer
   complete batch safety from the8 newly passing gateway cases.
4. Add the existing conflict modal's merge/recursive scope and retained-item wording;
   project exact child outcomes, SourceEntryRemoved and CopyTargetCreationUncertain into
   the existing result surface. Cover all three locales and native callback/focus rules.
5. Reconcile FILESYSTEM_BOUNDARIES, COMMAND_MODEL, SECURITY_MODEL, GLOSSARY and old
   ADR-0039/0095 merge prohibitions only for the accepted scope. Select final shared-
   contract/native/coverage/mutation/CodeQL/host proof with exact input evidence and the
   unchanged thresholds; request full/deep only for a stated unresolved wider impact.
6. Obtain required independent read-only final review. Then resolve the publication hold,
   draft PR/main squash integration and evidence retention/cleanup. No further release.

Testing cadence:hide objected to blanket repetition at23:37. Changed behavior and direct
boundaries run once, with unchanged successes reused. Triple adversarial execution is
not a per-stage rule. Repeat only for an identified instability or formal final deep
acceptance. Exact excess timing through71 is recorded in the daily/quality report.

## Files and retained paths

Closing Application owners:ConflictSet.cs,FrozenTransfer.cs,TransferPreflightOutcome.cs,
TransferConflictSetValidation.cs and newTransferConflictSourceTrees.cs. Native owners:
WindowsLocalFileOperationAdapter.cs,WindowsLocalTransferPreflight.cs and new
WindowsTransferBatchObservation.cs/WindowsTransferBatchIdentity.cs. New focused tests:
TransferConflictSourceTreesTests.cs,WindowsDirectoryBatchTransferTests.cs and
WindowsDirectoryBatchRefusalTests.cs. See506bcfe for the earlier target-disclosure owner
changes and the[quality record](../quality/2026-11-28-directory-merge.md) for prior units.

Keep the task worktree, output and evidence roots listed above: unfinished/unpublished,
not technically accepted, with unique raw evidence. Do not clean them or unrelated tasks
at this stop. No rejected cleanup or hide-executed cleanup command is pending. After
future acceptance/integration, inspect absolute paths, ignored/untracked files, running
references, links and sole artifacts before normal D-side cleanup.

Daily report:[November28 overnight report](../reports/2026-11-28-directory-merge-daily-report.md).

Closing evidence: `closing-inputs-81.json` freezes 1,699 source/test/tool inputs.
`closing-save-82.log` and `closing-save-82.json` record the normal local commit,
its conformance/security hook result and final checkout/process read-back. The command
is `git commit -m 'feat(transfer): 完全事前確認の作業途中と再開地点を保存する (#560)'`.
This is an unpublished WIP checkpoint, not technical acceptance of the two pending
complexity findings or the incomplete batch-effect reservation boundary.
