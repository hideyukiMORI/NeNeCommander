# Development Workflow

Status: normative

## One-time clone setup

Run `pwsh -NoProfile -File ./eng/bootstrap.ps1`. It verifies the exact SDK, configures `core.hooksPath=.githooks` for this repository, and runs lightweight commit checks. It does not run the full integration gate, install unpinned tools, or alter global Git configuration.

## Standard Git lifecycle

[GIT-001–004](COMMIT_CONVENTIONS.md) own the naming and PR contract. Use this one
operation sequence, aligned with the NeNe family under ADR-0100:

1. Select/create the focused Issue and read the current rules/state. Confirm the
   repository, local changes and existing task branch/PR before editing.
2. For new work, fetch main and create the Issue branch/worktree from `origin/main`
   under `D:/NeNeCommander/worktrees/<task-id>`. Preserve unrelated work. A resumed
   task continues its existing branch unless its actual state requires a new unit.
3. Identify the canonical owner and acceptance boundary, then implement the coherent
   unit with affected proof. Record required design/policy decisions before changing
   their mechanism. Verification selection and reuse follow the sections below.
4. Review the diff, stage only the task's files, and commit through the normal hooks.
   The subject names the Issue and describes the decision in Japanese. Product tests
   do not run merely because this is a commit or push.
5. Check `git remote get-url origin`, then push the explicit branch, for example
   `git push -u origin HEAD:refs/heads/build/627-git-lifecycle`. Verify the remote head.
   Publish to the existing repository under standing authorization; do not force-push.
6. Create a Draft PR with that explicit head and main base, or update the existing
   task's Draft. Use the current template and one primary Closes/Refs line. Rewrite
   title/body around final scope when it changes; keep failed attempts and unresolved
   limits in the linked evidence instead of presenting partial proof as complete.
7. Inspect the final diff, selected results/reuse and review findings. Set integration
   acceptance to ready and mark the PR Ready only when its unit is accepted. If relevant
   edits are needed afterwards, return to Draft before editing. Ready alone starts no
   full/deep CI; a dependency change retains its existing readiness-triggered review.
8. Read the current remote head and run `eng/merge-pr.ps1 -Number <PR> -ExpectedHead
   <SHA>`. Review its target, primary Issue, title, head/base and evidence. Execute the
   same entry with `-Execute`. It sends the fetched title unchanged and atomically
   binds the squash request to that head; it does not dispatch CI or delete branches.
9. Confirm the tool's actual merged readback, remote main commit and intended Issue
   disposition. Fetch main; when the local main tree is clean, fast-forward it with
   `git merge --ff-only origin/main` from that main worktree. Never reset over local
   changes. A completed merge followed by failed readback/sync remains a distinct
   pending step; inspect it before any further mutation, without re-merging.
10. Complete required reflection/evidence retention, then inspect and remove only
    disposable completed-task worktrees/output through the cleanup procedure below.
    Keep branches, commits, unfinished work and user-owned trial state.

The merge entry checks complete paginated commit/check/review data and fails closed
when a required observation is missing. It does not establish that evidence is true,
that an old unrelated check is applicable, or that every manual/native acceptance ran.
A failed current check cannot be bypassed through another integration route. Record
and resolve its applicability under the existing verification rules. Metadata and
rules can race outside the head-guarded API call; do not edit them concurrently.
The entry reports an unconfirmed result without retrying the mutation. No separate
reporting Issue, per-step full test or duplicate publication permission is required.

## Before editing

1. Read `AGENTS.md` and `docs/PROJECT_STATE.md` completely.
2. Read the documents governing the affected behavior.
3. Inspect the working tree and preserve unrelated changes.
4. Identify the owning layer, canonical mechanism, invariant, and required proof.
5. If no canonical mechanism exists, write an ADR before production code.

`PROJECT_STATE.md` is a compact current checkpoint, not an append-only session log.
Read historical records only to resolve a relevant question. Current hide instructions,
accepted rules and actual source/Issue/PR state take precedence over old task assignments,
approvals, stop requests and pending-work lists. This workflow owns the execution procedure;
compatibility files and task records link here instead of creating competing procedures.

