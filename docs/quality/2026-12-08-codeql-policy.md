# CodeQL acceptance boundary — December 8, 2026

Issue: #631. Base: main daf08b4. Current status: hide explicitly approved PR #632's
adoption. PR #632 owns current integration and cleanup status. Earlier proposal-only
statements below record the original attempt and are superseded by the adoption section.

## Reviewable outcome

ADR-0102 proposes keeping every query, owned source and raw alert visible while
allowing an evidence-based nondefect disposition through the existing PR review.
The proposed requirement is applicable successful analysis and complete API readback
with zero unresolved/actionable owned findings. Actual defects, vulnerability
advisories, compiler/nullable/analyzer rules, mutation, destructive safety and release
freshness remain unchanged. No alert dismissal, exclusion, baseline or query hiding.

A necessary independent read-only policy review at 11:33:25 JST identified two
ambiguities. The proposal now explicitly keeps fixes pending until applicable
successful analysis, and accounts for all owned findings in that analysis/readback,
including outside edited files. Candidate/default-branch evidence and the existing
release freshness remain distinct. The reviewer edited no files or ran tests.

The source ownership review and original failed CA2000 alternative remain in the
[exact originating candidate record](https://github.com/hideyukiMORI/NeNeCommander/blob/7f62743f608e50d3984fa71a31e9ab36f80906d9/docs/quality/2026-12-08-pane-preview-connection.md).
This proposal does not individually accept those findings or #536's unfinished feature.

## Automatic approval rejection

At 11:35 JST automatic approval rejected the intended permanent adoption across
ADR-0102, SEC-008/013, ADR-0031, release procedure, workflow/index and current state.
Its reason was that this changes the security acceptance boundary, and continuing
development authorization alone was insufficient evidence of explicit approval for
that change and scope. The rejected command never started: the #631 tree remained
clean and its preparation script did not exist. No normative rule, executable gate,
scanner setting or product source was changed by that attempt.

The safe follow-up only publishes this inactive proposal and its review corrections.
It does not retry adoption through another mechanism. Permanent adoption requires
hide's specific approval, followed by the normal reviewed PR path. Until then,
ADR-0031's existing raw-zero requirement and blocked feature acceptance remain.

## Selected proof and retention

This change contains only an inactive ADR proposal, its proposed-index entry and this
record. Select text/link/diff review and normal Commit checks; no product suite,
coverage, mutation, build or CI is applicable. No analysis or alert state is changed.
Exact verification results will be added after execution.

Worktree: D:/NeNeCommander/worktrees/issue-631-codeql-policy.
Output: D:/NeNeCommander/outputs/codeql-policy-20261208.
Retain both while approval and this task remain unfinished. The #536 worktree/output
and hide's beta.6 trial remain untouched. No completed-task cleanup is due.

Text/link review checks all three proposal documents and 105 local link targets;
the exact count is retained in proposal-review.json. The first diff check reported
one extra ADR-index EOF blank line; normalizing that one EOF produces exit 0.
No product input or accepted rule changes. The proposed state, fixed-pending clause,
all-owned scope, candidate/default distinction and release freshness are explicit.

The first commit reaches successful conformance/security scans but stops on the
staged new ADR's extra EOF blank line. The earlier unstaged diff did not inspect
that untracked file. A premature publication attempt then pushes only the unchanged
base branch; GitHub refuses PR creation because no commits differ. Neither result
is claimed as a completed commit or PR. All three proposal files are now normalized
before staging and the cached whitespace check is selected explicitly.

## Explicit approval and adoption — December 8, 18:43 JST

hide answered "承認！" to the concrete question whether to adopt PR #632's change
from zero raw detections to successful applicable analysis, complete API readback
and zero actual defects/unresolved owned findings, with evidenced nondefects kept
visible. This supplies the specific authorization missing from the original automatic
approval rejection. The rejection and original failed attempts above remain historical.

The inactive proposal was successfully committed as 434ff611 after the EOF correction:
normal Commit checks completed at 11:39:40 JST with exit 0, then Draft #632 publication
was read back at that head. The original proposal-commit-02 and proposal-publication
receipts remain under D:/NeNeCommander/outputs/codeql-policy-20261208.

The adopted unit aligns ADR-0102, SEC-008/013, ADR-0031 precedence, the publishing
procedure, development workflow, ADR index and current state. ADR-0079 gains only a
current-precedence link beside its explicitly historical first-Preview decision.
Actual defects, unknown findings, missing semantic proof and pending reanalysis remain
blocking regardless of severity. No executable checker, query, source scope, alert,
dependency, product code or protected threshold is changed. The prior independent
review's fixed-pending and all-owned-scope corrections are retained unchanged.

Acceptance is the consistent single documented review path and normal PR integration.
Select text/link/diff review and normal Commit hooks only. There is no applicable
product build/test, coverage, mutation or full/deep CI for this documentation change.
This unit accepts no individual #536 alert, prior failed check, native/design boundary,
feature integration or release. Those decisions remain in the existing feature record.

Direct final review confirms the adopted wording preserves both earlier independent
review corrections, accounts for all owned findings and retains unchanged release
freshness, source/query settings and non-CodeQL protections. No new unresolved policy
finding requires another independent review. Prior source-ownership review remains
evidence for its original feature scope only, not acceptance of current alerts.

On December 8 at 18:48:14 JST, the exact command
pwsh -NoProfile -File D:/NeNeCommander/outputs/codeql-policy-20261208/Review-Adoption.ps1
passes in 0.219 seconds: nine Markdown files only, 135 local link targets exist, and
git diff --check origin/main exits 0. Receipt: adoption-review-01.json. Initial
read-only filename lookups were corrected; two orchestration input errors prevented
their commands from starting, then were corrected before any mutation/validation.
These are not product-test failures or evidence of a successful unexecuted check.

The normal commit runs eng/check.ps1 -Mode Commit and validate-commit-message.ps1.
Its exact timing/log/result, publication, guarded-merge readback and bounded cleanup
are retained with the same task's receipts and PR #632. No separate closing Issue,
product-test rerun or unrelated security workflow is selected.
