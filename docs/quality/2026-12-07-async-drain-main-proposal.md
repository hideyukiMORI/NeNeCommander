# Main-based drain-contract migration preparation — December 7, 2026

Issue: #536 lifecycle design research. Status: isolated candidate verified; no production adoption.

## Invariant and exact candidate

The existing AsyncWorkOwner remains the only framework-task owner. Every admitted task stays
owned through actual completion, observation and cleanup. A typed terminal result prevents
normal close after an observed worker defect; cancellation failures retain their existing
exception path after drain. Candidate run completion releases its own Work/CTS references
without clearing its parent's ordinary/Escape admission slots.

This applies the bounded [ADR-0098 proposal](../adr/0098-terminal-drain-state-and-run-ownership.md)
to actual main5c29c03 inputs. The earlier App/native trial used the unfinished search Draft.
The main preparation includes only five production files: AsyncWorkOwner, WindowShutdownOwner,
new WorkDrainState, CommanderWindow and CommanderApplication. It preserves main's existing
CommandPaletteSession and all unrelated input/render/composition members. No selection or
preview source, new dependency, repository project or second owner is introduced.

The 12-file patch also contains six adapted existing test files and one new four-case boundary
file. Four existing adaptations and the new cases come from the retained98 trial. Main adds
the explicit result discard in OtherPaneNavigationHostTests and the typed constructor lookup/
fixture in NullGuardTests. Their original assertions remain. All18 prior test/helper baseline
hashes match98. CommanderRenderOwnershipTests and WindowShutdownStartingTests remain unchanged.

## Selected proof

149 prepares the source substitutions and patch under the owned D output directory.
`git apply --check --ignore-space-change` succeeds against main without applying the patch.
150 evaluates all six actual projects, checking the exact Compile replacement set and every
listed output path before restore/build. All artifacts remain under the D trial directory.

151 builds the actual main App and Presentation test projects with those substitutions.
Both builds succeed with zero warnings/errors. The focused filter covers owner/close/result,
constructor-null, render-ownership and opposite-pane host boundaries:86passed,0failed,0skipped.
The Application sources and dependency binaries differ from the earlier search-Draft trial,
which justifies this main-specific compilation and boundary run. It is not a repetition merely
for a new commit or a new recording stage.

| Stage | Exit | Observed elapsed seconds |
| --- | ---: | ---: |
| Locked App restore | 0 | 4.256 |
| Actual App build | 0 | 56.242 |
| Locked Presentation test restore | 0 | 2.424 |
| Presentation test build | 0 | 5.860 |
| Focused86case test process | 0 | 6.847 |

The test runner reports2.352s for its own test interval; that differs from the whole process
measurement above. No performance improvement or timing bound is inferred.

## Source and consumer correspondence

153 matches954 handwritten Compile/PDB sources across the six actual projects:9Domain,
428Application,163Infrastructure,156Presentation,49App and149Presentation tests. It records
1,786 post-build engineering-input hashes from unchanged clean main, plus the pre-build
candidate hashes. These are not claimed as a pre-build hash of every repository input.
Four production DLL producers match seven actual App/test consumer copies. The retained
26-file snapshot contains12candidate sources, six DLL/PDB pairs, targets and the TRX.
Generated/XAML PDB metadata is retained; not every generated document is claimed disk-verified.

The actual ShutdownAsync and StopAsync method texts match the previously executed candidate,
after newline normalization. This supports the migration comparison, but dependencies and
unrelated App code differ: the earlier six native143 processes remain separate candidate
runtime evidence, not a new main native run or whole-binary identity. No successful native
case is rerun for this recording step.

All main tracked files remain unchanged and main stays5c29c03. The existing research branch
also receives only this documentation; the product candidate is outside the repository.
No149–153 build/test run failed. Earlier failed trial and recording attempts remain retained separately.

## Concrete implementation preparation

A local Japanese implementation Issue draft, lifetime-implementation-issue-draft-152.md,
now specifies the main-based scope, single-owner invariant, normative ADR0030/0058/0071
reconciliation, directly affected consumers, verification and excluded work. No Issue was
created and no Issue number or implementation branch is invented.