Every implementation change cites one focused GitHub Issue with acceptance criteria. The directly authorized 2026-09-02 policy bootstrap and initial vertical slice in Issue #1 are the sole repository-initialization exception to branching from an existing `main`.

## Change shape

A complete change contains, in one atomic review unit:

- the smallest implementation at the owning layer;
- tests that fail without it;
- conformance or architecture proof when a boundary changes;
- documentation and glossary updates when contracts change;
- lock-file updates when an approved dependency changes;
- design-token or resource updates when UI presentation changes;
- no compatibility wrapper or second path unless a time-bounded migration ADR requires it.

## Work unit and stop conditions

Choose the smallest coherent outcome that can be used or reviewed end to end through
the existing mechanism. State its acceptance criteria and excluded work before editing.
For a feature, connect input, state, effect or query, presentation and affected proof
within that unit; a collection of disconnected prerequisites is not a usable feature.
Necessary architecture or safety prerequisites stay in scope and must be explained.

Finish the unit when its selected acceptance proof passes and its required review is
resolved, then integrate or deliver the requested trial. Do not expand it into general
cleanup, speculative redesign, repository-wide metrics, additional mutation rounds or
unrelated defects. Record a discovered nonblocking issue for later. A new failure,
changed relevant input, uncovered dependency, violated invariant or material security
finding can justify more work; state the specific gap before expanding. SEC-013 still
governs critical/high findings. An unresolved required check remains a blocker, not a pass.

Before a performance experiment, name the decision it will change, the baseline and
observable outcome, the representative workload and the stopping condition. Measure
the actual disputed boundary. Once the decision is supported, stop; extra precision,
unrelated optimization or a new measurement framework needs a separate purpose.
Report observed scope and uncertainty without converting API timing into UI latency.

## Agent operation and token efficiency

hide's 2026-12-12 clarification: when quality is equal, choose the operation with
the lower total token cost. The current agent selects from the models, reasoning
controls and tools actually available at that time, considering the task's difficulty,
uncertainty, risk and necessary context. Standing rules must not fix model names or
versions, model-to-role assignments, reasoning presets, agent counts or stage-by-stage
replacement. Use only supported controls; do not claim a model switch
that the environment cannot perform. This section owns the procedure.

- Own investigation, design, implementation and verification in the current agent
  by default. Unless hide explicitly assigns work differently for this project/task,
  delegation is limited to a necessary read-only independent review of a concrete
  high-impact or unresolved question. A small change does not require another agent.
  An explicit division applies only within its stated scope.
- Before delegating, consider the total cost of instructions, transferred context,
  repeated reading, result review and likely rework, as well as the quality benefit.
  Parallel execution alone does not establish token savings. Keep useful context in
  the current session; a new stage alone is not a reason to start a new agent.
  Reuse completed review when its relevant inputs and conclusions remain valid.
- Give a delegated review one bounded question, its acceptance/stop condition,
  read-only boundary, applicable instructions and exact source/evidence references.
  Include necessary decisions, failures and unresolved risks; do not copy the whole
  conversation or all reports by default. Request actionable findings with locations,
  evidence and remaining uncertainty, rather than another full task narrative.
  If hide authorizes implementation delegation, also state file ownership, the
  D-drive work/output location and the existing completion/cleanup obligations.
- Read the mandatory entry documents completely, then search and read only relevant
  rules, source and evidence. Reuse unchanged context; revisit it when inputs or the
  question change. Return bounded search/tool output and expand it when needed.
  Link the single task/evidence record instead of duplicating reports. Keep output
  as short as the decision allows, without arbitrary line/token caps that lose proof.
- Preserve all applicable quality, safety and verification requirements. Do not accept
  lower quality or omit necessary context/proof merely to save tokens.
  If a usage limit threatens completion, tell hide the observed usage/remaining
  figures and the impact before changing the approach; say when figures are unavailable.
  Do not invent consumption or savings. This procedure requires no new cost ledger,
  routine review stage or repeated verification beyond the selected scope.

