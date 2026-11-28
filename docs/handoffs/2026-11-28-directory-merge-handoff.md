# Directory merge handoff — 2026-11-28 23:32 JST

Ongoing work, not a stop request. hide asked continuation after beta.6 and explicitly
selected moving verified selected entries while leaving skipped entries and required
source directories. ADR-0096 is the accepted design. No new release is requested.

Worktree D:/NeNeCommander/worktrees/issue-560-directory-merge; branchfeat/560-directory-merge;
base main75d22c9. Local commits throughe7a8a12 are coherent normal-hook checkpoints.
Saved native copy has54 passing native cases in64 and77 passing Application
cases in68, both0warnings/errors/0skips. Static70 passes formatting/conformance112/complexity with only the original Help finding;71 builds both consumers with0warnings/errors and passes46 Application plus21 native adversarial cases three times without skips. See the [quality record](../quality/2026-11-28-directory-merge.md) and
[daily report](../reports/2026-11-28-directory-merge-daily-report.md).

The existing gateway, local I/O boundary, tree-copy owner, verifier and nonrecursive
delete engine remain the sole path. Exact immutable source trees/child decisions,
complete plan-owned child receipts, derived verification coverage and selective source
removal are implemented. Native copy now preserves the existing exclusive File.Copy
stream/metadata behavior, explicit unresolved creation and independent overwrite
preparations. Cancellation is observed between native exclusive copies; no mid-call
cancellation promise is made. The two independent-review findings were corrected.

Next: complete native batch preflight (currently still legacy; no production Merge
capability), cross-root alias/reservation admission and changed-undecided-target
redisclosure. Preserve original source trees and approved directory/overwrite authority.
Then result/conflict UI and three locales, contract reconciliation, selected final
coverage/mutation/CodeQL/native evidence, independent final review and integration.
Do not treat the selected stage results as a full/deep gate or feature acceptance.

Publication remains held after an automatic review rejected the earlier push/draft PR
before execution: publication authority and remote ownership/privacy were unestablished.
No workaround was attempted. Finish the local concrete result before resolving that
remaining approval. No PR exists for this branch yet. No further Preview is authorized.

D evidence/output roots are directory-merge-20261128 under their established project
parents. Preserve original failures, unfinished worktree/output and unrelated work.
Read continuation-checkpoint-57.md plus the latest checkpoint there for exact scripts
and implementation state. No cleanup applies until this task is technically accepted,
integrated and permanent artifacts are collected.

At23:37 hide requested avoiding redundant tests. The audit and correction are recorded
in quality/daily: focused changed behavior once and reuse unchanged evidence; no blanket
three repeats per stage. Formal final acceptance and specific instability may justify
repetition separately. Target-redisclosure work passes39 native and83 Application cases in74; both builds have zero warnings/errors and no skipped cases. Static75 passes formatting/conformance112 with only the original Help complexity finding. Batch preflight remains next.
