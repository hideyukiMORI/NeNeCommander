# Directory merge handoff — 2026-11-28 21:04 JST

Issue #560 continues after beta.6. hide explicitly selected moving verified selected
children while leaving skipped children and their required source directories.
ADR-0096 is accepted design after independent read-only review; merge is not enabled.

Worktree: D:/NeNeCommander/worktrees/issue-560-directory-merge.
Branch: feat/560-directory-merge. Base: main75d22c9. Initial observation models are saved locally as b8a9a34; the conflict model is being saved through normal hooks.
Evidence: D:/NeNeCommander/evidence/directory-merge-20261128.
Output: D:/NeNeCommander/outputs/directory-merge-20261128.

Five Application observation/tree/binding types and six test/helper files are added.
Source/membership20 and pair/mapping30 tests pass, both builds0warnings/errors.
Format and conformance112 pass. Complexity has only the existing Help nesting finding.
Exact commands/results: run-initial-tree-03.ps1, run-merge-binding-04.ps1,
run-initial-model-static-05.ps1 and their original logs/JSON/TRX.

No existing transfer path has changed. Descendant choices/plans, native preflight,
copy/receipt transport, verification/selective deletion, UI and final feature proof
remain. Do not infer a successful gate, enabled merge, publication or new release.
Read ADR-0096 and the quality proof plan before continuing. The detailed current
implementation inventory is continuation-checkpoint-06.md under the evidence root.
Keep this unfinished worktree/output and all other unfinished work.

The next coherent unit adds typed target construction and a separately qualified
MergeContents decision. Its original source/target binding and current/all scope pass
80 contract cases,22 additional Application cases,13 Presentation cases and18 native
consumer cases. Both consumer builds and Application build have zero warnings/errors.
Seven new adversarial cases pass3times, formatting/conformance pass, and complexity
still has only the existing Help finding. Exact scripts are run-merge-conflict-09.ps1,
run-merge-consumers-10.ps1 and run-conflict-static-11.ps1. Preserve the original08
analyzer failure. Providers still do not advertise merge; descendant plans, frozen
continuation transport and native effect/receipt/verification/deletion are next.