Before adoption, create that separate Issue, migrate main atomically with its proposed ADR,
verify the applicable final format/conformance/record closure and selected branch/mutation proof,
reusing successful units when their relevant inputs match, and bind final source/consumer inputs. Reconcile the unfinished search selection callers
with that same accepted contract before additional feature connection. Focused evidence must
account for the whole public-contract impact under ADR-0061; otherwise select the full gate.
No new coverage/mutation, CI, full gate, release or accepted ADR is asserted here.

## Commands and retained records

Evidence root: D:/NeNeCommander/evidence/search-preview-20261207.
Candidate/output: D:/NeNeCommander/outputs/search-preview-20261207/lifetime-main-149.
Snapshot: lifetime-main-accepted-153 under the evidence root.

```powershell
python D:/NeNeCommander/evidence/search-preview-20261207/prepare-lifetime-main-149.py
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/evaluate-lifetime-main-150.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-main-151.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/record-lifetime-main-153.ps1
```

All commands exit0. Records149/150/151/153 retain exact arguments, substitutions, source and
consumer hashes, test results and durations. The candidate patch and separate main consumer
inventory are preserved. None of this changes pending publication question139: its exact
11d3397/body139 payload excludes these later documents and the new implementation Issue.
The prior automatic publication rejection has not been retried. Keep all unfinished536
work, output and original evidence. No cleanup rejection or due deletion exists.

## Focused branch and mutation proof (157–170)

The final research candidate is now13files:five production files and eight test files.
All production content is unchanged from149. New WorkDrainCombinationTests adds four valid
copied-record combinations through the actual WindowShutdownOwner and a two-argument null
boundary case. This preserves known-case record value equality and proves either worker
defect withholds normal close without republishing it. No test Boolean mode is introduced.

157 collects the first branch evidence from the existing86cases. It finds the owner/shutdown
branches covered but Combine unexecuted.159 builds only the added tests and executes their
five cases, zero failures/skips; it does not repeat the unchanged86cases. Distinct behavioral
evidence is86+5, not one91case main test run. No test assertion or production method is weakened.

| Source | Evidence | Covered branches |
| --- | --- | ---: |
| AsyncWorkOwner, including its owned-run helper | 157 | 114/114 |
| WindowShutdownOwner | 157 | 4/4 |
| WorkDrainState.Combine | 159 | 4/4 |

Original157's0/4Combine result remains. Original160 incorrectly derives0/0counts because its
helper compares branch=true while the collector emits branch=True.161 normalizes this XML
attribute and rejects zero totals; raw coverage and tests do not change or rerun. The new
record's RestrictDerivation methods stay compile-time closure structure, never invoked or
excluded merely to cover their bodies.

162 creates a D-only research mirror of759tracked main source/config/resource files, with
11exact candidate replacements/additions and762final inputs. It keeps the original project
references, lock files and tool pin. There is no Git worktree, product branch or new dependency.
The focused config changes only the mutation file list to the three sources above.

163 runs Complete mutation through the original VSTest runner and90% aggregate threshold.
The selected result is123/125=98.40%, with107Killed,16Timeout and2Survived. No scored mutant
is outside the three selected files. The tool also retains20selected CompileError and
42selected Ignored statuses; these are not relabelled as kills. Individual subtotals are:

| File | Killed | Timeout | Survived | Detected/scored |
| --- | ---: | ---: | ---: | ---: |
| AsyncWorkOwner | 96 | 12 | 1 | 108/109 |
| WindowShutdownOwner | 4 | 4 | 1 | 8/9 |
| WorkDrainState | 7 | 0 | 0 | 7/7 |

The unchanged90threshold applies to this selected aggregate, not each table row. No whole-layer
score is claimed. Stryker reports76initial test entries; the MTP91distinct case evidence has a
different count and is not substituted into that log. Its earlier candidate-generation phase
reports an existing unrelated WindowAdjustmentKeyHintPresenter CS0165 safe-mode observation;
166 verifies that no scored mutant escaped the explicit file selection.

Both survivors remain in the raw score.1678 swaps the null-coalescing operands only after the
both-nonnull case was handled, so the same original exception is selected in every reachable
case.1765 removes an outer defectObserver null guard; the immediately called AsyncWorkOwner
constructor rejects that same null with the same parameter name before any work/cancellation
allocation. Stack origin can differ and is not a promised contract. No exclusion, baseline or
claim of100%killed is added. Timeout retains the tool's detected classification, distinct from
an assertion kill.

