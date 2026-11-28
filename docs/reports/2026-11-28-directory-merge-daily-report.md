# Directory merge daily report — November 28, closed November 29

Status: stopped at hide's request on November29,00:04JST. Resume only when hide asks.
No further implementation, product test, publication or cleanup starts after this closing
checkpoint. The final focused test and source-format/complexity check have completed.

## Outcome and boundary

Issue[#560](https://github.com/hideyukiMORI/NeNeCommander/issues/560) continues locally
under accepted[ADR-0096](../adr/0096-qualified-directory-merge.md), after Preview beta.6.
hide selected moving verified selected entries while leaving skipped entries and their
required source directories. No further Preview was requested.

The existing FileOperationGateway, transfer continuation/plan, Windows local I/O boundary,
tree-copy owner, verifier and nonrecursive source-deletion engine remain the sole route.
Original source trees and exact target decisions are immutable. A retained or uncertain
entry never grants source deletion, and earlier effects survive a later failure.

Saved work through506bcfe implements source observations and descendant planning,
owned child receipts, qualified verification/selective removal, planned native copy and
fresh disclosure of changed undecided targets. Native exclusive File.Copy preserves its
existing stream/metadata behavior; initial independent-review findings about ADS loss
and omitted new-root creation evidence were corrected. No mid-File.Copy cancellation,
complete ADS/ACL verification, atomic tree snapshot or rollback is promised.

The closing batch work extends ConflictSet/FrozenTransfer to retain all observed selected
source trees, including unconflicted roots. Native preflight now connects qualified merge
planning, reserves every ordinary root name before alternate allocation, rejects source
containment/object aliases and observes cancellation. This means MergeContents is now
advertised in this unfinished local branch. It is NOT technically accepted or ready for
publication; the shipped beta.6 and main remain unchanged. UI/localization and final
safety/acceptance work remain, including the two source-complexity findings below.

## Selected proof and original failures

Every command below is `pwsh -NoProfile -File` followed by the named script under
D:/NeNeCommander/evidence/directory-merge-20261128/. Scripts, exact arguments, start/end,
elapsed seconds, exit records, original logs and numbered TRX are preserved. These are
separate selected units, never a synthesized full/deep-gate or whole-layer result.

| Script | Recorded result |
| --- | --- |
| run-target-continuation-74.ps1 | Infrastructure39 and Application83 cases pass,0skips; both Release builds0warnings/errors. Fresh overwrite/KeepBoth/Skip uses the disclosed observation; changed approved/retained targets refuse. Original73 stopped at IDE0046 and remains. |
| run-target-continuation-static-75.ps1 | Changed-file whitespace formatting and conformance112 pass; complexity retains only the existing Help nesting finding. |
| run-batch-source-trees-76.ps1 | Application build0warnings/errors;34 focused cases pass,0skips. Unconflicted original-tree transport and foreign/late/substituted tree refusal are proved. |
| run-native-batch-77.ps1 | Build fails on three ordinary conditional/parenthesis style findings; original retained and corrected without suppression. |
| run-native-batch-78.ps1 | Build0warnings/errors. Existing affected cases18 pass;8 new cases fail during fixture setup because parent directories were not created. No new case reached product execution. Original failure retained. |
| run-native-batch-79.ps1 | Only the two new fixture files changed to create their parents. Build0warnings/errors; the previously failed8 cases pass,0skips. The unchanged18 successes from78 are reused, not rerun. Native gateway evidence includes selective Move, independently approved overwrite, ordinary-name reservation, changed unconflicted root, cross-source hardlinks, overlapping roots and cancellation. |
| run-closing-batch-static-80.ps1 | Changed-file whitespace formatting succeeds. Complexity Inspect exits1 with two new cognitive11/10 findings: WindowsLocalTransferPreflight.PlanTarget and WindowsTransferBatchObservation.RequireSelectedTargets. The original KeyboardHelpPresenter nesting4/3 remains separate. The new findings are pending; no baseline/waiver/suppression was added. |

Earlier implementation units and independent review are detailed in the
[quality record](../quality/2026-11-28-directory-merge.md). No coverage/mutation, CodeQL,
formal full/deep gate, final native-host/UI proof or complete feature acceptance is
claimed for this branch. Ordinary-copy and provider proof must be reconciled to final
inputs before acceptance. Closing commit hooks retain their normal scope.

At hide's23:37 request, the audit through71 found63 test processes/299.8seconds,
52 builds/276.1seconds and78 formatting calls/296.2seconds. Stage71's two extra unchanged
adversarial rounds repeated134 cases/29.19seconds unnecessarily. Future focused units
run changed behavior and directly affected boundaries once and reuse unchanged proof.
Repeat only for a concrete instability or formal final acceptance requirement. Preserve
safety cases and thresholds. Static80 delegates conformance to the normal closing commit
hook instead of running that same check twice during this closure.

## Resume and retention

The[November29 handoff](../handoffs/2026-11-29-directory-merge-handoff.md) is authoritative
for resumption. First address the two new complexity findings and finish complete-batch
artifact reservations/effect admission. Then finish result/conflict UI and all three
locales, reconcile normative contracts and obtain the required selected acceptance and
independent final review. Do not start that work until hide resumes it.

Task checkout:D:/NeNeCommander/worktrees/issue-560-directory-merge,
branch:feat/560-directory-merge; main/base:75d22c9. The closing checkpoint is saved locally
through the normal hook on top of506bcfe. D:/NeNeCommander/evidence/directory-merge-20261128
contains permanent records; D:/NeNeCommander/outputs/directory-merge-20261128 contains
unfinished raw test output. Both and the worktree are retained because the task is not
accepted/integrated and its unique evidence has not completed final reconciliation.
No cleanup is due for this unfinished task, and there is no hide cleanup command pending.
Unrelated unfinished work is unchanged.

Publication remains held: automatic approval review rejected the earlier push/draft-PR
operation before execution because publication authority and remote ownership/privacy
were not established. No alternate mechanism, push, PR or new release was attempted.
Finish the concrete local result and resolve that authority before publication.

Closing evidence: `closing-inputs-81.json` freezes 1,699 source/test/tool inputs.
`closing-save-82.log` and `closing-save-82.json` record the normal local commit,
its conformance/security hook result and final checkout/process read-back. The command
is `git commit -m 'feat(transfer): 完全事前確認の作業途中と再開地点を保存する (#560)'`.
This is an unpublished WIP checkpoint, not technical acceptance of the two pending
complexity findings or the incomplete batch-effect reservation boundary.
