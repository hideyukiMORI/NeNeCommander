# Directory-content merge: implementation and proof plan

Issue: [#560](https://github.com/hideyukiMORI/NeNeCommander/issues/560).
Decision: [ADR-0096](../adr/0096-qualified-directory-merge.md), accepted design; implementation in progress.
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