The mutation process takes187.959s and its normal restoration build takes2.136s. All five
stages succeed. Original normal Presentation producer and consumer hashes are restored and
all762inputs remain unchanged at restoration. No further mutation is needed for the later
newline-only test correction.

## Final formatting and source retention

167 requests formatting for the candidate files through the Presentation test project. The
formatter skips referenced production projects; this is evidence for the eight test files,
not a format claim for the three product types. It reports only the new test's LF endings.
168 keeps that original file and corrects only CRLF in a separate final source and mirror copy.
The corrected-file format check succeeds. The prior seven test inputs/diagnostics are unchanged.
Final production format/conformance remains part of formal adoption, as already specified.

169 binds the final13candidate files; normalized patch164 is unchanged and its apply-check
remains valid.170 verifies150current handwritten test PDB inputs, all five unchanged normal
product binaries from153,761unchanged mirror inputs and the single proven CRLF-only delta.
The31-file permanent snapshot retains all13final sources, original LF source, normal main test
DLL/PDB, four mirror DLL/PDB pairs, raw mutation/coverage/TRX and focused configuration. Original
compiled source checksums remain tied to their original LF file; the final CRLF source is
explicitly text-equivalent, not falsely claimed as the same byte checksum.

Exact additional commands:

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-main-combination-159.ps1
python D:/NeNeCommander/evidence/search-preview-20261207/read-lifetime-main-coverage-161.py
python D:/NeNeCommander/evidence/search-preview-20261207/prepare-lifetime-main-mutation-162.py
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-main-mutation-163.ps1
python D:/NeNeCommander/evidence/search-preview-20261207/read-lifetime-main-mutation-166.py
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/record-lifetime-main-final-170.ps1
```

157/167/168 receipts preserve the exact direct coverage/format commands. The first format exit2
and bad derived160summary remain; subsequent corrections do not replace them. Final snapshot
is lifetime-main-accepted-170 under the evidence root. The local Issue draft152 now includes
this13file scope and selected proof. Read-only165 confirms Draft613 still00fd867, main5c29c03;
the exact open-issue AsyncWorkOwner query finds0matches without asserting no related Issue.
Publication question139 remains unchanged and unanswered; none of this later work is included
in its fixed payload. No external write, full gate, accepted ADR, product migration or cleanup.

## December 7, 14:34 JST — formal Issue publication blocked

Measurement documents are saved asae08923 with the normal112conformance/security24/message
checks passing. The separate main-based implementation Issue was prepared as the exact
lifecycle-implementation-issue-payload-174.json and submitted through GitHub create_issue.
Automatic approval rejected it before creation: internal project details and evidence-derived
claims require explicit trusted approval of this specific external payload/destination.
This was a distinct main implementation Issue under the standing publication authorization,
not a retry of the denied query-caption push/PR update. No Issue was created or alternate
submission attempted. The14:27:43JST question for this exact payload is still unanswered.

Question139 remains separately fixed to11d3397/body139 for existingDraft613. Approval of174
alone does not authorize pushing later research HEAD; approval of139 alone does not create
the new Issue. Neither pending payload has been changed after its question. All later local
records remain outside139. Once174is approved, read back for duplicates and create only the
fixed Issue, then use its actual number for the normal main-based implementation branch.
Do not apply product changes on main or invent an Issue number while creation is blocked.

Unaffected static work completes:175 directly checks the three lifecycle product sources.
App176/177 return0but reveal four absentDebugdependencyDLLs, so they are not clean workspace
proof.178 selects the already-builtReleaseconfiguration, resolves those four references and
returns0. Five duplicate generatedXAMLdocument observations remain explicit. No source,
behavior/native/mutation test or build is changed/repeated for these static checks.179verifies
all five normal product DLLs still match153. Final normal migration/conformance/ADR adoption
remains separate; no overall acceptance or new release is inferred.

Retain the unfinished worktrees, all candidate/mutation outputs, original failures and permanent
snapshots. There is no active command, cleanup rejection or completed-task deletion due.