## Decision protocol

Use this order:

1. Find the existing canonical mechanism.
2. Extend it if the invariant remains coherent.
3. If it cannot express the requirement, propose one replacement mechanism in an ADR.
4. Migrate callers and tests atomically.
5. Delete the old mechanism in the same change.

Do not create parallel `V2`, `Legacy`, `New`, `Alternative`, or temporary implementations. Feature flags that keep two architectural paths require an ADR with an expiry and removal proof.

## Verification

Select the scope from ADR-0061 and ADR-0099 before running tests. Documentation/comment-only work, including policy wording without an executable-check change, receives text/link/diff review and no automatic CI, build, product test, coverage or mutation. For a behavior change, build and test its owning code and directly affected consumers; use selected projects and filters. A substantial feature or shared contract requires the full gate only when focused evidence cannot establish the wider impact. Explain that impact in the PR. An executable tool/CI/check change uses that tool's positive/negative proof rather than unrelated product suites.

For a documentation-only factual update, compare the final wording with its source
(e.g. the tagged commit, merged PR, published listing or maintainer confirmation).
Cite the source and what it establishes alongside the text, link and diff review
in the existing PR evidence fields. If a claim lacks support, verify it, qualify it
or leave it out. Do not dispatch CI to fill an evidence gap.

With that review complete, **zero CI checks are expected**. An observed empty check
list is sufficient for the CI portion of Ready and merge. Do not request a run,
a synthetic status, a waiver or extra approval merely because the list is empty.
A failed check or unavailable check data still requires resolution. Local commit
hooks, review and protected squash integration still apply. If the same PR changes
executable behavior, tooling or dependencies, verify those changes by impact.

Select proof by what can change, including indirect consumers of changed contracts:

| Actual impact | Select |
|---|---|
| Read/query/search/preview | Result correctness, malformed or bounded input, applicable provider errors, cancellation/stale completion and the changed rendering/input lifecycle. Add parser/decoder/resource or credential threat cases where those boundaries change. |
| Copy/move/overwrite/delete or shared mutation admission | The affected identity, containment, consent, collision, partial-effect, verification and source-deletion boundaries, including other operations that consume the changed mechanism. |
| UI/resource/layout | Changed states and direct input/focus/localization/token consumers; actual native/layout checks where lower-layer proof cannot establish them. |
| Common type, scheduler, runtime, dependency or checker | Identify all real consumers; broaden to full/deep validation when the remaining impact cannot be established by focused proof. |

Read-only work does not automatically select destructive suites, and a destructive
operation does not automatically select every provider and feature. The matrix in
TEST_STRATEGY is an applicability checklist, not an every-command replay list.
Preserve every applicable invariant and required negative case; do not merely
classify work by directory or by calling it small.

Commits keep `pwsh -NoProfile -File ./eng/check.ps1 -Mode Commit`, a local policy/security/whitespace check. Draft/Ready controls review state, not full-test execution. Dependency-review CI runs at readiness only for dependency inputs. A relevant dependency change after readiness needs a fresh Draft-to-Ready transition; documentation-only updates do not. Keep work coherent and use squash PR integration; a daily integration branch is optional.

When wider validation is necessary, include the intended base in the candidate. Quality covers the canonical gate. The supplemental workflow is optional under ADR-0110.

```powershell
gh workflow run quality.yml --ref <candidate-branch>
gh workflow run security-deep-review.yml --ref <candidate-branch>
```

Choose quality for full validation. [ADR-0110](adr/0110-optional-review-evidence.md) makes Deep Review, CodeQL and separate audit reports optional. Their absence alone does not block integration or release. Record unavailable evidence as such. Deep review already executes `pwsh -NoProfile -File ./eng/check.ps1`; do not run both for the same inputs. Both workflows are manual-only, with no schedule. The full gate remains the single entry; mutation thresholds remain protected and coverage acceptance follows ADR-0101. Release/environmental proof remains separately applicable.

