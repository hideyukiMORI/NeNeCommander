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
No current run failed. Earlier failed trial and recording attempts remain retained separately.

## Concrete implementation preparation

A local Japanese implementation Issue draft, lifetime-implementation-issue-draft-152.md,
now specifies the main-based scope, single-owner invariant, normative ADR0030/0058/0071
reconciliation, directly affected consumers, verification and excluded work. No Issue was
created and no Issue number or implementation branch is invented.

Before adoption, create that separate Issue, migrate main atomically with its proposed ADR,
run the applicable final format/conformance/record closure and selected branch/mutation proof,
and bind all final source/consumer inputs. Reconcile the unfinished search selection callers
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
