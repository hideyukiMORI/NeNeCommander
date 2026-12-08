# Git lifecycle alignment — December 8, 2026

Issue: #627. Baseline: main `ce3143a`. Status: focused tool proof complete; integration pending.

## Outcome and mechanism

hide requested aligning Issue/branch/commit/push/PR/merge policy and operation with
other NeNe repositories. ADR-0100 links the compared revisions and decisions. The
normal sequence now includes explicit branch publication, one primary Issue, a Draft
PR with current evidence, Ready, expected-head squash, merged readback, main fast-forward
and bounded cleanup. Current impact-scoped verification and branch/commit retention
remain; other repositories' blanket CI, rebase and deletion exceptions are not adopted.

The existing commit-message owner is factored into `git-conventions.ps1` for reuse.
`merge-pr.ps1` is the sole normal operational entry; `merge-pr-policy.ps1` contains
its pure validation and one-shot orchestration. No product source, dependency or CI
trigger changes. The gate's existing proof entry can select only GIT-004, and its full
mode includes the same tool fixtures. Template fields are checked against their owner.

## Selected proof and original attempts

- `pwsh -NoProfile -File eng/prove-gates.ps1 -Rule GIT-004`: final 54 positive/negative
  cases pass (`proof-05-review.log`). They cover accepted/partial Issue identity,
  malformed metadata/subjects, evidence, repository protection, checks/reviews,
  read-only plan, exact head/title payload, final-read races and completion ambiguity.
  No network or product tests run. The 2.73 s command wrapper includes the UTF-8 test
  edit and proof invocation; separate test-only elapsed time was not recorded.
- `pwsh -NoProfile -File eng/validate-commit-message.ps1 -MessageFile <fixture>`:
  the actual hook entry accepts the Japanese valid subject and rejects English-only
  description. `hook-proof.json` preserves original exits and start/end time.
- PowerShell parser inspection of the six changed/new executable scripts reports
  zero syntax errors. `git diff --check` passes. Direct diff/contract review checks
  the fixed destination, JSON argument transport, no-write plan, one mutation, and
  no admin/CI/branch-deletion fallback. No independent agent or broad suite is selected.
- A live read-only plan on existing Draft #613 obtains the full API snapshot and
  rejects it as Draft (`live-draft-plan-02.log`); no PR/Issue/branch changes occur.
  Its first attempt supplied an incorrectly transcribed full head and receives HTTP
  422 while reading checks. The corrected attempt obtains the exact head from GitHub.
- Initial file preparation stopped at a nested PowerShell here-string parse error;
  no entry file was written. The first test script then stopped at a missing fixture
  brace (`proof-01.log`). Both are corrected before passing 52-case proof 02/03.
  A later edit omitted UTF-8 on a Japanese fixture file, so its added two cases were
  not written; proof 04 still contains 52 cases, not 54. Explicit UTF-8 yields proof 05.
  These original failures/results are not relabelled.

Raw task files and logs are at `D:/NeNeCommander/outputs/git-lifecycle-20261208` until
completed-task retention/cleanup. GitHub connector issue creation returned permission
403; the existing authenticated CLI created Issue #627. This was not an automatic
approval rejection. No approval was requested again for the authorized publication.

## Review and acceptance limits

The tool checks evidence fields and explicit integration acceptance, not their truth.
Human/agent review still selects applicable proof and resolves security/native limits.
GitHub UI/API callers can bypass a local entry; main's actual protection remains separate.
Head equality is atomic at the merge API, while metadata/rules/base reads can race.
Post-merge disagreement is reported without rewriting main or resending the merge.

Selected verification is tool-only under ADR-0061/0099. The normal Commit hook remains
required. Product builds/tests, full/deep CI, coverage and mutation are not applicable
to this lifecycle change. The existing search/preview Draft #613 stays separate at
`91fa145`, with its own unresolved CodeQL/coverage/native/Canvas acceptance. Its tree,
branches and evidence remain retained. Integration and cleanup receipts belong on
this existing Issue/PR after they are actually confirmed.