Before merge, inspect the final diff, the selected evidence and all applicable check failures. Main keeps PR/squash and force-push/deletion protections but does not require an always-present CI status, because documents intentionally have none. A relevant code, test, dependency or tooling input change invalidates the affected proof; a new commit hash, docs-only update, push or merge does not invalidate unchanged proof. Do not rerun a successful suite merely to reproduce it on another machine or at another workflow stage. Record unrelated existing failures separately instead of starting broad retries or unrelated fixes. Never claim skipped/unexecuted tiers passed.

For verification-policy diagnostics, `eng/prove-gates.ps1 -Rule QLT-015` and `eng/prove-security.ps1 -Rule SEC-009` execute only those changed rules' negative fixtures. The default `All` still executes every fixture when the full gate is requested.

## Coverage gap review

ADR-0101 replaces package-wide coverage percentage cutoffs with report integrity and
reviewed behavioral acceptance. Keep measurement success, test success, assertion
strength, native proof and integration acceptance distinct. The full gate's successful
collection is not a completed semantic review.

1. Use the selected owning-layer coverage report or a successful measurement whose
   relevant inputs are unchanged. Keep the raw report, measured revision and exact
   command. A focused result is never a synthetic whole-layer percentage. Reports
   from a failed collection remain partial; retain the original failure.
2. Inspect gaps for the changed responsibility and directly affected contracts,
   including uncovered nonbranch lines. Identify actual behavior and consumers;
   directory membership alone does not establish relevance or independence.
3. Critical success/refusal/boundary cases require meaningful assertions. This includes
   applicable destructive consent/identity/containment/verification, untrusted input
   and resource bounds, ownership, cancellation/stale completion and changed input/
   focus behavior. Missing required proof blocks acceptance at any percentage.
4. Explain structurally unreachable defenses using the actual type, invariant or
   caller restriction and its evidence. Keep useful fail-closed tests; do not create
   impossible private state or remove safeguards merely to increase coverage.
5. For other relevant gaps, record the observable behavior, existing proof and why the
   residual risk is acceptable. Unknown reachability or unexplained relevant gaps
   remain unresolved. Group locations by the same behavior/invariant rather than
   maintaining a row or permanent exemption for every branch.
6. Put the scope, relevant gap dispositions and acceptance in the existing task record,
   linked from the PR's existing verification/risk fields. Compare relevant source,
   tests, dependency and tool changes before reusing it. A new percentage alone neither
   accepts nor rejects a feature; a prior review is not a baseline for changed behavior.

Use the same mechanism for all four layers. Review does not waive failed tests,
compiler/analyzer rules, mutation thresholds, security findings or native/release
requirements. No new standing gap registry, reporting Issue or routine independent
review stage is required. Select additional review only for a concrete unresolved risk.
Stop when the selected behavior and relevant gaps are resolved; do not pursue 100%
solely to improve the aggregate figure.

## CodeQL finding review

[ADR-0102](adr/0102-evidence-based-codeql-disposition.md) defines the single acceptance
boundary for evaluating a selected CodeQL result. ADR-0110 removes the requirement for a separate report. Preserve successful applicable analysis, complete
analysis/ref API readback and every owned raw finding, including outside edited files.
In the existing task/PR record, identify each retained finding's query, analysis/source
inputs, exact behavior and consumers, counterexample or ownership evidence, and review
conclusion. Accept only when unresolved/actionable owned findings are zero. Unknown
behavior, actual defects and fixes awaiting applicable reanalysis remain blocking.

Keep raw open, pending-fix, reviewed-nondefect and unresolved counts separate; an
analysis upload or workflow success is not semantic acceptance. Preserve alerts and
query/source scope without dismissal, suppression, baseline or a new exemption
registry. Reuse a disposition only when its relevant source, tests, contracts and
query semantics remain unchanged; contradictory evidence reopens it. Apply the
existing impact/reuse procedure below, keeping candidate and default-branch evidence distinct. Adoption does not accept an unfinished feature.

