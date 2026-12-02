# Directory merge daily report — November 30, 2026

Status: directory merge #560 is accepted, integrated through PR #598 and cleaned up.
The chronological entries below retain the earlier state at each recorded time.
No additional Preview was requested or created.

## Initial scope and invariant

Issue #560 / accepted ADR-0096 continues in
`D:/NeNeCommander/worktrees/issue-560-directory-merge`, branch
`feat/560-directory-merge`, saved HEAD d2c2b48. Main remains separate at 75d22c9.
The November 29 stop is superseded by hide's new continuous milestone-development
instruction. Product changes and verification use the same normative scope.
No additional Preview has been requested.

The existing FileOperationGateway/TransferExecution, native tree-copy, verifier and
nonrecursive VerifiedSourceDeletion remain canonical. Complete-batch reservations,
original source facts, exact target consent and child receipts must survive refusal
or cancellation. Only verified selected sources may be removed; skipped entries
and required source directories remain. No product input has changed since native45.

Evidence: `D:/NeNeCommander/evidence/directory-merge-20261130`.
Raw output: `D:/NeNeCommander/outputs/directory-merge-20261130`.
Keep both preceding dated evidence/output roots and the unfinished worktree.

## Resumption and focused tests

Readback02 confirms clean d2c2b48, all 1,757 closing inputs unchanged, no active
verification runner and exact Domain/Application/Infrastructure normal-consumer DLL
parity. Readback01 failed only because it used the Domain framework directory for
the native test consumer; its original script/log remain and 02 corrects that path.

Three test files add 13 cases:

- WindowsDirectoryCopyInitialOutcomeTests: pre-cancelled admission, changed drive
  type, denied source enumeration, and changed nested source before alternate-root
  creation. Refusals assert empty effects/children/artifacts and preserved content.
- WindowsTreeVerificationAdmissionTests: file-only overwrite, file/directory mismatch,
  source metadata changing during target observation, and missing/surplus membership.
  Exact refusal reasons establish which guard rejected the attempt.
- VerifiedHeldContentAdmissionTests: cancelled held read/compare before buffer
  allocation and native I/O, unequal same-length bytes, and cancellation at final EOF.
  Allocation is sampled synchronously before awaiting, after warming the same call;
  token and unchanged-content assertions remain independent.

Build04 failed on an unused using and redundant cast. Correction05 removes only those
two analyzer findings; Release build05 passes with zero warnings/errors. Test05
passes ten cases and fails three during fixture setup, before product invocation:
the test harness does not create missing parent directories. Correction06 creates
those two fixture parents and reruns only the three affected rows: 3/3, zero skips,
build zero warnings/errors. The unchanged ten successes are reused. All original
failure logs and TRX remain; this is not a claimed single 13/13 execution.

Static07 passes new-file whitespace verification and Commit-mode conformance:
112 normative rules and 24 registered adversarial cases. Complexity Inspect still
exits 1 for the original KeyboardHelpPresenter nesting 4/3 finding, with no new
finding. That unrelated result is separated, not suppressed or called a global pass.

Exact expanded commands, timestamps, exit codes and input hashes are in
`native-stages-04/05/06.json`, `native-inputs-04/05/06.json`,
`native-format-07.json`, `native-complexity-stage-07.json` and
`native-conformance-07.json`. Entry commands:

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261130/run-resume-02.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261130/run-native-boundary-04.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261130/run-native-boundary-05.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261130/run-native-boundary-06.ps1
```

Static07's exact tool commands are recorded in its JSON artifacts. No successful
unchanged product suite was restarted for formatting, documentation or a workflow stage.

## Current diagnostic and independent review

At 07:30:23 JST diagnostic08 starts with 1,760 fixed inputs. It selects only 77
original unresolved native45 locations in six owners directly exercised by the
November 29 final test additions126/129 and today's 13 cases: VerifiedFileContent,
WindowsDirectoryCopy, WindowsLocalTreeCopy, WindowsDirectoryVerification,
WindowsTransferBatchObservation and WindowsOverwriteAttempt. The original direct
consumer filter is retained and extended to include the two newly named test classes.
The runner discovers 1,328 tests. Its final result remains pending.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/directory-merge-20261130/run-native-residual-diagnostic-08.ps1
```

The Complete level, original 90% threshold, VSTest and concurrency4 remain unchanged.
The successful normal build06 is reused; pre-run DLL parity is checked. The runner
must restore and verify normal consumers and unchanged fixed inputs afterward.
`residual-mutants-08.json` preserves exact original tuples and
`residual-patterns-08.json` their enclosing source spans. The first preparation
script failed parsing before any statement ran; that script/error and the unexecuted
span-end correction are preserved. These are tooling preparation failures, not tests.

The other 118 unresolved original locations and all prior detections retain their
previous evidence. Do not synthesize an acceptance percentage from restricted runs.
Native45 remains failed76.7582049564635% against90; final29-owner acceptance is still
required. Application68 and the explicitly mapped Presentation units retain their
unchanged successful evidence.

A necessary independent read-only review is checking the final safety path and
new/late tests while inputs are frozen. It may inspect code but cannot edit, build,
test or clean any workspace. No review conclusion is available yet.

## Remaining work and retention

After diagnostic08, reconcile every selected original tuple with the original report.
Resolve meaningful boundary gaps before final selected29-owner acceptance. Then
reconcile final native coverage, CodeQL/source archive and unchanged proof units,
restore current normal App composition, complete independent review and save with
normal hooks. Prepared composition82 still guards on failed45; use a new runner
bound to actual successful final acceptance, without bypassing or relabelling45.

The earlier automatic public-push/draft-PR hold remains recorded until concrete local
acceptance and current authorization/destination evidence are reconciled. No public
push, PR, main integration or release has occurred in this session.
No cleanup is due: all task paths hold unfinished work or unique proof. Preserve the
empty erroneous November29 output `directory-merge-20261199/static-119/temp` for
later inspected cleanup as well. No rejected cleanup command awaits hide.

Read-only discovery also encountered sandbox Git ownership warnings and tentative
path/glob misses. A command-scoped safe.directory was used for this known checkout;
no global Git configuration or repository contents changed for those reads.

Detailed prior evidence: [quality record](../quality/2026-11-28-directory-merge.md).
Current continuation: [handoff](../handoffs/2026-11-30-directory-merge-handoff.md).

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
## Remote destination read-back — November 30, 08:05 JST

GitHub metadata25 confirms repository hideyukiMORI/NeNeCommander (id1354826314)
is public and owned by user hideyukiMORI (id14159242). The connected authenticated
user is the same id/login and has admin/maintain/push permissions. Issue560 remains
open without a milestone; the branch-specific PR search returns no result.
This is read-only destination/ownership evidence, not a remote write or technical
acceptance. The historical automatic publication refusal remains preserved.
Reconcile the concrete accepted result and current continuous-development instruction
before publication. No additional Preview is requested.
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
