# Search design handoff — November 30, 2026

Status: proposed local engineering design; no product activation or accepted ADR.
Continuous milestone work remains active. Directory-merge publication is separately
awaiting hide's explicit answer after automatic review rejected its public push.

## Current work

- Issue536: Telescope-style picker; related content preview533/534 and details538.
- Worktree: D:/NeNeCommander/worktrees/issue-536-search-design.
- Branch: docs/536-search-design; base main75d22c9; previous save5f50946.
- Evidence/output: D:/NeNeCommander/{evidence,outputs}/search-design-20261130.
- Read the dated proposal, both quality records and daily report before continuing.

## Completed investigations

Ranking source03/05 passes15,837 checks including7,905 exhaustive short pairs.
Prepared07/09, scalar11/12 and fast-path13/14 comparisons are retained separately.
Latest14passes117,140 checks and improves literal Unicode compatibility and repeated
allocation/contiguous cost; genuine gapped cases retain documented CPU cost. Bounds
4096name/128query UTF-16 units remain provisional. No highlighting, complete-pipeline
latency or production performance acceptance exists. Ranking quality records the
unchanged source hashes, measurements, all original tradeoffs and failed preparation.

Lifetime18/19 passes248,832 serialized depth-five traces plus seven named scenarios
and four negative controls. It has one active worker and one latest pending request,
post-event owner references to at most two snapshot tokens and one live fake payload.
Independent read-only review21 finds no required correction in that limited scope.
External callback retention, bytes, actual dispatcher/thread/provider scheduling,
arbitrary reentry/cleanup failure and existing AsyncWorkOwner equivalence are not
proved. The forced final Complete/Observe proves a drain postcondition, not delivery
or time-bounded shutdown. Read the lifetime quality record for exact limits.

## Next work and invariants

Reconcile actual host admission/shutdown with query and preview ownership in an ADR.
Current CommandPaletteSession owns exact expected-state/catalog/context validation
and close-before-dispatch. Current AsyncWorkOwner rejects ordinary overlapping work
and permits one Escape interrupt. Do not introduce a second command/navigation route,
per-keystroke unobserved tasks or a blanket overlap exception.

Choose the first bounded sources, source-to-current-pane/candidate qualification,
ranking/highlight/total-work limits, activation and shared533/534 preview boundary.
The entire536 scope still includes picker/sources/content preview; ranking alone
must not silently close the issue. No implicit recursive scan or all-drive index.
Final visual styling needs the established handoff and semantic resources. Claude
returned429weekly100%, resetDecember1,01:00JST; no advice, visual acceptance or usage
overage is authorized by that failure.

## Other work and retention

Directory merge560 is accepted and clean at83eaaab. Do not modify that approval payload
or retry push/draft PR/main integration without the pending answer. Clipboard561 is
separate at a678ce4 with proposal/isolated diagnostics only. Main/Preview and unrelated
unfinished worktrees remain untouched.

Keep source03/07/11/13/18, all original results including failures, and output
ranking-03/07/11/13 plus lifetime-18. No cleanup is due while unfinished. At eventual
acceptance/integration, inspect exact paths, ignored/untracked files, unique artifacts,
links and running references before cleanup; preserve branch/commits and other work.