## Verification units and reuse

hide clarified on 2026-11-28 that impact selection must work within a layer, not
only between projects. Use this procedure under ADR-0061 before an expensive run:

1. Select the changed behavior and its direct contract/dependency boundaries.
   Being in the same project is not, by itself, a reason to rerun other features.
   For example, overwrite, settings persistence and WSL operations are separate
   candidates unless their shared changes establish an actual dependency.
2. Separate behavior tests, native failure/race proof, coverage, security analysis
   and mutation into reviewable units. Record each selected unit's purpose,
   exact command, relevant source/test/dependency/tool inputs and original result.
   A common contract or tool change invalidates every unit that actually consumes
   it; do not infer independence from directory names alone.
3. Reuse completed successful units whose relevant inputs remain unchanged.
   Repair a failure through focused cases first. Do not automatically restart a
   whole project or full/deep gate after each correction, commit or handoff.
4. Request a whole integration-level run only when the remaining wider impact
   cannot be proved by the selected units. State that gap before starting it,
   and consolidate local corrections before the expensive final acceptance run.
5. Preserve results when each unit completes so an interruption does not discard
   other completed units. An unfinished unit is unproved; never mark it passed
   or imply the current tool can resume an unrecorded partial run.
6. Record each unit's start/end time and elapsed duration, and expose completed
   versus selected unit counts during long validation. Estimate remaining time
   only from observed representative durations and a known remaining scope.
   A live process or elapsed time alone is not a completion percentage or ETA.
   If the current runner provides no intermediate counts, report that limitation
   explicitly instead of presenting a prior run's duration as a current forecast.

For reuse, identify the successful result and tested revision, compare the candidate
diff and relevant dependency/tool/configuration inputs, and explain why the selected
behavior is unchanged. This normally needs a revision/diff and a short rationale,
not hashes of every repository file or PDB/source/binary correspondence reports.
Use hashes or stronger provenance when a copied/native binary, external artifact,
uncommitted input or a concrete stale-build concern makes that binding necessary.
Release artifacts retain their separate manifest requirements. Evidence has no fixed
expiry at integration or release. Reassess it when a relevant environment
or other applicable input changes.

After a failure, fix and rerun the failed/affected unit first. Keep successful independent
units. Do not repeat a full project, full gate, all-layer mutation or the same native
walk solely because of a commit, push, base movement, reviewer change or documentation
update. Keep the original failure and the corrective result distinct. A changed shared
test helper or runner can invalidate multiple units; explain the dependency instead
of assuming either universal reuse or universal rerun.

This is an execution and evidence-selection procedure, not a new gate or an
implemented mutation checkpoint facility. The canonical commands, protected mutation
thresholds and required destructive-boundary proof remain unchanged. Focused
mutation is diagnostic evidence for its stated scope, not a whole-project score.
Do not combine incompatible or incomplete mutation reports into synthetic whole
success. Splitting the canonical mutation runner or changing its aggregation
requires its own ADR and focused positive/negative tooling proof; it must not
start unrelated product suites merely to validate the tooling change.

## Review evidence and completion

Maintain one task record in the Issue/PR or, when durable detail is needed, one linked
quality record. It states the outcome, invariant/canonical owner, changed scope,
selected proof and reason, exact commands/results (including relevant failures),
reused evidence and why it remains valid, unresolved limits and the next required step.
Use existing report/handoff documents when requested or when a real interruption
needs them; link the task record rather than copying it into several new files.
Integration and cleanup may be recorded on the existing task, without a new Issue or
closure PR solely for each lifecycle event. A later documentation correction still
uses the normal Issue/PR path. Update current state when the actual checkpoint changes.

Keep these outcomes distinct:

- A testable component has bounded proof but may not be connected to normal input.
- A usable trial connects the intended path and identifies its build, safe scope and
  remaining acceptance checks; it does not claim full acceptance or release.
