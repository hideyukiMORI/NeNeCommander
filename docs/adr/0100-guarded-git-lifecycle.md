# ADR-0100: Align the Git lifecycle and guard reviewed squash integration

Status: accepted

Date: 2026-12-08

Issue: #627. Accepted under hide's explicit instruction to align Issue, branch,
commit, push, PR and merge policy and operation with other NeNe repositories.

## Context

All compared projects use Issue-led branches, Japanese Conventional Commits, Draft
PRs, review and squash integration. NeNe Nib additionally binds integration to the
expected head and uses the fetched, validated PR title unchanged as the subject.
Commander already protects main and selects verification by impact, but its final
metadata checks and merge invocation have no repository-owned operational entry.

Sources inspected on December 8 (local revisions agree with recent merged PRs):

- [NeNe Nib conventions](https://github.com/hideyukiMORI/nene-nib/blob/8e13150252811d10dd4250fce7cec046bb20f878/docs/COMMIT_CONVENTIONS.md):
  exact-head plan/execute, Issue/title agreement and unchanged squash subject.
- [NeNe Folio workflow](https://github.com/hideyukiMORI/nene-folio/blob/f260ff4dcc3b56fd1b292c7258ca62bdcc8809e9/docs/DEVELOPMENT_WORKFLOW.md):
  explicit end-to-end lifecycle and retained branches/commits after bounded cleanup.
- [NeNe Loupe conventions](https://github.com/hideyukiMORI/nene-loupe/blob/02c6c7a/docs/COMMIT_CONVENTIONS.md):
  the shared Issue/branch/message/PR vocabulary.
- [NeNe Replace Card conventions](https://github.com/hideyukiMORI/nene-replace-card/blob/18667f53a4726b57835b9e80495cca5092c4b75c/docs/COMMIT_CONVENTIONS.md):
  explicit distinction between local tooling and actual server enforcement.

The projects differ on CI cadence, integration-branch rebase and branch deletion.
Those local exceptions do not replace hide's current Commander instructions.

## Decision

COMMIT_CONVENTIONS owns Git shapes; DEVELOPMENT_WORKFLOW owns execution and evidence.
Document one sequence including explicit branch push, Draft creation/update, review,
Ready, guarded squash, remote readback, clean main synchronization and bounded cleanup.
A complete Issue uses Closes; a genuinely partial PR uses Refs and leaves that Issue
open. Both require one primary Issue consistent with branch and PR title.

The sole normal merge entry is `eng/merge-pr.ps1 -Number N -ExpectedHead <SHA>`.
It defaults to a read-only plan; `-Execute` performs one expected-head squash after
re-reading and validating the final snapshot. It uses one shared subject validator
with the existing commit hook, checks PR evidence fields and explicit integration
acceptance, actual repository settings/rules, current checks and review threads.
It refuses metadata/head drift, cross-repository PRs, missing/incompatible protection,
unresolved reviews, pending/failing checks and unconfirmed completion. No admin,
queue, force, arbitrary subject, branch deletion or automatic CI path is provided.

Human/agent review still owns whether selected evidence is sufficient and truthful.
A body field and green check are not proof of behavior. Readback verifies the same
PR/head, merged state, merge commit and exact subject. An uncertain request is read
back once and reported; it is never blindly retried. Local main synchronization and
cleanup remain explicit workflow steps, so unrelated working trees are preserved.

## Proof and limits

Tool-only positive/negative fixtures cover accepted/refused metadata, message and
Issue binding, protection/check/review conditions, no-write plan, final-read races,
exact merge payload and ambiguous completion. They run through the existing canonical
proof entry, selectable as GIT-004; no product build/test/coverage/mutation is selected
for this tooling change. The ordinary Commit checks remain unchanged in scope.

GitHub protection and the tool are distinct: direct API/UI callers can bypass the
local entry. No global CI enforcement of every Git shape is claimed. Metadata/rules
reads and merge are not one transaction; the API atomically guards the expected head,
while concurrent base/metadata changes remain explicit limits. ADR-0061/0099 still
own evidence reuse and manual-only full/deep dispatch. Main remains squash-only;
branches, commits and unfinished #536 evidence are retained. No production contract,
dependency, release policy or other repository is changed.
