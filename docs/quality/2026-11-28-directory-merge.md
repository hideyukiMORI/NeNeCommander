# Directory-content merge: implementation and proof plan

Issue: [#560](https://github.com/hideyukiMORI/NeNeCommander/issues/560).
Decision: [ADR-0096](../adr/0096-qualified-directory-merge.md), accepted design; implemented and integrated by PR #598. Historical stages below retain their original results.
Base: main 75d22c9b102c36a75a905c8869e7d5bd6af24281 after beta.6 completion.

## Initial inspection before implementation

Read-only inspection confirms three existing constraints: local preflight validates
one root/direct target, tree copy rejects an existing target, and verification/deletion
requires equal complete child sets and original child names. The folder-merge path is
not implemented. No build, product test, coverage, mutation or CI has run for this
documentation step. Prior beta.6 evidence proves its own unchanged behavior only.

Worktree: D:/NeNeCommander/worktrees/issue-560-directory-merge.
Evidence: D:/NeNeCommander/evidence/directory-merge-20261128.
Disposable output, if needed: D:/NeNeCommander/outputs/directory-merge-20261128.
Preserve unfinished work. After integration and permanent evidence collection, inspect
exact paths, ignored/untracked files, running references and links before cleanup.

## Owner and impact map

| Change | Existing owner and required direct consumers |
| --- | --- |
| Original tree and qualified descendant decisions | FrozenTransfer, TransferContinuation, TransferResolution, TransferPlanEntry, TransferPreflightValidation, WindowsLocalTransferPreflight |
| Exact conflict owner and capability presentation | DualPaneSession, TransferConflict/Target/Choice, existing conflict presenter and ConflictModalView |
| One recursive copy/overwrite route | WindowsLocalOperationSteps, WindowsLocalTreeCopy, WindowsOverwriteCopy, existing I/O boundary |
| Multiple child effects and recovery material | ProviderStepReceipt, OperationProviderStep, FileOperationEffectJournal, outcome/result projection |
| Complete versus selected directory coverage | VerifiedCopyEntry, VerifiedCopyReceipt, WindowsLocalTreeCopy verifier, VerifiedTreeEvidence |
| Recorded-only selective source deletion | VerifiedSourceDeletion, DeletionExecutionMode, TransferExecution; ordinary WSL and mixed-provider consumers share this contract |

## Planned proof units

| Unit | Positive and negative evidence required |
| --- | --- |
| Plan/collection boundary | Owned snapshot once; immutable direct/recursive mappings; exact root membership; duplicate source/target; foreign target binding; escaped parent; missing/extra child; KeepBoth path; repeated/changed input enumeration; SyncRoot; external record closure. |
| Complete preflight/continuation | All selected roots and descendants checked before effects; recursive source frozen across modal answers; current/all scopes separated by capability; source/target rewrite/replacement; deterministic reservations; no late item inherits consent; cancellation during scan; deep/hostile enumeration stops safely. |
| Native copy/receipt | Destination-only contents/identity retained; nested new and existing dirs; file conflict decisions; create-new race; unavailable/linked/case-sensitive directory; two overwritten children retain two artifact sets; exception/cancel after each owned creation/write/flush/cleanup; no path-existence ownership claim. |
| Verification | Exact ordinary copy unchanged; merged source coverage plus retained target membership; correct KeepBoth mapping; skip never verified; forged subset rejected; full bytes/identity rechecked; strict overwrite requirement retained for each leaf; copy-time target container object/path/shape and planned children; full target capture bracketed by all child/membership evidence; fixed full target throughout deletion; immediate source-parent reanchor only after owned child removal. |
| Selective Move | All selected bytes verified before deletion; skipped child and ancestors remain; mapped target changes stop deletion; unrecorded source child never swept up; nonrecursive empty-dir removal; successful partial move distinct from full root removal; earlier removal retained on later failure/cancel. |
| Session/presentation/native host | Same conflict owner, Cancel default, repeat/stale callback refusal, complete three-language text, nested paths and retained/source-partial results, narrow widths and native synchronous reentry on an isolated non-input desktop. |
| Shared-contract consumers | Direct ordinary local copy/move, existing overwrite, WSL same/cross-distribution and Windows/WSL transfer receipt/deletion consumers; unsupported UNC/WSL merge remains refused. No live provider success from fake-contract tests. |

## Selection and reporting

Run the smallest affected normal-build/test and adversarial units after each coherent
implementation change. Record command, source/test/tool inputs, start/end, exit and
original report for each. Reuse unchanged successes; do not restart a whole layer
after every correction. Complete required coverage/mutation/security evidence at the
original thresholds and identify any shared impact needing wider verification before
starting it. Keep failed/interrupted reports. No estimated completion percentage from
a live process alone.

Read-only review and text/link checks are the only present proof. Fill actual result
records below as each unit completes; do not premark planned cases successful.


## Design review — November 28

The independent read-only review identified a necessary distinction: overwrite performs
its preparation creation/cleanup internally, so its caller cannot reanchor a target
parent immediately after each effect. The corrected proposal introduces an explicit
copy-time target-container observation contract and freezes its full metadata only
through final child/membership verification. Source-deletion reanchoring remains the
existing immediate rule. The extra target object-component reuse interval is disclosed.
No product behavior has been enabled or verified by this document review.

The corrected design was reread at 20:31 JST with no remaining required correction.
Acceptance records a design choice for hide's requested continuation, not technical
acceptance of an implementation or a new release.

## Initial observation models — November 28, 20:50 JST

Five Application types now own immutable directory observations, a complete source
subtree and exact existing-directory target bindings. They reject duplicate/foreign
membership, missing source directories, source/target aliases and incomplete nested
bindings. Existing transfer execution and conflict capability remain unchanged.

| Evidence unit | Command and result |
| --- | --- |
| Source tree and direct membership | `pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261128/run-initial-tree-03.ps1`: locked Release restore and targeted Application.Tests build passed, zero warnings/errors; 20 selected tests passed, zero skips. |
| Exact merge directory bindings | `pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261128/run-merge-binding-04.ps1`: targeted Release build passed, zero warnings/errors; 30 selected tests passed, zero skips. The previous 20 unchanged cases were reused. |
| Model source checks | `pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261128/run-initial-model-static-05.ps1`: production/test whitespace verification and conformance112 passed. Complexity Inspect retained only the existing KeyboardHelpPresenter nesting finding; no new finding. |

Original scripts, logs, stage JSON and complexity output are retained under the
permanent evidence root. Original TRX reports remain in the two numbered output
subdirectories. These focused results establish construction boundaries only;
descendant planning, native preflight/execution, receipts, selective deletion,
presentation and feature acceptance are still pending. No full/deep gate, coverage,
mutation, live UI acceptance, public source or new release is claimed.
## Qualified conflict model — November 28, 21:04 JST

The existing conflict factory now consumes one typed target. MergeContents requires
the exact original directory binding and cannot coexist with file-overwrite evidence
or a contradictory refusal. All applies only to disclosed conflicts that permit the
selected decision. Twenty-one existing consumer files use the same migrated factory;
there is no compatibility route. Providers still do not advertise or execute merge.

| Evidence unit | Command and result |
| --- | --- |
| Contract build and behavior | `pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261128/run-merge-conflict-09.ps1`: Release build, zero warnings/errors; 80 cases passed, zero skips. Original08 failed IDE0046 before testing and remains preserved; its conditional expression was corrected without suppression. |
| Direct consumers | `pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261128/run-merge-consumers-10.ps1`: additional Application22, Presentation13 and Infrastructure18 cases passed, zero skips; both new consumer builds passed, zero warnings/errors, using locked Release restores. |
| Static/adversarial | `pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261128/run-conflict-static-11.ps1`: changed-file whitespace formatting and verification passed across all five touched projects; conformance112 passed; complexity retained only the existing Help nesting finding; seven new adversarial cases passed three times. |

Original stage JSON, logs and numbered TRX remain at the listed evidence/output
roots. Formatting did not alter behavior, so successful behavior proof is reused.
The first initial-model commit attempt was stopped by its normal hook for a trailing
ADR blank line; removal and the normal hook then passed for local b8a9a34.
No threshold, exclusion, package input or CI workflow changed.

## Initial complete directory plan — November 28, 21:20 JST

Closed descendant cases now distinguish new copy, exact file overwrite, qualified
existing-directory merge and explicit subtree retention. One owned plan validates
original source references, complete selected membership, parent-before-child order,
unique targets, original target membership, exact KeepBoth candidates and decision
reference ownership. A skipped directory carries no executable descendants.
TransferConflictChoice additionally retains its original immutable source snapshot.

`pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261128/run-directory-plan-15.ps1`
passes a zero-warning/error Release build and51 selected cases, including the original
conflict contracts. Original13/14 analyzer failures remain preserved; their expression
style, unused import and ignored assertion-return findings were corrected normally.
`run-plan-static-16.ps1` passes changed-file formatting/verification, conformance112
and26 new adversarial cases three times. Complexity retains only the existing Help
nesting finding. No provider executes this model yet; frozen continuation transport
and native integration remain pending.

The attempted branch push/draft-PR creation was rejected by automatic approval before
execution: external publication authority and remote ownership/privacy were not
established by that review. No draft PR or source publication occurred. Local origin
reads `https://github.com/hideyukiMORI/NeNeCommander.git`; no alternate publication
mechanism was attempted. Continue local implementation and retain the publication
hold until the required evidence or explicit approval resolves it.

## Frozen continuation and resolved-plan ownership — November 28, 21:47 JST

The same directory plan now also covers exclusive new trees and whole-root KeepBoth.
Its Source is the immutable original tree; merge Evidence is present only through the
actual root choice. TransferDirectoryWork closes observed continuation state versus
resolved execution state. FileEntrySnapshot preserves it through target/choice changes.
FrozenTransfer captures every initially disclosed merge tree, including unanswered
roots, and retains that exact tree across subsequent provider attempts. Descendant
conflicts must bind original source facts, a selected merge ancestor and the exact
ordinary target/alternate parent. A newly qualified tree cannot appear after earlier
answers if it was not originally frozen. No descendant is re-inspected as a new source.

TransferPlanEntry transports the same directory plan through its single factory.
TransferPreflightValidation rejects missing/foreign plans and substituted root/child
choices. TransferExecution attaches the admitted resolved plan to the existing
CopyAsync call and excludes it from atomic-move selection. Native providers still do
not advertise or execute merge; receipt/verification/deletion and presentation remain
pending, so this is not feature activation or native success.

| Evidence unit | Command and result |
| --- | --- |
| Original/resolved work and generalized plan | `run-directory-work-17.ps1`: Release build with zero warnings/errors;68 cases pass. |
| Continuation and direct transfer contracts | `run-directory-continuation-24.ps1`: final Release build with zero warnings/errors;196 selected cases pass, zero skips. This includes unanswered-root preservation, repeated descendant input, plan/decision ownership and existing Copy/Move/atomic/overwrite contracts. |
| Static and adversarial | `run-continuation-static-25.ps1`: changed-file formatting/verification and conformance112 pass;40 directly affected adversarial cases pass three times; complexity retains only the original Help nesting finding. |
| Shared consumers and record closure | `run-continuation-consumers-26.ps1`: Presentation13 and Infrastructure18 cases pass, both builds zero warnings/errors. `pwsh -NoProfile -File ./eng/verify-record-closure.ps1` reports174 abstract records,158 closed visible roots and0 failures. |

All scripts are under D:/NeNeCommander/evidence/directory-merge-20261128. The original
logs, stage JSON and numbered TRX reports remain. Original18/19/22 compiler findings
were normal expression/method-group corrections. Original21 stopped before dotnet at
an incorrectly substituted output date; its script/failure record remain, and the
mistaken output directory was verified empty and removed nonrecursively. Original23
passed193 cases but failed2 exact-choice ownership cases. The new immutable lookup
had retained an old equal-valued record; a reference-value comparer now preserves the
last actually issued choice, with a direct repeated-equal-answer regression in24.
No failure was suppressed or reclassified as a successful gate. No coverage, mutation,
CodeQL, live UI or final feature acceptance is claimed by these units.

## Native directory observations — November 28, 22:05 JST

The existing WindowsTransferPathLease now closes file-read, file-write and directory
terminal access over the same native ancestry traversal. Original directory observation
requires case-insensitive NTFS, exact path/object and full metadata. Copy-time container
observation keeps the object/path/shape check without refreshing the original baseline.
The relative attribute opener is named for its actual metadata-only rights; all direct
consumers migrated together, with no duplicate native traversal.

WindowsTransferDirectoryObservation brackets one complete direct enumeration with the
held directory's original identity and reads each child through that parent handle.
WindowsTransferTreeObservation uses iterative complete source traversal and observes
only matching target directories. It preserves the exact original source tree object;
revalidation independently checks child identities, kinds and exact membership. It
rejects incomplete reads, links and changed child files even if parent timestamps are
restored. The target-only descendant tree is not traversed or claimed copied.

`run-native-observation-29.ps1` passes Release build with zero warnings/errors and98
selected native/consumer cases, including20 new observation cases. Original28 stopped
at IDE0046 before testing and remains preserved; its expression form was corrected.
`run-native-observation-static-30.ps1` passes formatting/verification, conformance112
and19 related adversarial cases three times; complexity retains only the original
Help nesting finding. Additional borrowed-handle consumer31 passes2 cases using the
same build. All scripts/logs/stage JSON/TRX remain under the existing evidence/output
roots, and test temporary roots are isolated on D.

These owners are not yet connected to merge capability or effects. Complete native
batch planning, child receipts, verification/selective removal, UI and final technical
acceptance remain pending. Existing focused proof is reused only for unchanged inputs.

## Native descendant planning — November 28, 22:13 JST

WindowsTransferDirectoryPlanning now consumes the original source tree and exact
resolution through the existing TransferPreflightOutcome/TransferDirectoryPlan models.
It builds complete new subtrees, implicit nested merge bindings, independently qualified
overwrite leaves, exact KeepBoth mappings and skipped subtrees with no executable
children. All ordinary source names and original target members are reserved before
alternate allocation. A previous exact overwrite still passes the original native pair
admission; a new hardlink cannot downgrade it to an ordinary copy. The planner performs
no filesystem mutation and remains disconnected from capability activation.

`run-native-planning-34.ps1` passes Release build0warnings/errors and18selected cases.
`run-native-planning-static-35.ps1` passes changed-file formatting/verification,
conformance112 and8new adversarial cases three times. Complexity retains only the
original Help nesting finding. Original32/33 compiler failures (unused imports and the
MSTest void-return assertion) remain preserved; no test failure was reclassified.
This unit revalidates every original bound target child, including currently undecided
leaves, and fails if those observations change. The later native batch integration must
reconcile that strict admission with any refreshed undecided-target disclosure; this
unit does not claim that transition, complete-batch cross-root alias admission or effects.

## Child receipts, verification and selective removal — November 28, 23:05 JST

Local commits 04757f7 and 4e32d65 retain exact plan-owned child outcomes and migrate
verification/deletion through the existing receipt and deletion engine. All child facts
are journaled before admission of successful copy results; complete plan order, original
source/target reservations and live artifact aliases are checked before verification.
Directory coverage derives every mapped, retained-source and preserved-target member
from the same immutable plan. Ordinary and WSL copies retain exact membership rules.

The native verifier iterates the complete plan, compares selected file content, checks
all original source identities and freezes full final target directory observations.
The existing VerifiedSourceDeletion first validates the entire tree, then revalidates
and nonrecursively removes only selected entries. Skipped sources and required ancestors
remain. Reverse-plan-order child receipts identify exact confirmed removals; retained
roots are never reported as SourceDeleted. Immediate direct-parent reanchoring remains
limited to a confirmed owned source removal. Cancellation propagates through verification
and deletion without granting a replacement baseline.

Selected evidence: Application45=147,47=168,49=177,54=188 passing cases; native50=177
passing/3 live-WSL skips,52=191 passing/0 skips,56=58 passing/0 skips after final splits.
Static48/55 pass formatting/conformance112;48 repeats35 adversarial cases three times.
Complexity53's two new findings were corrected;55 retains only the existing Help nesting
finding. Original44/46/51/54 compiler or fixture failures remain. Independent read-only
review found no remaining required correction in these owners. These are separate
selected units, not a new full/deep gate or live-WSL acceptance.

## Planned native copy — November 28, 23:32 JST

WindowsLocalTreeCopy now consumes a resolved directory plan through the existing local
operation step. WindowsDirectoryCopy retains every exact child outcome immediately,
before later reobservation can fail. It admits original complete sources and targets
before effects; during copying it compares original directory objects, exact expected
membership, preserved entries and completed target observations. New directories are
created exclusively, and existing directories enter only through their plan binding.
The root receipt derives creation facts from the actual root child. Atomic moves reject
directory work. The native preflight does not yet advertise/produce these plans.

The initial buffered default-stream implementation was rejected during independent
review because it would drop named streams. New files now use the existing exclusive
File.Copy(overwrite:false) operation, preserving its native stream/metadata behavior.
That call runs inside the existing local I/O boundary; cancellation is observed between
exclusive native file calls, not promised in the middle of one File.Copy. Qualified
overwrite retains its existing awaited held-handle content and recovery mechanism.
Preparation candidates are checked against all original source/target members and
reserved plan targets before creating any artifact.

CopyTargetCreationUncertain is recorded before exclusive native file copy. A successful
return establishes CopyTargetCreated. Exact already-exists errors clear creation facts;
other failures retain uncertainty without inferring object ownership from an occupied
path. Failed or falsely successful uncertain child receipts are preserved by the gateway
and cannot authorize verification, deletion or an effects-empty conflict continuation.
This does not expand ordinary default-stream verification into a claim of complete ADS,
ACL or metadata verification. Native ADS preservation has its own concrete test below.

Native64 builds with zero warnings/errors and passes54 cases without skips, including
mixed merge/new/Skip/KeepBoth plans, two independent overwrites, failure preparing the
second overwrite, all three reserved artifact-name collisions, late occupation, caller
destination mismatch, selective source removal, object substitution, empty/nonempty ADS
preservation through Move, root KeepBoth and native failure with/without a partial file.
Application68 builds with zero warnings/errors and passes77 directly affected cases.
This unit also fixes an earlier cancellation regression: a valid completed verification
is recorded before cancellation stops deletion; interrupted failed verification is not
reported as verified. Original66 exposed the lost Verified fact;67 exposed a test callback
setup error. Both original failures remain. Original58 script-path,59/60/65 compiler,
and69 boolean test-mode conformance failures are also retained, with corrected inputs.
Static70 passes formatting, conformance112 and complexity with only the original Help nesting finding. Final71 builds both consumers with0warnings/errors and repeats46 Application plus21 native adversarial cases three times, all0skips.

Independent read-only re-review confirms both initial findings (ADS loss and missing
new-root creation effect) are corrected, with no additional required safety change.
Native batch alias/admission, changed-undecided-target disclosure, result/conflict UI,
full selected acceptance evidence and publication remain unfinished. No further Preview
release is requested or claimed.

## Verification cadence correction — November 28, 23:37 JST

hide requested an audit of redundant verification. The audit of stages through71 found
63 test processes totaling299.8seconds,52 builds totaling276.1seconds and78 formatting
calls totaling296.2seconds. Stage71's two additional unchanged adversarial rounds alone
repeated134 cases for29.19seconds. Blanket triple repetition after each implementation
unit was unnecessary; the formal deep-review repeat requirement does not apply to every
focused stage. Subsequent units run changed behavior and directly affected boundaries
once, reuse unchanged successful evidence and repeat only for a concrete instability or
an applicable final acceptance requirement. Required safety cases and thresholds remain.

## Changed undecided targets — November 28, 23:50 JST

The existing conflict target now owns its exact disclosed child observation. Planning
retains original full directory identities, names, kinds, target-only members and all
approved overwrite/skip observations. Only undecided or newly redisclosed KeepBoth
conflicting members may acquire a new displayed observation. The final plan derives
its exact target child baseline from that issued choice, without replacing source trees
or original merge containers. Native copy, retained-target verification and artifact
alias admission consume this same baseline.

`run-target-continuation-74.ps1` builds Infrastructure with zero warnings/errors and
passes39 focused native cases with zero skips, including fresh overwrite/KeepBoth/Skip,
changed confirmed target refusal, target-only member refusal and repeat change before
copy. Application construction and direct-consumer proof passes83 cases with zero skips and a zero-warning/error build. Static75 passes changed-file formatting and conformance112; complexity retains only the original Help nesting finding. Original73's IDE0046 compiler
failure remains with its script/log; the normal conditional expression was corrected.
This is a focused unit, not feature activation or overall technical acceptance.

## Closing complete-batch checkpoint — November 29, 00:04 JST stop request

hide requests stopping at a good boundary and writing the daily report/handoff. No new
feature work begins after this checkpoint; resume only on hide's instruction.

ConflictSet now owns all initially observed selected source trees, including unconflicted
roots. FrozenTransfer retains those exact objects, and conflict admission rejects foreign,
late or substituted trees. WindowsLocalTransferPreflight now connects the existing native
planner, reserves all ordinary root names before alternates and carries cancellation.
WindowsTransferBatchObservation/Identity enforce complete observed sources and reject
contained/aliased source/target roots before effects. The local branch now advertises
MergeContents; UI and final safety/technical acceptance are unfinished, so this is not
accepted feature activation and changes neither main nor the published beta.6.

| Exact script under the existing evidence root | Result |
| --- | --- |
| run-batch-source-trees-76.ps1 | Application Release build passes, 0 warnings/errors; 34 focused cases pass, 0 skips. |
| run-native-batch-77.ps1 | Original compiler style failure: IDE0046 and two IDE0047 findings; preserved and corrected normally. |
| run-native-batch-78.ps1 | Native consumer build passes, 0 warnings/errors; 18 existing affected cases pass, 8 new cases fail at missing fixture parent directories before reaching product code. Original failure remains. |
| run-native-batch-79.ps1 | Only fixture parent creation is corrected. Build passes, 0 warnings/errors; only those 8 cases run and all pass, 0 skips. Reuse the unchanged 18 successes from78. |
| run-closing-batch-static-80.ps1 | Changed-file formatting succeeds. Complexity Inspect exits1 with new cognitive11/10 findings in WindowsLocalTransferPreflight.PlanTarget and WindowsTransferBatchObservation.RequireSelectedTargets, plus the original Help nesting4/3 finding. New findings remain pending at the requested stop. |

All invocation prefixes are `pwsh -NoProfile -File`. Exact command arguments, start/end,
duration, exit/log and TRX remain in numbered files. There is no product retry after79;
static80 delegates conformance to the closing normal commit hook to avoid duplicating it.
The[closing handoff](../handoffs/2026-11-29-directory-merge-handoff.md) records source files,
remaining complete-batch artifact reservations, UI/locales, normative reconciliation,
selected final acceptance and publication hold. No full/deep, coverage/mutation, CodeQL,
final review, new release, main integration or cleanup is claimed.


## Resumed batch reservations and original object identity — November 29, 18:39 JST

hide resumed work from the daily report/handoff. The unpublished task remains at
D:/NeNeCommander/worktrees/issue-560-directory-merge on feat/560-directory-merge,
starting from 257d07e. The old stop applies only to the earlier closing checkpoint.
Publication remains held after the earlier automatic rejection; no push/PR/release
or cleanup is started. UI/locales and final feature acceptance remain unfinished.

The one TransferExecution now freezes TransferArtifactReservations from the complete
admitted plan and passes that immutable scope through the existing FileEntrySnapshot
annotations. All source roots/trees, future targets, choices and preserved target
members contribute exact paths and observed full/stable identities. Both ordinary
root overwrite and planned directory overwrite use those reservations before creating
preparations. ProviderTransferArtifactValidation replaces the old directory-only owner
and admits reported artifacts against the complete batch and receipt observations.
The journal records every reported effect/artifact before a refusal. No second execution,
recovery journal or filesystem authority is introduced.

Independent review found two missing boundaries: a descendant conflict could substitute
its source snapshot, and ordinary selected file roots lacked stable object observations.
Both were reproduced before correction. Conflict admission now binds the original plan
source; FileEntrySnapshot retains the optional stable object together with full identity,
and native inspection observes both at the existing handle boundary. Preflight, tree,
conflict and annotation admission preserve that exact observation. A follow-up review
found verification/deletion still compared only full identity/path. The existing
MatchesObservation predicate now reaches receipt construction, gateway verification,
native verification and source-deletion binding. Missing/substituted known receipt
objects cannot authorize deletion; prior copied effects remain. Native verification
returns the typed failure before attempting receipt construction. Providers that never
supplied a stable inspection observation retain their existing contract.

Evidence root: D:/NeNeCommander/evidence/directory-merge-20261129.
Outputs: D:/NeNeCommander/outputs/directory-merge-20261129.
Each script command starts with `pwsh -NoProfile -File` and the absolute evidence path.
Numbered JSON records preserve exact dotnet arguments, starts/ends, seconds and exit codes;
original logs and TRX remain. These are selected units, not whole-layer/full/deep acceptance.

| Script or recorded stage | Result |
| --- | --- |
| run-reservations-02.ps1 / run-reservations-03.ps1 | Original IDE0305 collection style, then test CS0117/CA1861 failures; corrected without suppression and preserved. |
| run-reservations-04.ps1 | Both consumer builds succeed with zero warnings/errors; Application47 and Infrastructure28 pass, zero skips. |
| reservations-static-05.json | The two original native cognitive findings are resolved. Original Help nesting and a new test method-length finding remain at this intermediate point. |
| run-reservation-review-red-06.ps1 / reservation-descendant-red-07.json | Native stable-object negative case fails as expected. Initial descendant display-name filter matches no tests; corrected method filter07 exposes the original descendant-source substitution failure. All original results remain. |
| run-reservations-08.ps1 / run-reservations-09.ps1 | Original08 test type-name compile error corrected. Application119 and Infrastructure44 pass, zero skips; both builds have zero warnings/errors. |
| run-source-verification-10.ps1 / run-source-verification-11.ps1 | Original10 unused test using corrected. Both builds have zero warnings/errors; Application29 and Infrastructure66 pass, zero skips, covering verification/deletion plus directly affected ordinary/overwrite/WSL/planned consumers. |
| reservations-static-12.json / run-reservations-final-13.ps1 | Changed-file formatting passes. Test artifact construction is separated by responsibility to remove the remaining45/40 finding; its6 cases alone rerun and pass, zero skips. Build has zero warnings/errors. Final complexity13 retains only the pre-existing KeyboardHelpPresenter nesting4/3 finding. |

Unchanged successes are reused between these units; there is no blanket triple adversarial
execution. The normal local commit hook supplies conformance/security without a duplicate
standalone run. The final narrow read-only review of the stable-identity correction finds no additional required change; this is not final feature acceptance.
Complete UI/result projection, three locales, normative reconciliation and selected final
shared-contract/native/coverage/mutation/CodeQL/host proof remain. No full/deep success,
feature acceptance, public branch/main integration or new Preview is claimed.

## Merge consent, child results and normative reconciliation — November 29

The existing conflict modal now projects exact root/nested directory pairs, retained
destination-only entries and selective-Move wording. Separate unchecked merge-all
and overwrite-all scopes retain exact owner/capability guards and Cancel focus.
The existing result surface distinguishes confirmed child removal, uncertain target
creation, verification, Skip and retained-root selective completion in all three locales.
No second command, executor or result journal is introduced. FS-005/007, COMMAND_MODEL,
SECURITY_MODEL, GLOSSARY and the older ADR-0039/0095 statements now point to the narrow
ADR-0096 contract; historical checkpoints remain dated and do not claim current acceptance.

| Script/stage under D:/NeNeCommander/evidence/directory-merge-20261129 | Result |
| --- | --- |
| run-merge-modal-15.ps1 | Presentation build succeeds with 0 warnings/errors and 26 selected cases pass. App build fails because its Release runtime assets were not yet restored; original failure remains. |
| run-merge-modal-app-16.ps1 | Locked Release App restore and build pass, 0 warnings/errors. No repeat of the unchanged 26 successes. |
| run-directory-result-17.ps1 | Build passes, 0 warnings/errors. 49 cases pass; one new selective-removal case fails because its expected text omitted the deliberately retained root fact. |
| run-directory-result-final-18.ps1 | Only that method's three rows rerun after correcting the expected fact; all pass, 0 skips. Product behavior was unchanged. |
| ui-static-18.json | Changed-file formatting passes; complexity retains only the original KeyboardHelpPresenter nesting finding. |
| run-ui-app-19.ps1 | Final App consumer build passes, 0 warnings/errors. |
| merge-controls-stages-20.json / merge-controls-stages-21.json | Isolated proof host builds successfully. Stage21 changes only its asynchronous screenshot wait; product inputs remain unchanged. |
| run-merge-controls-20.ps1 -Locale en-US / ja-JP / zh-Hans -Attempt 1 | Each locale passes43 actual WinUI checks with 0 exit and unchanged ordinary settings/input desktop. Exact launch receipts and images are retained. |

Every listed script invocation uses pwsh -NoProfile -File and its absolute path.
The proof host uses the unchanged ConflictModalView, XAML, resources and exact normal
layer DLLs. Actual native preflight discloses real root/nested merge bindings; captured
callbacks prove same-owner refresh, detached/hidden-owner refusal and distinct consent.
Wide/narrow renders and scrolling preserve Cancel visibility and wrapped long paths.
The actual initial filesystem operation is cancelled without merge effects; callback
captures use synthetic display states and establish no physical input route. All source,
existing destination and destination-only fixture bytes stay unchanged. Visual review
confirms Japanese narrow top/bottom, English narrow bottom and Chinese narrow top.

Independent read-only UI/result review finds no additional required correction.
Selected final coverage/mutation/CodeQL, integrated boundary review and technical
acceptance remain pending. These units are not a full/deep or whole-layer result.
The prior publication hold and no-new-release scope remain; unfinished paths are retained.

## Selected acceptance checkpoint — November 29, 19:51 JST

The feature remains unpublished and not technically accepted. All source work stays
in D:/NeNeCommander/worktrees/issue-560-directory-merge. The separate publication
hold and no-new-Preview scope remain. Evidence below is under
D:/NeNeCommander/evidence/directory-merge-20261129; outputs use the matching dated
D-side outputs root. Each runner invocation is `pwsh -NoProfile -File` followed by
its exact absolute path. Numbered stage JSON preserves the actual dotnet commands.

- Affected coverage24 passes485 Application and159 Presentation cases. Native24
  has1022 successes,2 failures and7 opt-in live-WSL skips. Its two failures exposed
  VerificationTestEvidence using a fabricated stable object instead of the source's
  known object observation. The helper now retains that original object. Focused25
  passes28 new Application boundary cases and50 affected transfer consumers, with
  zero-warning/error builds. The original24 failures remain.
- Complete Presentation mutation29 covers all seven changed owners at94.9438202247191% (169/178; transcription corrected by readback40),
  exceeding the unchanged90% threshold. Normal consumers are restored and fixed
  inputs match. Original27/28 runner argument-guard failures occurred before tests
  and remain. This is selected-owner proof, not whole-layer/full/deep acceptance.
- Record closure30 passes with176 abstract declarations,159 closed visible roots
  and0 failures. Its exact normal assembly hashes are retained; subsequent internal
  edits do not claim a fresh assembly scan.
- Automatic review twice rejected the proposed eight-file invariant cleanup26.
  Independent read-only review found no technical rejection. hide then explicitly
  approved that exact proposal, and32 applied it after verifying the disk patch
  hash. Readback31 clarifies that the original JSON recorded an in-memory LF hash;
  the actual retained CRLF patch hash is c118b708b5fe02549f5298453ae93567f832d5d712b72fab5fb3fc3080b0ef38.
  No rejected application was bypassed. Application33 passes513 cases and947/960
  selected branches; the protected100% requirement remains unmet at that stage.
- A later five-file proposal34 was separately rejected before application.
  Independent read-only review found no required correction. hide explicitly
  approved it, and36 applied the exact patch after checking each original file and
  patch hash6b767939cdd9f2737b8ab86ee969b2909218f3f169c664ceee9c83bd27215133.
  Exact parent/merge/closed-case validation is retained. Successful verification
  records its effects before Copy completion or the existing Move pre-deletion
  cancellation boundary. Baseline35 passes9 Application and11 native cases.
- Application37 build has0 warnings/errors and519 selected cases pass with0 skips.
  Changed-owner coverage is949/950 branches. The remaining root switch default is
  under review; this is NOT100% acceptance. Existing Move-after-verification and
  the added Copy-after-verification case preserve completed facts and prevent later
  deletion/next-source execution.
- Native38 build has0 warnings/errors. It measures1204/1316 selected-owner branches
  (91.4894%,90% required), with1075 successful cases,1 fixture-setup failure and7
  opt-in live-WSL skips. The added case omitted creation of its simulated completed
  target directory. Only that fixture setup changes; native39 reruns that1 case,
  which passes with0 skips and a zero-warning/error build. The1075 successes remain
  reusable and are not repeated. Keep38's original failed result; do not rename
  this reconciliation as a new single successful full run.

The additional native consumers are limited to the changed local snapshot/step
boundary (deletion/name-entry/mapped-drive) and shared tree-copy admission. No UI,
settings or provider-discovery suites are added. The6 new copy-admission cases cover
changed target kind/object, unplanned children, same-count membership changes and
replacement containers. The11 exclusive-copy cases cover native occupied-name codes,
creation uncertainty, wrong kinds and provider/drive/cancellation admission.

Application's remaining branch, affected Application/native Complete mutation,
final CodeQL/source reconciliation, static checks and final integrated review remain.
The failed records, unfinished worktree and raw outputs are retained. No cleanup is due.

## Assertion strength and CodeQL correction — November29,20:28JST

Application44 finishes with exit2 and89.33%, below the protected95%. Its complete
report remains at mutation-44/NeNeCommander.Application/reports/mutation-report.json.
Normal Application consumers were restored with zero-warning/error build and all
fixed inputs unchanged. This original failure is not relabelled by later units.

CodeQL46 completes the canonical164-rule buildless security-and-quality analysis,
with23 findings: one complex condition, four nullable-flow findings, seventeen LINQ
suggestions and one loop concatenation. Its exact1734 inputs match. Results are
not baselined or suppressed. Proposal49 (manifest SHA256
243af2d5f868d494406c0725ea64e61c8395abdf6539c6b18fe5c6e86e69a993) separates selected
from unanswered native decisions, names child retention/creation conditions and
uses order-preserving filtering/mapping with reference-identity deduplication.
Exact18-file application50 checks each before/after hash. The original consent,
observation, receipt, verification and deletion conditions remain in place.

- Proposal47 stops before writing sources because its script compared literal
  newline escape sequences.48/49 retain the concrete replacement snapshots.
- Build51 fails only IDE0304 collection-form diagnostics in VerifiedDirectoryCoverage.
  Targeted formatter52 changes the two derived immutable collections to the required
  expression form.52 then passes Application277/native127/Presentation29 cases,
  zero skips, with all three builds at zero warnings/errors.
- Added/updated proof53 covers receipt-local source/target reservations independently
  from the batch, skipped-child non-effects, independent verified root facts, and
  Copy cancellation after the last verified source without publishing completion
  progress. The existing reflective FileEntrySnapshot null test supplies the newly
  added optional fourth argument.54 passes all17 selected cases, no skips, build0/0.
- Proof55 strengthens original-source object/full reservations for both an observed
  skipped root and a bare planned root, root/descendant alternate names, and returned
  copy failure precedence over simultaneous cancellation. Existing negative plan,
  source-tree and coverage tests now assert the intended rejection reason, so a
  later different refusal cannot accidentally establish the missing earlier check.
-56 preserves one unused-using build failure; that line alone is removed.57 preserves
  a runner path substitution failure before testing.58 uses bounded runner-number
  replacement and passes74 affected cases, no skips, build0/0. The newly selected
  receipt and VerificationTestEvidence consumers are direct shared-contract users
  that were omitted by44's name filter; they are included in the next acceptance.
- Application59 starts Complete mutation for all changed Application owners:
  964 executable mutations, original95 threshold, VSTest and concurrency4. The filter
  includes Receipt, VerificationTestEvidence and the directly affected null-guard
  case. It is running; no final score is claimed.
- CodeQL60 analyzes an independent exact current owned-source snapshot. Static61
  measures current source. Their final results and the integrated independent
  read-only review are pending at this checkpoint.

Every command is recorded by its numbered runner/stage JSON under the same evidence
root. Runners are invoked as pwsh -NoProfile -File followed by the absolute runner path.
The previous successful unchanged units remain reusable only for their exact
relevant inputs. Application coverage42 and Presentation mutation29 describe the
earlier implementation; later source refactors still need their final applicable
evidence. Native45 is prepared but has not run. No selected aggregate is claimed as
a fresh whole-layer, full canonical or deep-review result. Publication remains held,
no new Preview is requested, and unfinished worktree/raw evidence are retained.

## Final source reconciliation — November29,20:47JST

Application59 remains a failed94.29% Complete mutation result against95, completed
in about5m40s with normal consumers restored and fixed inputs unchanged. CodeQL60
completes164 rules with one remaining LINQ suggestion. Proposal65 and application66
replace only that filtering loop in TransferDirectoryTargetSnapshots and strengthen
13 existing rejection assertions in seven test files. Exact before/after hashes are
retained. The final independent read-only review at20:45 finds no required correction
and confirms source order, membership/kind admission, exception details and assertions.

- Application63:559 cases pass,0 skips, build0 warnings/errors; changed-owner branch
  coverage938/938,100%, with the complete XML total independently cross-checked.
- Native64:1076 cases pass,7 explicitly opt-in live-WSL skips, build0/0;
  changed-owner branch coverage1192/1306,91.27105666156202% against90%.
  This fresh selected run follows the CodeQL refactor; original38 remains preserved.
- Application68: Complete mutation of the39 changed Application owners passes
  95.6476683937824% (923 detected/965 executable), unchanged95% threshold,
  VSTest/concurrency4. Runtime329.2768706s; exit0, normal build0, original normal
  consumer hash restored, and all1739 fixed inputs unchanged. Original44/59 remain
  failures. This is selected-owner proof, not a whole-layer or full/deep gate score.
- CodeQL67: canonical buildless security-and-quality analysis executes164 rules
  with0 findings. Reconciliation73 matches all1739 current inputs and all1530 owned
  C# source hashes inside the extraction archive. The create log retains six failed
  dependency-restore commands and eight unresolved types;313 references resolve
  with zero unresolved references, including seven independently hashed supplied
  reference assemblies. These extraction limits remain explicit; compiler-traced,
  remote, full/deep and release proof are not claimed.
- Complexity61 retains only the pre-existing KeyboardHelpPresenter nesting4/3
  finding. The last loop-form change is also covered by the zero-finding CodeQL67.

Native45 Complete mutation started20:45JST for the changed native owners at the
unchanged90% threshold; its result is pending. Result-facts69 remains prepared for
the one Presentation owner changed after29, with the six other owners considered
for exact-input reuse. Final normal composition/static/reuse reconciliation and local
normal-hook save remain. No public source, PR, main integration or release occurs.
Unfinished worktree and raw evidence are retained; cleanup is not due.

Exact commands:
- pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261129/run-application-mutation-68.ps1
- pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261129/run-codeql-final-67.ps1
- pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261129/reconcile-codeql-73.ps1
- pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261129/run-native-mutation-45.ps1

## Result-facts verification and pending native unit — November29,20:54JST

Source-based test selection found that prepared-only69 omitted three direct-caller
classes whose names do not contain TransferResult. It was never executed. Replacement75
includes TransferChildResultFacts, TransferDirectoryResultFacts and ShippedTransferText
alongside the three original classes; no product/test source was changed for this repair.

Coverage76 passes43 cases,0 skips, build0warnings/errors. Parse77 verifies the whole
XML count and selects73/76 branches in TransferResultFacts (96.05263157894737%,
90 required). Complete mutation75 for that owner passes94.02985074626866%
(63 detected/67 executable including3 uncovered) in42.7728904s at the original90
threshold. The normal consumer is restored and all1739 fixed inputs match.
Reuse80 verifies289 unchanged Presentation product/test inputs for the other six
owners against29. Changed Application guard internals are separately proved by63/68
and semantic review;75/76 freshly exercise all direct result-facts callers. No old
whole-assembly hash match or synthetic combined mutation percentage is claimed.

Format78 checks181 changed C# inputs and fails only five FINALNEWLINE diagnostics
in new Application tests. Proposal79 records each exact before/after hash for appending
CRLF only, with no syntax-token or assertion change. It is NOT yet applied, so native45
retains its fixed inputs. Preserve the original78 failure. Apply the five suffix-only
changes after45 finishes, verify formatting, and document exact proof-input mapping.
No product test rerun is justified by this newline-only correction.

Native45 remains running. Its selected29 native owners have1408 testable mutations
and85 uncovered mutations; the final score is unknown. Current runner output exposes
no intermediate completed count, so no percentage or ETA is inferred. Final normal
App composition, static/reuse reconciliation and local normal-hook save remain.
Publication/main/new Preview stays held; unfinished work/evidence must be retained.

Exact runner commands are the absolute run-result-facts-coverage-76.ps1,
run-result-facts-mutation-75.ps1 and run-final-format-78.ps1 paths under the current
evidence root, each invoked with pwsh -NoProfile -File.75/76 are completed; do not
restart them. Native45 is the only running product verification.

CodeQL diagnostics review89 further bounds67: all1530 expected source files also
have successful-extraction notifications, but115 compiler-error notices,18 file
summaries and315 extraction messages remain in the original SARIF. The315 extraction
messages target six unchanged tool/UI/test files. Four compiler notices target two
changed native owners: three generated-partial PInvoke implementations are absent in
buildless mode, with one related out-handle definite-assignment diagnostic. All three
native-import declarations exactly match accepted main75d22c9. No extraction-message
notification targets changed production source. This does not erase diagnostics or
claim compiler-traced analysis; normal native build/runtime proof stays separate.

## Native assertion-strength failure and focused correction — November29,22:34JST

Native45 completes with exit2 after5687.995119s (about94m48s), scoring
1146/1493 =76.7582049564635% against the unchanged90 threshold. Its full raw
report has1130 killed,16 timed-out,262 survived and85 uncovered executable
mutations, with381 compile errors and373 ignored out-of-selected-scope mutations
reported separately by the original tool. No survivor is suppressed. The29-owner
selection and original report remain intact. Normal consumers are restored by a
zero-warning/error build; all1739 fixed inputs match. Technical acceptance fails.

After45 completes,97 applies exactly the five final-CRLF suffixes from79, verifies
every before/after hash and passes the changed-file whitespace check. Earlier
Application/Presentation/CodeQL proof remains mapped to unchanged syntax and exact
suffix-only differences; no product tests are repeated for those five suffixes.

A direct-caller audit also finds existing tests omitted by45's name-only selection:
InspectionPurposeBoundaryTests, InternalNullGuardTests, NullGuardTests,
WindowsEmptyFileCreationTests, WindowsInspectionPurposeTests,
WindowsLocalIoExecutionBoundaryTests, WindowsRecycleAdmissionTests and
WslTrailingDotGatewayTests. They must be included where relevant in the final
acceptance filter. LiveWslEmptyFileTests remains an explicit opt-in environment
case; this audit does not enable live WSL or erase the original45 failure.

Test-only correction98-102 adds36 direct boundary cases in five files and
strengthens six existing assertion cases. It checks original/copy-time source
facts, complete batch file roots, old conflict disclosure, late target aliases,
recorded child identity, directory object versus full-identity admission, exact
membership/name/kind refusal, and direct required-input validation. No product
condition, threshold, source-deletion authority or execution path changes.

-99 preserves a build failure from direct use of non-friend Application internals.
 The tests now use explicit named-method reflection for the two constructed
 preflight snapshots, matching the existing test boundary pattern. No friend
 assembly or production visibility is added.
-100 builds with0 warnings/errors, then passes22 of23 cases. The failed retained-
 directory test had accidentally selected an implicit nested merge. Its fixture
 is corrected to an actual directory-source/file-target Skip collision; assertions
 remain strict. Original100 stays failed.
-101 passes only the corrected case plus six existing refusal cases with strengthened
 reason assertions:7 cases,0 skips, build0/0. Reuse100's unchanged22 successes.
-102 passes the13 newly added exact-identity/membership/required-input cases,
 0 skips, build0/0. The resulting new set has36 passing cases.
-104 starts a diagnostic Complete mutation of six directly affected native owners
 using88 direct tests. It retains90/VSTest/concurrency4 and is not acceptance of
 all29 native owners. Do not modify its fixed source/test inputs while it runs.

Commands are pwsh -NoProfile -File followed by the absolute paths under
D:/NeNeCommander/evidence/directory-merge-20261129:
run-native-boundary-99.ps1, run-native-boundary-100.ps1,
run-native-boundary-101.ps1, run-native-boundary-102.ps1, and
run-native-diagnostic-104.ps1. Stage JSONs preserve every exact dotnet argument,
result and input hash. native-proof-update-103.json indexes the change.

Final native assertion strength, appropriate input/coverage/CodeQL reconciliation,
normal App composition, static checks, final read-only review and local normal-hook
save remain. Successful unaffected units stay reusable. Publication/main/release
remain held; unfinished worktree and unique outputs remain and cleanup is not due.

## Native boundary proof update — November29,23:00JST

After104, source/test inputs are unfrozen only after successful normal-consumer
restoration.104 completes304.6976249s with72.01% in its six-owner/direct-test scope;
51 original45 residuals are newly detected. No aggregate acceptance is inferred.

Further test-only additions prove planner required inputs/original merge binding,
source and target-parent changes during exclusive copy, cancellation before directory
creation, continuation merge eligibility, native255-character names, unreadable/link
target refusal, source/target tree races and before/after held-parent observation.
106 passes15 (12new plus3 strengthened result classifications),108 passes8,109 passes6,
110 passes8, all0skips/0build warnings/errors.107 preserves a missing nullable factory
argument and IDE0045 compile failure, both corrected without changing product code.
Total since98 is70 new cases in10files and9 strengthened existing cases in2files.
Static105/112 passes formatting; only original Help nesting4/3 remains. Independent
read-only review at22:57 finds no required correction, including causal drive probes
and exception-order assertions, with no execution or edit by the reviewer.

111 diagnoses all347 original45 residual source spans, with204 focused new and
previously omitted direct/transitive-caller tests. It completes173.5474561s at the
unchanged90 threshold and reports38.63%; its422 selected executable mutants include
incidental span-overlap mutants and165 not covered by this focused test set. It is a
restricted failure, never a whole-layer or29-owner score. Exact comparison113 matches
all347 originals by source path/location/replacement and confirms113 now detected.
The original29-owner45 still fails. Normal DLL restoration and all fixed input hashes
pass. No combined score is constructed and no failed report is suppressed.

Exact commands are pwsh -NoProfile -File plus the absolute evidence-root runner paths:
run-native-boundary-106.ps1,107.ps1,108.ps1,109.ps1,110.ps1 (each full basename retains
run-native-boundary-), run-native-residual-diagnostic-111.ps1 and run-native-static-112.ps1.
Every exact dotnet argument is in the corresponding stages/start/result JSON. All
runners are complete. Remaining failures need focused correction before an expensive
final acceptance run. Publication/main/release remain held; no cleanup is due.

## Native residual follow-up — November29,23:15JST

Product inputs remain unchanged since the original failed native45. Test-only
correction now adds107 cases in16 new files and strengthens13 existing cases in4
files since98.116 passes25 new retained-entry, cancellation, created-container and
batch-object cases;117 passes7 new continuation cases and4 strengthened existing
refusal cases;118 passes5 new reservation/name-limit cases. All0skips/build0warnings/
0errors. Original114's FileIdentity factory compile error and115's unused-using
compile error remain separately preserved and are corrected only in test code.

The new proof rejects changed retained full identities, unrecorded new-container
children, replacement mutable directory objects, a directory identity changed
between parent observation and its own capture, source/target batch object aliases,
container identity/membership changes across continuation, and cancelled verification.
Mixed file/directory undecided targets can still be freshly disclosed. Original
target names remain reserved even if removed after observation. The exact255-character
alternate is accepted while256 is refused. Existing file-content, link and ancestor
tests now assert the intended refusal reason without dropping any old assertion.

Read-only independent review at23:11 finds no required correction in the first five
new files and two strengthened files; the later reservation file has separate review.
Static120 format passes; complexity has only original Help nesting4/3. Script119
failed before invoking format because a literal index replacement accidentally
changed its output-date path. Preserve the original script. Its empty owned
D:/NeNeCommander/outputs/directory-merge-20261199/static-119/temp directory remains;
it contains no product proof and requires final cleanup inspection with the task.
Corrected120 uses the intended dated root; no failed product test is relabelled.

121 starts23:13JST and selects ONLY234 still-unresolved original45 source locations,
retaining113 previous exact-tuple detections. Enclosing spans may include incidental
neighbors. The test filter includes the original directly affected consumers, omitted
callers from111 and the new cases:1305 tests discovered. Complete mutation/original90/
VSTest4 are unchanged. This is diagnostic, NOT all29-owner acceptance or a combined
score. Fixed inputs must remain unchanged while it runs; the runner restores normal
consumer DLLs and checks inputs afterward. Exact original failed reports remain.

Commands are pwsh -NoProfile -File with absolute evidence-root runner basenames:
run-native-boundary-114.ps1,115.ps1,116.ps1,117.ps1,118.ps1 (each retains the full
run-native-boundary- prefix); run-native-static-119.ps1; run-native-static-120.ps1;
run-native-residual-diagnostic-121.ps1. Each stages/start/result JSON records exact
dotnet arguments, hashes and results. Evidence root remains
D:/NeNeCommander/evidence/directory-merge-20261129.

Final native acceptance, input/coverage/CodeQL reconciliation, App composition82,
final review and normal-hook local save remain. Publication/main/release stays held.
No cleanup of unfinished worktrees or evidence is due.

## Current execution — November29,23:41JST

121 is complete:1281.397287s, restricted32.29%, normal consumers restored and all
fixed inputs unchanged.125 matches all347 original residuals:113previous plus39
additional detections,195 still unresolved. These are exact detection records, not
a combined acceptance score. Original29-owner45 still fails76.7582%; final scope
remains29owners because review did not establish immutable successful reuse units.

126 applies reviewed122's10 new tests and124's22 existing-case reason assertions.
Build0warnings/errors and32cases/0skips pass. Total since98 is117newcases18files and
35strengthened cases10files.127 format passes but finds two NEW test complexity
violations: VerificationRace source-readback case cognitive11/10; PreparedIdentity
metadata-change case42/40lines. Original Help4/3 remains separate. Preserve127 and
fix only these two, rerunning their8affected rows after the structural correction.

No verification remains running. Exact current recovery and next candidates are in
evidence/directory-merge-20261129/continuation-128.txt. No product changes since45;
no publication/main/release/cleanup. Final native acceptance, proof reconciliation,
CodeQL/App82/finalreview and normal-hook save remain. Next free evidence129.

## Closing at hide's stop request — November 29, 23:45 JST

hide asked to stop at a good boundary and prepare the daily report/handoff while
129 was already running. Only that eight-case check and final static 130 completed;
no subsequent product test, mutation, correction or feature work starts.

Exact commands: `pwsh -NoProfile -File` with the absolute evidence-root scripts
`run-native-boundary-129.ps1` and `run-native-static-130.ps1`. 129 builds the native
test project in Release without restore with zero warnings/errors, then passes
all eight affected rows with zero skips. It extracts target-change setup from one
race callback and expected identity-failure assertion into a named local owner;
no product condition or test assertion is removed. `test-structure-changes-129.json`
records exact before/after hashes; `native-stages-129.json` contains every expanded
command and execution time. All fixed inputs are checked after execution.

Static 130 passes formatting. Both new 127 test complexity findings are resolved.
The underlying Inspect command still exits 1 for the original Help nesting 4/3
finding, with no unexpected finding; the wrapper returns 0 for that separated
result. This is not a global complexity success or a waiver. Original 127 remains.

Native 45 remains failed at 76.7582049564635% against 90%. 121/125 are restricted
diagnostic evidence: 152 exact original residual detections, 195 unresolved, not
a reconstructed whole score. Test-only additions total 117 new cases in 18 files
and 35 strengthened existing cases in ten files. 126/129 have no new mutation proof.
Final 29-owner acceptance, current coverage/CodeQL/input reconciliation, normal App
composition and integrated review remain. The final scope has not been narrowed
because proposed immutable successful reuse units were not established.

Closing manifests/read-back are `closing-inputs-134.json` and `closing-state-134.json`.
The normal local save and Commit-mode hook result are `closing-save-135.log` and
`closing-save-135.json`. The rewritten daily report/handoff supersede prior running
statements; their pre-closing versions remain as `before-closing-131-*.md` evidence.
Resume only on hide's instruction. Publication/main/release stays held and unfinished
D work/evidence remains; no cleanup is due and no rejected cleanup action is pending.

Closing save attempt 133 stopped at `git diff --cached --check` before any commit
or hook because one added test file had an extra blank EOF line. Its original log
and result remain. `closing-newline-134.json` records removal of exactly one CRLF
suffix from WindowsDirectoryCopyAdmissionBoundaryTests.cs; all preceding bytes and
syntax are unchanged. No behavior test is repeated. Final manifests/read-back use
134 and the normal closing save uses 135. This is closing whitespace hygiene only;
the stop and all unfinished technical acceptance remain in force.

## Resumption and focused native proof — November 30, 07:31 JST

hide resumes continuous milestone development; the November29 stop is superseded.
Readback02 matches clean d2c2b48/all1,757 fixed inputs and normal consumers with no
runner. Readback01's incorrect native-consumer framework path failed without mutation
and remains preserved. No product input changed since native45.

Three new native test files add13 cases covering initial refusal before child effects,
changed nested source before alternate-root creation, file-only overwrite/kind/exact
membership verification, metadata change during comparison and held-content cancellation
before allocation/I/O plus final EOF. Build04's unused using/redundant cast are corrected
in05; clean build05 passes10 cases and preserves3 setup failures (missing parent
directories before product invocation). Corrected06 passes only those3 rows with
zero skips and a clean build; the other10 successes are reused.

Static07 format/Commit-mode conformance112/security24 pass. Complexity Inspect retains
only original Help nesting4/3 and exits1; this is not a global pass or waiver.
All exact commands/times/input hashes are under
`D:/NeNeCommander/evidence/directory-merge-20261130`, including native-stages04/05/06,
test-changes03, analyzer-corrections05, fixture-corrections06 and static07 artifacts.

Diagnostic08 starts07:30:23 with1,760 frozen inputs,77 original unresolved locations
in6directly affected owners,1,328 direct-consumer tests, originalComplete90/VSTest4.
It covers tests126/129 and today's additions, retains118 unrelated unresolved locations
and earlier detections separately, and must restore normal consumers afterward.
Result remains pending; original native45 failure76.7582% is not relabelled.
Preparation's parse failure and unexecuted span-end correction remain preserved.
No synthetic combined score or final29-owner acceptance is claimed.

Independent read-only review is running. Current coverage/CodeQL/App composition and
final29-owner acceptance/review remain. No publication/main/release/cleanup occurred.
See [current report](../reports/2026-11-30-directory-merge-daily-report.md) and
[current handoff](../handoffs/2026-11-30-directory-merge-handoff.md).

## Independent read-only review — 07:35 JST

The final static safety-path review found no required correction. Complete batch
admission, frozen original identities/reservations, exact child decisions, retained
effects, qualified evidence and selective nonrecursive deletion were examined with
ordinary/WSL consumers. The new13 cases and126/129 changes retain the original
content/effect assertions. All949 product input hashes match native45. No edit,
build, test or cleanup ran in this review. Exact conclusions/limits are preserved
in evidence/directory-merge-20261130/independent-review-10.json. Native45 remains a
failure and final29-owner acceptance/current proof alignment/App composition remain.

## Native diagnostic result and next focused proof — November 30, 07:44 JST

Diagnostic08 completed at07:37:09 after406.3522611seconds. Its restricted result is
FAILED40.74% at the unchanged90% threshold;65mutants were tested and16uncovered.
All1,760 fixed inputs match and the normal consumer build/restoration pass.
Exact ledger11 matches77 selected original tuples and all347 original residual
records:29 additional detections,181 total recorded detections,112 survived and
54 uncovered. These are location-level records only, never a combined whole score.
Original29-owner45 remains the last complete failed acceptance.

Static independent review10 found no required correction and949 product hashes
remain unchanged. The next test-only addition12 adds11 cases across3newfiles plus
one method in VerifiedSourceDeletionBoundaryTests. It checks cancelled ordinary
preflight, an earlier file changing during later-root capture, two same-name
directories reserving one merge target in both orders, denied ordinary listing,
planning's initial/final source and final target rechecks, held file/directory
metadata changes, and cancellation before ordinary deletion structure observation.

Build13 fails only IDE0200 for a needless lambda around a supported assertion method
group. Correction14 restores that method group with no assertion change.
Build14 passes zero warnings/errors; all11 new rows pass with zero skips.
The earlier13 cases remain mapped to05/06. Today's total is24 new cases in6newfiles
and one existing-file addition; no product source has changed. Exact commands are
in native-stages13/14; entry command is
`pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261130/run-native-boundary-14.ps1`.

Static15 now checks only the four newly changed files; no product test is repeated:
`pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261130/run-native-static-15.ps1`.
Its result is not yet recorded here. All original compiler/fixture/tooling/diagnostic
failures remain. Further residual investigation precedes final29-owner acceptance;
current coverage/CodeQL/App composition reconciliation and final local save remain.
No publication/main/release/cleanup has occurred.

## Additional boundary proof and diagnostic21 — November 30, 07:55 JST

Static15 passes formatting and retains only the original Help nesting4/3 finding.
Addition16 introduces12 cases across4new files: both full planned-directory endpoint
identities, qualified planned membership before target observation, nonrecursive
deletion with unexpected children, final drive re-admission before deletion, changed
artifact anchor metadata, preserved native failure cause, drive-root argument
admission, single-attempt planner ownership and late occupied exclusive roots.
Build17 passes with zero warnings/errors and all12 cases pass with zero skips.
Today's total is36 new cases in10newfiles plus one existing-file addition.

Static18 fails only because new files were written with LF instead of required CRLF.
Correction20 preserves normalized text exactly, removes only extra trailing newline
and normalizes line endings; no condition/assertion changes. Static20 formatting
passes and complexity retains only the original Help finding (underlying exit1,
not a global pass). Preserve18 and test-line-ending-correction20. The17 behavior
proof is reused; line endings do not justify replaying the same behavior tests.
A pre-build removal of an unused using in16 is reflected in the fixed17 manifest.

Adversarial19 runs29 newly added safety rows three times:29/29 each, zero skips.
Commit-mode checks pass112normative rules and24registered adversarial cases.
Exact commands, inputs, TRX and exits are in native-stages17, native-format18/20,
native-complexity-stage20, native-adversarial19 and native-conformance19.
Entry commands use `pwsh -NoProfile -File` with:
- `D:/NeNeCommander/evidence/directory-merge-20261130/run-native-boundary-17.ps1`
- `D:/NeNeCommander/evidence/directory-merge-20261130/run-native-static-18.ps1`
- `D:/NeNeCommander/evidence/directory-merge-20261130/run-native-static-20.ps1`
- `D:/NeNeCommander/evidence/directory-merge-20261130/run-native-adversarial-19.ps1`

Diagnostic21 starts07:54:30 with1,767 fixed inputs and1,351 direct-consumer tests.
It selects81 original unresolved tuples in8owners directly affected by today's
tests12/16. Source bytes are exactly equal to native45; enclosing source spans and
original tuples are preserved. It retains Complete/original90/VSTest/concurrency4.
No final result is available. Product/tests/tool/dependency inputs stay frozen
until normal-consumer restoration and input reconciliation complete. There is no
reliable intermediate completed-mutant counter or measured completion forecast.
Runner: `D:/NeNeCommander/evidence/directory-merge-20261130/run-native-residual-diagnostic-21.ps1`.

Previous181 detections and85 unrelated unresolved records remain distinct; no
combined whole score is claimed. Native45 remains failed. Final29-owner acceptance,
current native coverage/CodeQL/reuse alignment and normal App composition remain.
No product change, new dependency/gate/threshold, publication/main/release or cleanup.
## Unchanged acceptance-unit reconciliation — November 30, 07:58 JST

Read-only reconciliation23 confirms all1,767 current fixed inputs and949 unchanged
product inputs. Relative to successful Application68, the only changes are28new
and11modified native test files, plus5Application test files with exactly one CRLF
appended and every preceding character unchanged. The289Presentation reuse inputs
and32dependency/tooling inputs match exactly. Original Application63/68 and separate
Presentation29/75/76/80 proof remain reusable at unchanged thresholds. Their original
result/coverage/reuse artifacts are independently hashed in reuse-readback23.
No product suite is rerun for input reconciliation.

CodeQL67's unchanged product-source analysis retains its original buildless
diagnostics and extraction limits. It does not cover the later native test additions
and changes. Current source-archive alignment remains part of final proof; this
read-back does not relabel old whole-assembly hashes or assemble mutation percentages.

Exact command:
`pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261130/reconcile-reuse-23.ps1`.
## Final native acceptance and current-source analysis — November30,08:13JST

Diagnostic21 finishes at08:08:24 after833.7168121seconds. Its restricted score is
FAILED50.39% against90; original result and logs remain. Restoration succeeds and
all1,767fixed inputs match. Exact tuple reconciliation24 maps all81selected originals:
18additional detections,199recorded detections,95survived and53uncovered among the
347original residuals. These are location records only; native45 remains the last
completed29-owner acceptance failure. No combined mutation percentage is asserted.

Current native coverage26 reuses the successful normal restoration build21 and
passes1,344cases with zero failures;7opt-in live-WSL cases remain unexecuted without
their dedicated root parameter. Reconciliation27 independently matches the XML-wide
branch counts and selects the same29owners:1,218/1,306branches,93.26186830015314%
against90. All29source hashes and all1,767fixed inputs match. Exact arguments/TRX
and environmental skips remain in native-stages26/coverage26/selected-coverage27.

Final acceptance28 starts08:12:26 on those1,767fixed inputs, the original29owners,
the current complete direct-consumer filter, Complete/original90/VSTest/concurrency4.
Runner launch PID17112. It must restore normal consumers and compare every input
after completion. Keep inputs frozen and do not run tests against its instrumented
consumer. No final score is available. Previous45 duration5687.995119seconds
(94m48s) is historical, not a forecast; there is no completed-mutant progress counter.

CodeQL29 starts independently at08:13:17 (launch PID2532), using a complete immutable
owned-source snapshot under today's D output root, including late native tests.
It uses the same canonical164-rule buildless suite and seven already resolved
reference DLLs with hashes. It does not build or mutate the active native consumers.
Analysis, exact archive/source reconciliation and diagnostics review remain pending;
do not carry old67 compiler/extraction counts forward without checking current SARIF.

Exact entry commands (`pwsh -NoProfile -File`):
- `D:/NeNeCommander/evidence/directory-merge-20261130/reconcile-residual-24.ps1`
- `D:/NeNeCommander/evidence/directory-merge-20261130/run-native-coverage-26.ps1`
- `D:/NeNeCommander/evidence/directory-merge-20261130/reconcile-native-coverage-27.ps1`
- `D:/NeNeCommander/evidence/directory-merge-20261130/run-native-acceptance-28.ps1`
- `D:/NeNeCommander/evidence/directory-merge-20261130/run-codeql-final-29.ps1`

Readonly process observation initially failed in the restricted shell; the ordinary
approved elevation then inspected only the diagnostic21 descendant tree and found
fresh active test hosts. No process was stopped or modified. No product source,
public branch/PR/main/release or cleanup changes have occurred. Application and
Presentation reuse23 remains valid; normal App composition still awaits accepted28.
## Current CodeQL reconciliation — November 30, 08:28 JST

Canonical buildless CodeQL29 completed at08:20:06 with164rules and0findings.
Reconciliation30 matches all1,767 current proof inputs and the archive bytes of
all1,558 owned C# sources; expected/successful extraction notices cover those same
sources. It is current source analysis, not compiler-traced or remote proof.

Diagnostic comparison36 matches448 compiler-error/extraction records to67 after
normalizing only the snapshot-root path:115compiler errors,18file summaries and
315extraction messages. The prior89 review remains applicable to unchanged native
imports and the six extraction-message files. There are2,116 compiler messages;
384 raw difference records (192old/192current) are exclusively CS1701 assembly
identity and CS8632 nullable-context warnings. Their locations/frequencies are not
claimed identical. All seven supplied reference hashes match. Six dependency
restore failures and eight unresolved types remain explicit extraction limits;
313 resolved references and zero unresolved references do not erase those limits.

The reader33 failed on an absent optional locations property;34 exposed warning
and snapshot-root differences;35 failed because a foreach body used the unset
pipeline variable. Correction36 uses its iteration variable and passes. All original
scripts/errors/differences remain; product source, tests and analysis were unchanged.
No CodeQL rerun was needed. Exact entry commands use pwsh -NoProfile -File with
reconcile-codeql-30.ps1 and reconcile-codeql-diagnostics-36.ps1 in today's evidence.

Prepared composition37 replaces neither original82 nor failed45. Its guard requires
successful completed mutation28, normal restoration and all1,767 unchanged inputs
before the normal App build/four-layer consumer comparison. It is parsed but not
executed. Final mutation28 remains running; no final native score or acceptance,
publication/main/release or cleanup is claimed. Inputs remain frozen.
## Final review preparation and existing UI correspondence — November 30, 09:25 JST

Read-only health39 observes the original mutation28 runner and new owned test hosts
at 09:09 JST. No completion result or intermediate mutant count exists. The launcher,
inputs and tests are not changed. It is process evidence, not a percentage or ETA.

Presentation reconciliation40 reads the original Complete29 JSON directly: 169 of
178 executable mutations are detected (94.9438202247191%), agreeing with its rounded
94.94 log. The older narrative94.9367 was a transcription error and is corrected
above; the report/log stay unchanged. The six unchanged owners within that one
original report have106/111 detected (95.4954954954955%, original90 threshold).
All five residuals remain counted. This is one retained-report projection for the
existing reuse boundary, not a synthetic sum with the changed owner's fresh75 result
and not a per-file/whole-layer claim. Existing23 verifies289 relevant Presentation
inputs and the separately reviewed Application63/68 dependency changes.

The isolated UI source manifest20 has187 App inputs, all still matching. Original
English/Japanese/Simplified-Chinese launch and passed receipts still record43 checks
per locale, exit0, unchanged settings/input desktop and no input injection or desktop
switch. The old Presentation DLL matches the exact dependency hash recorded by20.

Standalone helper42 performs read-only PE inspection against that saved DLL and the
current normal Presentation DLL. Its offline restore/build pass with0warnings/errors.
All1258 TypeDef/TypeRef/TypeSpec/AssemblyRef/ModuleRef binding rows match; six projection
owners have136 equal normalized method records. The known changed TransferResultFacts
control correctly differs at ReadSteps and its added lambda. No product assembly is
loaded or executed, and native28/current consumers are untouched. Exact arguments,
assembly/source hashes and output are in ui-method-prepared42/run42/observation42.

Independent read-only review43 requires a scope clarification, retained in44:
"constants" in42 means IL literal constants only. Field/parameter Constant metadata,
FieldRVA bytes and callee implementations are not compared. Equal names/signatures
cannot establish equal transitive behavior. Within the stated normalized IL and
listed attributes/signatures/local/exception/token-binding scope, review finds no
concrete mismatch. Original42 remains unchanged and is not a whole-assembly or new
runtime equivalence claim. The old native preflight within43checks is not rebranded
as new current preflight; Application63/68 and native26/pending28 cover changed behavior,
with final App37 still pending. ui-proof-correspondence44 binds these limits and receipts.

Local PR preparation41 summarizes the final feature, selected proof, exact reuse and
remaining limits. It explicitly remains unpublished and pending native28/App37/final
reconciliation. No PR/Ready/main/Preview or cleanup occurs. A broad raw-text lookup
matched large JSON lines and was stopped; structured report parsing supplied40 without
changing any source, original result or running verification process.

While28 runs, the separate#561 worktree records clipboard investigation and a proposed
capture/completion contract in local commits7d58644/eab9fd6/a678ce4. Its diagnostic
helpers use synthetic memory only after isolated-station creation failed before any
clipboard access. The approved public-only Claude consultation returned429 weekly
usage exhausted; no design advice was obtained. Those sources, exact failures, review
limits and next steps belong to that branch's dated quality/report/handoff, not this
feature's production acceptance or publication packet.

## Final added-test review — November 30, 09:35 JST

Independent read-only review47 covers the later23 native cases from12/16 at their
final14/20 text. It finds no required correction: the tests use real native observation,
gateway-created snapshots or existing boundary inputs, and assert rejection reason,
ordering, no unwanted creation/deletion and content/baseline retention. No unreachable
factory state used solely to increase a score is found. The existing test file adds
one method without weakening earlier assertions. The reviewer performs no build,
test, edit or cleanup. This completes independent coverage of today's36new cases;
mutation28 and normal composition37 still determine their remaining acceptance.
## Record-closure evidence correspondence — November 30, 09:43 JST

Read-only reconciliation49 verifies all1,767 current frozen inputs. Of949 product
inputs,930 match the original29 manifest exactly; all19 changed originals match
10688dc through Git's original checkout-byte filters. The complete saved source
diff changes method bodies/private helpers and one internal nonvirtual DirectoryAt
method. Eight files contain records, but their declarations, bases, modifiers,
constructors/copy constructors, RestrictDerivation and public abstract requirements
are unchanged; the remaining11 changed owners are ordinary classes.

All30 selected closure-tool/project/lock/compiler inputs match. Original closure30
remains exit0,176abstract records/159visible roots/zero failures; its raw result is
preserved with hashes as record-closure-original49. This reuses the unchanged
external closure contract only: current assembly bytes and runtime behavior are
not asserted equal to the original four assemblies. Application63/68,
Presentation75/76 and native26/28 own the changed behavior proof. No build/test ran.

Exact command: `pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261130/reconcile-record-closure-49.ps1`.
Read-only discovery encountered two incorrect filename guesses before reading the
actual ADR/closure runner/result; no mutation, source change or verification rerun
occurred. Native28 remains pending; its inputs are unchanged.
## Final native acceptance and normal App composition — November 30, 09:58 JST

Final native28 completes09:54:16 after6,110.4677927seconds (1h41m50s), exit0.
Independent readback46 verifies29 exact report/current source texts and all1,767
frozen inputs. Its original Complete/VSTest4/90% result is1,346detected of1,493
executable mutations,90.15405224380441%; the original log rounds90.15. The147
remaining executable residuals stay in that same report and denominator. No prior
restricted run is added to this score. Original failed45/08/21 remain unchanged.
Normal-consumer restoration passes with0warnings/errors and exact original/native
test DLL equality. Current coverage26/27 remains1,344pass/7explicitliveWSLskips and
1,218/1,306branches (93.26186830015314%). No duplicate mutation or test run started.

Guarded App37 then builds the normal Release App in about30seconds, exit0 with
0warnings/errors. All four normal Domain/Application/Infrastructure/Presentation
assemblies equal their App consumer SHA-256. This is composition proof, not a new
native/UI launch, physical input test or release. The final App build updates the
normal Presentation DLL from42's319DD92C... to7C8B0252... . Read-only helper52 is
therefore run against the actual final DLL:1258 type-binding rows and136 methods
in the six unchanged UI owners match the retained original UI assembly; the two
known TransferResultFacts differences remain. No helper rebuild/product test ran.
Review43's method/metadata limits, including untested field/parameter constants,
FieldRVA, callees and transitive behavior, remain explicit. Original42/44 are kept.

Exact entries are pwsh -NoProfile -File for reconcile-final-native-46.ps1 and
run-final-composition-37.ps1 in today's evidence. ui-method-run52 records the full
dotnet argument list and exact original/final/helper hashes. Application63/68,
bounded Presentation units40/75/76, current CodeQL29/30/36 and closure49 retain their
separate stated scope. This is selected technical evidence, not a new single
full/deep or whole-layer gate result. Final independent evidence review is pending.

The updated unpublished PR draft53 records completed28/App37 and changes the final
squash title to feat(files)! with a Japanese BREAKING CHANGE footer because the
public TransferConflict.Create contract now consumes TransferConflictTarget. All
callers migrated together; earlier local history is preserved, not rewritten.
GitHub compare75d22c9...main is identical (ahead0/behind0); no current base integration
or evidence rerun is needed. Publication/main integration/cleanup remain pending.

During the wait, independent Issue536 research and a synthetic ranking helper were
saved in D:/NeNeCommander/worktrees/issue-536-search-design (docs/536-search-design,
commits0137b0c/958f29e). The helper passes15,837 checks including7,905 exhaustive
short pairs, with explicitly provisional Unicode/size semantics and no performance
acceptance. Its dated proposal/report/handoff own all trial details and the retained
preparation failure03. No search production/acceptedADR/visual handoff exists; no
search source or test changed this feature's frozen inputs. Clipboard561 remains
separate at a678ce4. All unfinished work/evidence stays retained.
## Independent final acceptance review — November 30, 10:00 JST

Review55 independently verifies the original native score/status/source hashes,
current1767inputs against coverage/CodeQL manifests, original branch counts/TRX,
CodeQL164rules/zero findings/1558archive bytes and extraction limits, separate
Presentation reuse units, closure49 scope, App37consumer hashes and final UI52.
It finds no new required correction. The review is read-only and starts no edit,
build, test, cleanup or remote action. PR55 supersedes53's pending review row;
43's limits and original45/08/21failures remain visible. Selected technical acceptance
is complete; normal-hook local save, public PR/main integration and cleanup follow
as distinct facts. No further Preview is requested.

## Publication, permanent evidence and cleanup — November 30, 12:03 JST

hide explicitly approved publication of accepted `83eaaab`, Draft PR creation and
normal squash integration into main, with no additional Preview. This new approval
supersedes the historical automatic refusal 58 for that scope; the refusal and
approval60 remain recorded. The public destination and authenticated owner were
read back as `hideyukiMORI/NeNeCommander`, repository 1354826314, owner 14159242,
with push/admin rights. Main was unchanged at 75d22c9 and no branch PR existed.

The ordinary push succeeded. GitHub connector PR creation returned 403, Resource
not accessible by integration; the authenticated GitHub CLI created the same
prepared 55 body as Draft [PR #598](https://github.com/hideyukiMORI/NeNeCommander/pull/598).
The correct head/base, CLEAN/MERGEABLE state, no unresolved review, unchanged
dependency inputs and applicable checks were verified before Ready and squash.
No protection was bypassed and no new full/deep CI or product test was requested.
The selected final proof and independent review 55 were reused unchanged.

PR 598 merged at 11:55:50 JST as `1d248109d0b23b93529301ebc1c203b3d087883b`;
Issue 560 closed at 11:55:51. Local main was fast-forwarded and clean. Its complete
tree `925c4cac7defe2a1ace24193efd4d326634a57cd` equals accepted 83eaaab exactly.
Records 61 preserve the remote and local readbacks. No further Preview was created.

The permanent collection is
`D:/NeNeCommander/evidence/directory-merge-20261130/completed-directory-merge-64/`.
Nineteen generated-output owners from the worktree and four output roots were moved
as the original NTFS directory objects on D. The 23 directory IDs, complete relative
metadata for 44,079 files / 2,529,925,727 bytes, and 22 link definitions matched before/after.
All 4,878 ignored files were covered and there were no unsaved or untracked changes.
No original failed/interrupted evidence was deleted or converted into a passing
claim. This is original-object preservation, not a portable archive or copied-byte
hash claim; retained absolute historical link targets can require the relocation map.

The exact output roots were `D:/NeNeCommander/outputs/directory-merge-20261128`,
`directory-merge-20261129`, `directory-merge-20261130` and the empty erroneous
`directory-merge-20261199` under that same outputs parent. All four original paths
are absent. The clean `D:/NeNeCommander/worktrees/issue-560-directory-merge` was
removed at 12:03:17 after a fresh no-change/no-untracked/no-ignored check, no active
process references, integrated-tree equality and permanent-directory ID checks.
Branches/commits and every unrelated unfinished worktree/output remain.
No cleanup hold remains for 560.

The original search 536 experiment 66 referenced the normal Application and Domain
DLLs in 560. Record 66 maps both to `completed-directory-merge-64/worktree-ignored/`
with the same `src/.../bin/Release/net10.0/...dll` suffix. Their original SHA-256 values
were verified again at the permanent destinations. The original experiment files
remain immutable; the next experiment must use the mapped paths. No 536 process was
running. Its failed review conditions are separate from 560 acceptance.

Read-only cleanup review 67 found no important scope omission and verified all 23
unit mappings and 22 link-target coverage. Its two follow-up conditions, final residual
inspection and both 536 DLL destination hashes, were implemented in cleanup 67.

Exact operations, all exit0 unless stated:

- `git push -u origin 83eaaabd649737b85415206c62b71b988ba5df54:refs/heads/feat/560-directory-merge`
- `gh pr create --repo hideyukiMORI/NeNeCommander --base main --head feat/560-directory-merge --draft --title <pr-title-53.txt contents> --body-file D:/NeNeCommander/evidence/directory-merge-20261130/pr-body-55.md`
- `gh pr ready 598 --repo hideyukiMORI/NeNeCommander`
- `gh pr merge 598 --repo hideyukiMORI/NeNeCommander --squash --match-head-commit 83eaaabd649737b85415206c62b71b988ba5df54 --subject <pr-title-53.txt contents> --body-file D:/NeNeCommander/evidence/directory-merge-20261130/pr-body-55.md`
- `git fetch origin main` and `git merge --ff-only origin/main`, followed by full tree-hash and clean-status readback.
- `C:/Users/info/AppData/Local/Programs/Python/Python312/python.exe D:/NeNeCommander/evidence/directory-merge-20261130/inventory-preservation-63.py before`
- `pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261130/preserve-original-trees-64.ps1`; this invokes the same inventory63 with `after`.
- `pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261130/cleanup-worktree-67.ps1`

Read-only setup diagnostics included sandbox Git ownership/CIM access refusals,
an incorrect `SearchAsyncProbe.csproj` lookup (the file is `SearchAsync.csproj`),
and a nonexistent optional preview-evidence search path. The broad script search
was interrupted after locating the exact prior scripts; bounded reads and the
per-command Git safe-directory declaration corrected the reads. No source change,
product failure, unsafe cleanup retry or test rerun followed those diagnostics.

[Issue #599](https://github.com/hideyukiMORI/NeNeCommander/issues/599) owns this
completion-document update. Its verification scope is text, local links, diff and
normal commit hooks only. CodeQL buildless/extraction limitations, physical input,
OS close and all-provider limits remain as stated above; no new environmental
acceptance is inferred from publication or cleanup.