- Technical acceptance has all proof required for the selected change and no unresolved
  blocking review finding. User/design acceptance remains separate when required.
- Main integration requires the normal reviewed squash PR. Release additionally follows
  `docs/release/PUBLISHING.md`, including its accepted-source, artifact and environment requirements.

Do not postpone an authorized usable trial merely to finish unrelated measurements,
but do not expose an unsafe or unproved destructive path as accepted. An environmental
limit does not create an automatic new project; identify whether it blocks this unit,
belongs to release, or is outside the current claim.

## Git lifecycle and generated output

Issue, branch, commit, and pull-request rules are defined only in `docs/COMMIT_CONVENTIONS.md`. Do not commit build output, secrets, machine-specific generated configuration, signing material, generated intermediates, or editor state. Authorized evidence references may name their D-drive location. Regeneration must be deterministic and leave a clean working tree.

Keep additional worktrees/clones and temporary outputs under the project's D-drive
area; do not fall back to C. Preserve decision-relevant raw failures/results, commands,
source identity and unique evidence. Regenerable build/cache output need not be archived
in full unless the proof depends on those exact bytes. Once integration and required
reflection are complete, use the bounded cleanup procedure below. Retain unfinished
or actively referenced work and record the exact reason; do not create per-file archival
machinery or duplicate evidence merely because earlier reports did so.

## Blocked cleanup and daily reports

hide's decision on 2026-10-13: completed work must not accumulate disposable output silently when automatic approval blocks its cleanup. The existing daily report and handoff own the pending record; this is a session procedure, not a new executable gate or deletion service.

- Before proposing deletion, confirm the exact absolute targets, main integration, saved and untracked/ignored files, permanent evidence, unique artifacts, active references and links. Retain branches, commits, permanent evidence, unfinished work and unrelated data. Put any needed evidence in its permanent location first.
- If automatic approval rejects cleanup, record the rejected action and the returned reason. Do not retry the rejection with another deletion mechanism. At daily-report delivery, explicitly ask hide to execute the prepared command under the literal marker `! hide実行待ち：後片付け`, at the end of both the report and its user-facing summary. Include the absolute target list, the evidence retained, the rejection reason and one copyable PowerShell line. The same pending record belongs in the handoff.
- Make the command concrete before requesting execution. It may call an inspectable script stored outside its deletion targets. Limit it to the verified targets, handle known links without following them, and tolerate already-deleted targets. Prefer one native directory-level removal per target after bounded preflight; do not add a custom per-file validation/deletion loop or rehash unchanged archived evidence without a specific unresolved reason. Directory-level removal still deletes individual filesystem entries internally and makes no promise of instantaneous completion.
- An unidentified item is pending identification, not permission to widen deletion to its parent, an unrestricted wildcard or the whole recycle bin. State the unresolved identity separately and omit it from the executable targets until it can be identified safely.
- Keep cleanup marked pending until hide reports execution and a completion result or read-only absence check confirms the targets are gone. After interruption or failure, record the remaining exact targets; carry them into the next report/handoff and refresh the command as needed. Do not send a duplicate execution request while the known cleanup command is still running. Product integration and cleanup completion are separate facts.

When no cleanup remains, state that briefly; do not emit an empty `!` request. This procedure does not make the agent execute a deletion on hide's behalf after an automatic rejection.

## Standing publication authorization

hide's instruction on December2,2026 is: 「今後似たようなケースは全部承認するよ」.
For similar normal development in this repository, this is continuing authorization to
publish prepared, verified code and documentation to the existing
`https://github.com/hideyukiMORI/NeNeCommander` destination, create the associated Issues
and PRs, and complete the normal reviewed squash integration. Verification records may
include the disclosed D-drive evidence/work paths and results. Do not ask again merely
because the step is a new Issue, push, PR or integration within this scope. Keep the
actual payload reviewable and follow the existing Issue/branch/verification/review law.
This records user authorization; it does not change verification gates or their scope.
